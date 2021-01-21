namespace Guidelines
module Types =
    open System
    open FSharpPlus
    open Newtonsoft.Json
    open Fleece.Newtonsoft
    open Fleece.Newtonsoft.Operators

    type ICD = {
        Code: string
        Description: string
    } with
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
            | Screening -> "screening"
            | Behavior -> "behavior"
            | Treatment -> "treatment"
            | Test -> "test"
            | Genetic -> "genetic"
        static member FromString s =
            match s with
            | "screening" -> Screening
            | "behavior" -> Behavior
            | "treatment" -> Treatment
            | "test" -> Test
            | "genetic" -> Genetic
            | _ -> failwith "Not a valid option!"
            
    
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
            | GradeA -> "Grade A"
            | GradeB -> "Grade B"
            | GradeC -> "Grade C"
            | GradeD -> "Grade D"
            | GradeI -> "Grade I"
            | NoGrade -> "NA"
        static member FromString (s: string) =
            match s.ToLower() with
            | "grade a" -> GradeA
            | "grade b" -> GradeB
            | "grade c" -> GradeC
            | "grade d" -> GradeD
            | "grade i" -> GradeI
            | "na" -> NoGrade
            | _ -> failwith "Invalid grade!"
    
    type Periodicity =
        | Nothing
        | OneTime
        | Periodical
        | Repeated
        | EveryXYears of int
        override this.ToString() =
            match this with
            | Nothing -> "NA"
            | OneTime -> "One Time"
            | Periodical -> "Periodical"
            | Repeated -> "Repeated"
            | EveryXYears x -> "Every " + (string x) + " years"
        static member FromString (s: string) =
            match s.ToLower() with
            | "na" -> Nothing
            | "one time" -> OneTime
            | "periodical" -> Periodical
            | "repeated" -> Repeated
            | _ when s.StartsWith("every") && s.EndsWith("years") ->
                match Int32.TryParse(s.Replace("every", "").Replace("years", "")) with
                | false, _ -> failwith "Invalid Input! - check numbers of years"
                | true, v -> EveryXYears v 
            | _ -> failwith "Invalid Input!"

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
            | _ -> failwith "Not a valid comparator." 

    type MedicalCondition =
        | ICD of ICD
        | Other of string
    with
        static member JsonObjCodec =
            ICD <!> jreq "MedicalCondition" (function ICD(v) -> Some v | _ -> None)            
            <|> (Other <!> jreq "MedicalCondition" (function Other v -> Some v | _ -> None))
    
    type ScoreType =
        | BMI
        | Other of string //TODO: look what other types of scores we need
    with
        override this.ToString() =
            match this with
            | BMI -> "BMI"
            | Other s -> s
        static member FromString s =
            match s with
            | "BMI" -> BMI
            | _ -> Other s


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
            | Glycemia -> "Glycemia"
            | Specified s -> s
        static member FromString s =
            match s with
            | "SBP" -> SBP
            | "DBP" -> DBP
            | "Glycemia" -> Glycemia
            | _ -> Specified s            

    type ScoreMeasure = decimal
    
    type BiometricMeasure = {
        Value: decimal
        UoM: string option
    } with
        static member JsonObjCodec =
            fun va uom -> {
                Value = va
                UoM = if uom = "NA" then None else Some uom
            }
            <!> jreq "Value" (Some << fun bm -> bm.Value)
            <*> jreq "UoM" (Some << fun bm -> if bm.UoM |> Option.isNone then "NA" else bm.UoM |> Option.get)
    
    type UserID = {
        Id: string
    }
    
    type AgeMeasure =
        | Years of decimal
        | Months of decimal
        | Weeks of decimal
    with
        override this.ToString() =
            match this with
            | Years y -> string y + " years"
            | Months m -> string m + " months"
            | Weeks w -> string w + " weeks"
        static member FromString (s: string) =
            match s with
            | _ when s.EndsWith("years") -> Years (Decimal.Parse(s.Replace("years", "")))
            | _ when s.EndsWith("months") -> Months (Decimal.Parse(s.Replace("months", "")))
            | _ when s.EndsWith("weeks") -> Weeks (Decimal.Parse(s.Replace("weeks", "")))
                
        
    type SexMeasure =
        | Female
        | Male
        | Other of string
    with
        override this.ToString() =
            match this with
            | Female -> "female"
            | Male -> "male"
            | Other s -> s
        static member FromString (s: string) =
            match s.ToLower() with
            | "female" -> Female
            | "male" -> Male
            | other -> Other other
        
    type BiometricRules =
        | Age of Comparator * AgeMeasure
        | Glycemia of Comparator * BiometricMeasure
        | Biometric of BiometricType * Comparator * BiometricMeasure
        | Sex of SexMeasure
        | MedicalCondition of MedicalCondition
        | Score of ScoreType * Comparator * ScoreMeasure
    // with
    //     static member JsonObjCodec =
    //         Age <!> jreq "Age" (function Age (comp, ageMeasure) -> Some (comp |> string, ageMeasure |> string) | _ -> None)
    //         <|> (Glycemia <!> jreq "Glycemia" (function Glycemia (comp, bioMeasure) -> Some (comp |> string, bioMeasure) | _ -> None))
    //         <|> (Biometric <!> jreq "BiometricRule" (function Biometric (bt, comp, bm) -> Some (bt |> string, comp |> string, bm) | _ -> None))
    //         <|> (Sex <!> jreq "Sex" (function Sex s -> Some (s |> string) | _ -> None))
    //         <|> (BiometricRules.MedicalCondition <!> jreq "MedicalCondition" (function BiometricRules.MedicalCondition x -> Some (x) | _ -> None))
    //         <|> (Score <!> jreq "Score" (function Score (st, comp, scoreMeasure) -> Some (st |> string, comp |> string, scoreMeasure) | _ -> None))
        
    type LogicalRules =
        | AND of LogicalRules * LogicalRules
        | OR of LogicalRules * LogicalRules
        | Any of LogicalRules list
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

    type UserSeed = {
        Id: string
        DateBirth: DateTime
        Country: string
        Sex: SexMeasure
        Weight: BiometricMeasure
        Height: BiometricMeasure
        LastSeedMod: int64
    }
    type UTCTick = int64
    type User = {
        Id: string
        DateBirth: DateTime
        Country: string
        Age: AgeMeasure
        Sex: SexMeasure
        Weight: BiometricMeasure
        Height: BiometricMeasure
        LastSeedMod: int64
        MedicalConditions: {| MedicalCondition: MedicalCondition; LastMod: UTCTick |} list
        RejectedMedicalConditions: {| RejectedMedicalCondition: MedicalCondition; LastMod: UTCTick |} list
        Scores: {| ScoreType: ScoreType; ScoreMeasure: ScoreMeasure; LastMod: UTCTick |} list
        Biometrics: {| BiometricType: BiometricType; BiometricMeasure: BiometricMeasure; LastMod: UTCTick |} list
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

    type RoadmapStatus =
        | Complete
        | Incomplete

    type Roadmap = {
        UserId: string
        Status: RoadmapStatus
        Recommendations: GuidelineLevelRecommendation list
    }

    

