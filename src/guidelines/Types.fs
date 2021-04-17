namespace Guidelines

module Types =
    open System
    open FSharpPlus
    open Fleece.Newtonsoft
    open Fleece.Newtonsoft.Operators
    open Questions

    type ICD = {
        Code: string
        Description: string
    } with
    
        override this.ToString() =  
            this.Code + " " + this.Description
            
        static member FromString (s: string) =
            let tokens = (s |> trim).Split(" ")
            {Code = tokens.[0].ToUpper() |> trim ; Description = s.Replace(tokens.[0], "") |> trim}
            
        static member JsonObjCodec =
            fun cd desc -> {
                Code = cd
                Description = desc                
            }
            <!> jreq "Code" (Some << fun x -> x.Code)
            <*> jreq "Description" (Some << fun x -> x.Description)

    type RecommendationType =
        | Screening
        | Behavior
        | Treatment
        | Test
        | Genetic 
    with
        override this.ToString() =  
            match this with
            | Screening -> "Screening"
            | Behavior -> "Behavior"
            | Treatment -> "Treatment"
            | Test -> "Test"
            | Genetic -> "Genetic"
            
        static member FromString s =
            match toTitleCase s with
            | "Screening" -> Screening
            | "Behavior" -> Behavior
            | "Treatment" -> Treatment
            | "Test" -> Test
            | "Genetic" -> Genetic
            | _ -> failwith (sprintf "Invalid RecommendationType: %s" s)
            
    
    type Grade =
        | GradeA
        | GradeB
        | GradeC
        | GradeD
        | GradeI
        | NoGrade
    with
        override this.ToString() =  
            match this with
            | GradeA -> "GradeA"
            | GradeB -> "GradeB"
            | GradeC -> "GradeC"
            | GradeD -> "GradeD"
            | GradeI -> "GradeI"
            | NoGrade -> "NA"
            
        static member FromString (s: string) =
            match s with
            | "GradeA" -> GradeA
            | "GradeB" -> GradeB
            | "GradeC" -> GradeC
            | "GradeD" -> GradeD
            | "GradeI" -> GradeI
            | "NA" -> NoGrade
            | _ -> failwith (sprintf "Invalid Grade: %s" s)
    
    type Periodicity =
        | Nothing
        | OneTime
        | Periodical
        | Repeated
        | EveryXYears of int
    with
        override this.ToString() =
            match this with
            | Nothing -> "NA"
            | OneTime -> "OneTime"
            | Periodical -> "Periodical"
            | Repeated -> "Repeated"
            | EveryXYears x -> "Every " + (string x) + " Years"
            
        static member FromString (s: string) =
            match s with
            | "NA" -> Nothing
            | "OneTime" -> OneTime
            | "Periodical" -> Periodical
            | "Repeated" -> Repeated
            | _ when s.StartsWith("Every") && s.EndsWith("Years") ->
                match Int32.TryParse(s.Replace("Every", "").Replace("Years", "")) with
                | false, _ -> failwith (sprintf "Invalid Periodicity[Years]: %s" s)
                | true, v -> EveryXYears v 
            | _ -> failwith (sprintf "Invalid Periodicity: %s" s) 

    type RecommendationDetails = {
        Importance: string
        Category: string //Life saving / Personal choice / etc.
        Why: string
        What: string
        Explanation: string
        Risks: string
    }
    
    type Recommendation = {
        ID: string
        Type: RecommendationType
        Grade: Grade
        Description: string
        Periodicity: Periodicity
        ICD: ICD option
        Details: RecommendationDetails
    } with
        static member JsonObjCodec =
            fun id tp gr desc per icd imp cat why what exp rsk -> {
                ID = id
                Type = tp |> RecommendationType.FromString
                Grade = gr |> Grade.FromString
                Description = desc
                Periodicity = per |> Periodicity.FromString
                ICD = icd
                Details = {
                    Importance = imp
                    Category = cat
                    Why = why
                    What = what
                    Explanation = exp
                    Risks = rsk
                }
            }
            <!> jreq "ID" (Some << fun x -> x.ID)
            <*> jreq "Type" (Some << fun x -> x.Type |> string)
            <*> jreq "Grade" (Some << fun x -> x.Grade |> string)
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "Periodicity" (Some << fun x -> x.Periodicity |> string)
            <*> jopt "Icd" (fun x -> x.ICD)
            <*> jreq "Importance" (Some << fun x -> x.Details.Importance)
            <*> jreq "Category" (Some << fun x -> x.Details.Category)
            <*> jreq "Why" (Some << fun x -> x.Details.Why)
            <*> jreq "What" (Some << fun x -> x.Details.What)
            <*> jreq "Explanation" (Some << fun x -> x.Details.Explanation)
            <*> jreq "Risks" (Some << fun x -> x.Details.Risks)
            
    type RawRecommendation = {
        Grade: Grade; Text: string
    } with
        static member JsonObjCodec =
            fun gr txt -> {
                Grade = gr |> Grade.FromString
                Text = txt
            }
            <!> jreq "Grade" (Some << fun g -> g.Grade |> string)
            <*> jreq "Text" (Some << fun g -> g.Text)
    
    type GuidelineRecommendation =
        | Recommendation of Recommendation
        | Multiple of Recommendation list
        | Single of Recommendation list
        | Raw of RawRecommendation  
    with
        static member JsonObjCodec =
            Recommendation <!> jreq "Answer" (function Recommendation(v) -> Some v | _ -> None)            
            <|> (Multiple <!> jreq "Answer" (function Multiple v -> Some v | _ -> None))            
            <|> (Single <!> jreq "Answer" (function Single v -> Some v | _ -> None))
            <|> (Raw <!> jreq "Answer" (function Raw s -> Some s | _ -> None))        

    type Comparator =
        | GreaterThan
        | LowerThan
        | LowerThanOrEqual
        | GreaterThanOrEqual
        | EqualTo
    with
        override this.ToString() =
            match this with
            | GreaterThan -> ">"
            | LowerThan -> "<"
            | LowerThanOrEqual -> "<="
            | GreaterThanOrEqual -> ">="
            | EqualTo -> "="
            
        static member FromString s =
            match s with
            | ">" -> GreaterThan
            | "<" -> LowerThan
            | ">=" -> GreaterThanOrEqual
            | "<=" -> LowerThanOrEqual
            | "=" -> EqualTo
            | _ -> failwith (sprintf "Invalid Comparator: %s" s) 
            
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (Comparator.FromString s)
            | _ -> Error (Uncategorized (sprintf "Jstring expected in: %A" j))

    type MedicalCondition =
        | ICD of ICD
        | Other of string
    with
        override this.ToString() =
            match this with
            | ICD icd -> "ICD " + icd.ToString()
            | Other s -> "Other " + s
        
        static member FromString (s: string) =
            let ts = s |> trim
            match ts with
            | _ when ts.StartsWith("ICD") ->
                MedicalCondition.ICD(ICD.FromString (ts.Replace("ICD ", "")))
            | _ when ts.StartsWith("Other") ->
                MedicalCondition.Other (ts.Replace("Other ", ""))
            | _ -> failwith (sprintf "Invalid MedicalCondition: %s" ts)
            
        static member JsonObjCodec =
            ICD <!> jreq "MedicalCondition" (function ICD v -> Some v | _ -> None)            
            <|> (Other <!> jreq "MedicalCondition" (function Other v -> Some v | _ -> None))
 
    type ScoreType =
        | BMI 
        | Other of string //TODO: look what other types of scores we need, and what info we need to calculate them.
    with
        override this.ToString() =
            match this with
            | BMI -> "BMI"
            | Other s -> s
            
        static member FromString s =
            match s with
            | "BMI" -> BMI
            | _ -> Other s

        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (ScoreType.FromString s)
            | _ -> Error (Uncategorized (sprintf "Jstring expected in: %A" j))

    type BiometricType =
        | SBP
        | DBP
        | Glycemia
        | Specified of string
    with
        override this.ToString() =
            match this with
            | SBP -> "SBP"
            | DBP -> "DBP"
            | Glycemia -> "GLYCEMIA"
            | Specified s -> s
            
        static member FromString (s:String) =
            match s.Trim().ToUpper() with
            | "SBP" | "SYSTOLIC BLOOD PRESSURE" -> SBP
            | "DBP" | "DIASTOLIC BLOOD PRESSURE" -> DBP
            | "GLYCEMIA" -> Glycemia
            | _ -> Specified s
                    
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (BiometricType.FromString s)
            | _ -> Error (Uncategorized (sprintf "Jstring expected in: %A" j))

    type ScoreMeasure = decimal
    
    type BiometricMeasure = {
        Value: decimal
        UoM: string option
    } with
    
        override this.ToString() =
            match this.UoM with
            | Some uom -> this.Value.ToString() + " " + this.UoM.Value
            | None -> this.Value.ToString()
        
        static member FromString (s:string) =
            let tokens = s.Split(" ")
            
            match tokens.Length with
            | 2 -> {Value = Decimal.Parse(tokens.[0]); UoM = Some tokens.[1]}
            | 1 -> {Value = Decimal.Parse(tokens.[0]); UoM = None}
            | _ -> failwith (sprintf "Invalid BiometricMeasure: %s" s)
            
        static member JsonObjCodec =
            fun va uom -> {
                Value = va
                UoM = if uom = "NA" then None else Some uom
            }
            <!> jreq "Value" (Some << fun bm -> bm.Value)
            <*> jreq "UoM" (Some << fun bm -> if bm.UoM |> Option.isNone then "NA" else bm.UoM |> Option.get)
    
    type AgeMeasure =
        | Years of decimal
        | Months of decimal
        | Weeks of decimal
    with
        override this.ToString() =
            match this with
            | Years y -> string y + " Years"
            | Months m -> string m + " Months"
            | Weeks w -> string w + " Weeks"
            
        static member FromString (s: string) =
            match toTitleCase s with
            | _ when s.EndsWith("Years") -> Years (Decimal.Parse(s.Replace("Years", "")))
            | _ when s.EndsWith("Months") -> Months (Decimal.Parse(s.Replace("Months", "")))
            | _ when s.EndsWith("Weeks") -> Weeks (Decimal.Parse(s.Replace("Weeks", "")))
            | _ -> failwith (sprintf "Invalid AgeMeasure: %s" s)
        
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (AgeMeasure.FromString s)
            | _ -> Error (Uncategorized (sprintf "Jstring expected in: %A" j))
        
    type SexMeasure =
        | Female
        | Male
        | Other of string
    with
        override this.ToString() =
            match this with
            | Female -> "Female"
            | Male -> "Male"
            | Other s -> s
            
        static member FromString (s: string) =
            match toTitleCase s with
            | "Female" -> Female
            | "Male" -> Male
            | other -> Other other
        
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (SexMeasure.FromString s)
            | _ -> Error (Uncategorized (sprintf "Jstring expected in: %A" j))
        
    type BiometricRules =
        | Age of Comparator * AgeMeasure
        | Glycemia of Comparator * BiometricMeasure
        | Biometric of BiometricType * Comparator * BiometricMeasure
        | Sex of SexMeasure
        | MedicalCondition of MedicalCondition
        | Score of ScoreType * Comparator * ScoreMeasure
    with
   
        override this.ToString() =
            match this with
            | Age (comparator, ageMeasure) -> "Age " + comparator.ToString() + " " + ageMeasure.ToString()
            | Glycemia (comparator, biometricMeasure) -> "Glycemia " + comparator.ToString() + " " + biometricMeasure.ToString()
            | Biometric (biometricType, comparator, biometricMeasure) -> "Biometric " + biometricType.ToString() + " " + comparator.ToString() + " " + biometricMeasure.ToString()
            | Sex (sexMeasure) -> "Sex " + sexMeasure.ToString()
            | MedicalCondition (medicalCondition) -> "MedicalCondition " + medicalCondition.ToString()
            | Score (scoreType, comparator, scoreMeasure) -> "Score " + scoreType.ToString() + " " + comparator.ToString() + " " + scoreMeasure.ToString()
            
        static member FromString (s: string) =
            let tokens = s.Split(" ")
            match s with
            | _ when s.StartsWith("Age ") ->
                Age(Comparator.FromString tokens.[1], AgeMeasure.FromString (s.Replace(tokens.[0], "").Replace(tokens.[1], "") |> trim))
            | _ when s.StartsWith("Glycemia ") ->
                Glycemia(Comparator.FromString tokens.[1], BiometricMeasure.FromString (s.Replace(tokens.[0], "").Replace(tokens.[1], "") |> trim))
            | _ when s.StartsWith("Biometric ") ->
                Biometric(BiometricType.FromString tokens.[1], Comparator.FromString tokens.[2], BiometricMeasure.FromString (s.Replace(tokens.[0], "").Replace(tokens.[1], "").Replace(tokens.[2], "") |> trim))
            | _ when s.StartsWith("Sex ") ->
                Sex(SexMeasure.FromString tokens.[1])
            | _ when s.StartsWith("MedicalCondition ") ->
                MedicalCondition(MedicalCondition.FromString (s.Replace(tokens.[0], "")))
            | _ when s.StartsWith("Score ") ->
                Score(ScoreType.FromString tokens.[1], Comparator.FromString tokens.[2], Decimal.Parse tokens.[3])
            | _ -> failwith (sprintf "Invalid BiometricRules: %s" s)
            
        static member JsonObjCodec =
            [Age <!> jreq "Age" (function Age (comp, ageMeasure) -> Some (comp, ageMeasure) | _ -> None)
             Glycemia <!> jreq "Glycemia" (function Glycemia (comp, bioMeasure) -> Some (comp, bioMeasure) | _ -> None)
             Biometric <!> jreq "BiometricRule" (function Biometric (bt, comp, bm) -> Some (bt, comp, bm) | _ -> None)
             Sex <!> jreq "Sex" (function Sex s -> Some (s) | _ -> None)
             MedicalCondition <!> jreq "MedicalCondition" (function MedicalCondition x -> Some x | _ -> None)
             Score <!> jreq "Score" (function Score (st, comp, scoreMeasure) -> Some (st, comp, scoreMeasure) | _ -> None)
            ] |> jchoice
            
    type LogicalRules =
        | AND of LogicalRules * LogicalRules
        | OR of LogicalRules * LogicalRules
        | Any of LogicalRules list
        | Single of LogicalRules list
        | All of LogicalRules list
        | Not of LogicalRules
        | Singlet of BiometricRules
        
    type SelectionRules =
        | Decision of {| LogicalRules: LogicalRules; Branches :  {| Yes: SelectionRules; No: SelectionRules |} |}
        | Rejection
        | Delay
        | RejectionWithGrade of Grade
        | GuidelineProposal of GuidelineRecommendation
        | Manifold of SelectionRules list

    type UTCTick = int64
    
    type RoadmapStatus =
        | Complete
        | Incomplete
        with
            override this.ToString() =
                match this with
                | Complete -> "Complete"
                | Incomplete -> "Incomplete"
                
            static member FromString (s: string) =
                match toTitleCase s with
                | "Complete" -> Complete
                | "Incomplete" -> Incomplete
                | _ -> failwith (sprintf "Invalid RoadmapStatus: %s" s)
                
        
    type QuestionStore = {
        QuestionId: string
        SourceGuidelineId: int
        Question: SimpleQuestion
        BiometricRules: BiometricRules list
        LastMod: UTCTick
    }
    
    type MedicalConditionStore = {
        MedicalCondition: MedicalCondition
        LastMod: UTCTick
    }
    
    type RejectedMedicalConditionStore = {
        RejectedMedicalCondition: MedicalCondition
        LastMod: UTCTick
    }
    
    type ScoreStore = {
        ScoreType: ScoreType
        ScoreMeasure: ScoreMeasure
        LastMod: UTCTick
    }
    
    type BiometricStore = {
        BiometricType: BiometricType
        BiometricMeasure: BiometricMeasure
        LastMod: UTCTick
    }
    
    type UserId = string
    
    type User = {
        Id: UserId
        DateBirth: DateTime
        Country: string
        Age: AgeMeasure
        Sex: SexMeasure 
        Weight: BiometricMeasure
        Height: BiometricMeasure
        LastMod: UTCTick
        RoadmapStatus: RoadmapStatus
        LastProcessedGuidelineId: int
        QuestionsStore: QuestionStore list 
        MedicalConditions: MedicalConditionStore list
        RejectedMedicalConditions: RejectedMedicalConditionStore list
        Scores: ScoreStore list
        Biometrics: BiometricStore list
    }
    
    type UserBackup = {
        DateAdded: UTCTick
        QuestionStore: QuestionStore
        UserState: User
    }

    type GuidelineInfo = {
        ID: string
        Name: string
        Link: string
        Description: string
        Multistage: bool
        Stages: string list
    } 
    
    type GuidelineData = {
        Info: GuidelineInfo
        Guideline: SelectionRules
        PotentialRecommendations: GuidelineRecommendation list
    }
    
    type UserRecommendation = {
        ScreeningId: string        
        RecommendationId: string
        Importance: string
        Type: string
        Name: string
        Why: string
        What: string
        When: DateTime
        Where: {| Longitude: float; Latitude: float |}
        Description: string
        Risks: string list
    }

    type GuidelineLevelRecommendation = {
        GuidelineInfo: GuidelineInfo
        UserRecommendations: UserRecommendation list
    }

    type Roadmap = {
        UserId: string
        Status: RoadmapStatus
        Recommendations: GuidelineLevelRecommendation list
    }

    type NextQuestionResponse = {
        NextQuestionStore: QuestionStore Option
        UpdatedUser: User Option
    }
    
    type NextQuestionTopicOrAnswer = {
        NextQuestionAnswer: bool option
        NextQuestionTopic: BiometricRules list option
    }
    
    type NextQuestionStoreContext = {
        NextQuestionStore: QuestionStore
        CurrentGuidelineId: int
    }
    
    type WeightStatus = 
    | UnderWeight
    | NormalWeight
    | OverWeight
    | Obese
    
    with
        override this.ToString() =
            match this with
            | UnderWeight -> "Underweight"
            | NormalWeight -> "Normalweight"
            | OverWeight -> "Overweight"
            | Obese -> "Obese"
                
        static member FromString (s: string) =
            match toTitleCase s with
            | "Underweight" -> UnderWeight
            | "Normalweight" -> NormalWeight
            | "Overweight" -> OverWeight
            | "Obese" -> Obese
            | _ -> failwith (sprintf "Invalid WeightStatus: %s" s)
    
    

