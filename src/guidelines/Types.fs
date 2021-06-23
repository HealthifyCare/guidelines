namespace Guidelines

module Types =
    open System
    open FSharpPlus
    open Fleece.Newtonsoft
    open Fleece.Newtonsoft.Operators
    open Questions
    open System.Text.RegularExpressions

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
        | Intervention
        | NoType
    with
        override this.ToString() =  
            match this with
            | Screening -> "Screening"
            | Behavior -> "Behavior"
            | Treatment -> "Treatment"
            | Test -> "Test"
            | Genetic -> "Genetic"
            | Intervention -> "Intervention"
            | NoType -> "NoType"
            
        static member FromString s =
            match toTitleCase s with
            | "Screening" -> Screening
            | "Behavior" -> Behavior
            | "Treatment" -> Treatment
            | "Test" -> Test
            | "Genetic" -> Genetic
            | "Intervention" -> Intervention
            | "NoType" -> NoType
            | _ -> failwith (sprintf "Invalid RecommendationType: %s" s)
            
    type RecommendationImportance =
        | LifeSaving
        | PersonalChoice
        | WellBeing
        | NoImportance
    with
        override this.ToString() =  
            match this with
            | LifeSaving -> "LifeSaving"
            | PersonalChoice -> "PersonalChoice"
            | WellBeing -> "WellBeing"
            | NoImportance -> ""
            
        static member FromString s =
            match s with
            | "LifeSaving" -> LifeSaving
            | "PersonalChoice" -> PersonalChoice
            | "WellBeing" -> WellBeing
            | "" -> NoImportance
            | _ -> failwith (sprintf "Invalid RecommendationImportance: %s" s)            
            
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
        | EveryXMonths of int
    with
        override this.ToString() =
            match this with
            | Nothing -> "NA"
            | OneTime -> "OneTime"
            | Periodical -> "Periodical"
            | Repeated -> "Repeated"
            | EveryXYears x -> "Every " + (string x) + " Years"
            | EveryXMonths x -> "Every " + (string x) + " Months"
            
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
    
    type Recommendation = {
        ID: string
        Title: string
        OneLiner: string
        Type: RecommendationType
        Importance: RecommendationImportance
        Description: string
        Why: string
        What: string
        ScreeningRisks: string
        ScreeningBenefits: string
        Grade: Grade
        Periodicity: Periodicity
        ICD: ICD option
    } with
        static member JsonObjCodec =
            (fun id tt ol tp imp desc why what sr sb gr per icd -> {
                ID = id
                Title = tt
                OneLiner = ol
                Type = tp |> RecommendationType.FromString
                Importance= imp |> RecommendationImportance.FromString
                Description = desc
                Why =  why
                What = what
                ScreeningRisks = sr
                ScreeningBenefits = sb
                Grade = gr |> Grade.FromString
                Periodicity = per |> Periodicity.FromString
                ICD = icd
            })
            
            <!> jreq "Id" (Some << fun x -> x.ID)
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Type" (Some << fun x -> x.Type.ToString())
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "Why" (Some << fun x -> x.Why)
            <*> jreq "What" (Some << fun x -> x.What)
            <*> jreq "ScreeningRisks" (Some << fun x -> x.ScreeningRisks)
            <*> jreq "ScreeningBenefits" (Some << fun x -> x.ScreeningBenefits)
            <*> jreq "Grade" (Some << fun x -> x.Grade.ToString())
            <*> jreq "Periodicity" (Some << fun x -> x.Periodicity.ToString())
            <*> jopt "ICD" (fun x -> x.ICD)
            
    type RawRecommendation = {
        Grade: Grade
        Text: string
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
        | Multiple of GuidelineRecommendation list
        | Single of GuidelineRecommendation list
        | Raw of RawRecommendation
    with
        static member JsonObjCodec =
            Recommendation <!> jreq "Recommendation" (function Recommendation(v) -> Some v | _ -> None)            
            <|> (Multiple <!> jreq "Multiple" (function Multiple v -> Some v | _ -> None))            
            <|> (Single <!> jreq "Single" (function Single v -> Some v | _ -> None))
            <|> (Raw <!> jreq "Raw" (function Raw s -> Some s | _ -> None))        

    // Not sure if the Json conversion is correct.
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
                let otherRegex = Regex(Regex.Escape("Other "));
                MedicalCondition.Other (otherRegex.Replace(ts, "", 1))
            | _ -> failwith (sprintf "Invalid MedicalCondition: %s" ts)
            
        static member JsonObjCodec =
            ICD <!> jreq "ICD" (function ICD v -> Some v | _ -> None)            
            <|> (Other <!> jreq "Other" (function Other v -> Some v | _ -> None))
 
    type ScoreType =
        | BMI
        | OST
        | ORAI
        | OSIRIS
        | SCORE
        | FRAX
        | Other of string //TODO: look what other types of scores we need, and what info we need to calculate them.
    with
        override this.ToString() =
            match this with
            | BMI -> "BMI"
            | OST -> "OST"
            | ORAI -> "ORAI"
            | OSIRIS -> "OSIRS"
            | SCORE -> "SCORE"
            | FRAX -> "FRAX"
            | Other s -> s
            
        static member FromString s =
            match s with
            | "BMI" -> BMI
            | "OST" -> OST
            | "ORAI" -> ORAI
            | "OSIRS" -> OSIRIS
            | "SCORE" -> SCORE
            | "FRAX" -> FRAX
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
            | Specified s -> s.ToUpper()
            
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
            
        static member private comparatorInitialPossibleChar = ['<'; '>'; '='] |> List.toArray
        
        static member private extractComponents (biometricRuleString: string) typeAsString =
            let typeRegex = Regex(Regex.Escape(typeAsString))
            let noRuleTypeString = typeRegex.Replace(biometricRuleString, "", 1).Trim()
            let comparatorIndex = noRuleTypeString.IndexOfAny(BiometricRules.comparatorInitialPossibleChar)
            let componentType = noRuleTypeString.Substring(0, comparatorIndex).Trim()
            let noRuleTypeAndComponentTypeString = noRuleTypeString.Replace(componentType, "").Trim()
            let comparatorType = noRuleTypeAndComponentTypeString.Split(" ").[0]
            let componentMeasureString = noRuleTypeAndComponentTypeString.Replace(comparatorType, "").Trim()
            
            componentType, comparatorType, componentMeasureString
            
        static member FromString (s: string) =
            let tokens = s.Split(" ")

            match s with
            | _ when s.StartsWith("Age ") ->
                Age(Comparator.FromString tokens.[1], AgeMeasure.FromString (s.Replace(tokens.[0], "").Replace(tokens.[1], "") |> trim))
            | _ when s.StartsWith("Glycemia ") ->
                Glycemia(Comparator.FromString tokens.[1], BiometricMeasure.FromString (s.Replace(tokens.[0], "").Replace(tokens.[1], "") |> trim))
            | _ when s.StartsWith("Biometric ") ->
                let biometricType, biometricComparator, biometricMeasure = BiometricRules.extractComponents s "Biometric "                
                Biometric(BiometricType.FromString biometricType, Comparator.FromString biometricComparator, BiometricMeasure.FromString biometricMeasure)
            | _ when s.StartsWith("Sex ") ->
                Sex(SexMeasure.FromString tokens.[1])
            | _ when s.StartsWith("MedicalCondition ") ->
                MedicalCondition(MedicalCondition.FromString (s.Replace(tokens.[0], "")))
            | _ when s.StartsWith("Score ") ->
                let scoreType, scoreComparator, scoreMeasure = BiometricRules.extractComponents s "Score "
                Score(ScoreType.FromString scoreType, Comparator.FromString scoreComparator, Decimal.Parse scoreMeasure)
            | _ -> failwith (sprintf "Invalid BiometricRules: %s" s)
            
        static member JsonObjCodec =
            [Age <!> jreq "Age" (function Age (comp, ageMeasure) -> Some (comp, ageMeasure) | _ -> None)
             Glycemia <!> jreq "Glycemia" (function Glycemia (comp, bioMeasure) -> Some (comp, bioMeasure) | _ -> None)
             Biometric <!> jreq "Biometric" (function Biometric (bt, comp, bm) -> Some (bt, comp, bm) | _ -> None)
             Sex <!> jreq "Sex" (function Sex s -> Some (s) | _ -> None)
             MedicalCondition <!> jreq "MedicalCondition" (function MedicalCondition x -> Some x | _ -> None)
             Score <!> jreq "Score" (function Score (st, comp, scoreMeasure) -> Some (st, comp, scoreMeasure) | _ -> None)
            ] |> jchoice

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
                
            static member ToJson t =
                JString (t.ToString())
        
            static member OfJson j =
                match j with
                | JString s -> Ok (RoadmapStatus.FromString s)
                | _ -> Error (Uncategorized (sprintf "Jstring expected in: %A" j))
        
    type QuestionStore = {
        QuestionId: string
        SourceGuidelineId: int
        Question: SimpleQuestion
        BiometricRules: BiometricRules list
        LastMod: UTCTick
    } with
        static member JsonObjCodec =
            (fun qid s q b l -> {QuestionId = qid; SourceGuidelineId = s; Question = q; BiometricRules = b; LastMod = l})
            <!> jreq "QuestionId" (Some << fun x -> x.QuestionId)
            <*> jreq "SourceGuidelineId" (Some << fun x -> x.SourceGuidelineId)
            <*> jreq "Question" (Some << fun x -> x.Question)
            <*> jreq "BiometricRules" (Some << fun x -> x.BiometricRules)
            <*> jreq "LastMod" (Some << fun x -> x.LastMod)
    
    type MedicalConditionStore = {
        MedicalCondition: MedicalCondition
        LastMod: UTCTick
    } with
        static member JsonObjCodec =
            (fun mc l -> {MedicalCondition = mc; LastMod = l;})
            <!> jreq "MedicalCondition" (Some << fun x -> x.MedicalCondition)
            <*> jreq "LastMod" (Some << fun x -> x.LastMod)
    
    type RejectedMedicalConditionStore = {
        RejectedMedicalCondition: MedicalCondition
        LastMod: UTCTick
    } with
        static member JsonObjCodec =
            (fun rmc l -> {RejectedMedicalCondition = rmc; LastMod = l;})
            <!> jreq "RejectedMedicalCondition" (Some << fun x -> x.RejectedMedicalCondition)
            <*> jreq "LastMod" (Some << fun x -> x.LastMod)
    
    type ScoreStore = {
        ScoreType: ScoreType
        ScoreMeasure: ScoreMeasure
        LastMod: UTCTick
    } with
        static member JsonObjCodec =
            (fun st sm l -> {ScoreType = st; ScoreMeasure = sm; LastMod = l;})
            <!> jreq "ScoreType" (Some << fun x -> x.ScoreType)
            <*> jreq "ScoreMeasure" (Some << fun x -> x.ScoreMeasure)
            <*> jreq "LastMod" (Some << fun x -> x.LastMod)
    
    type BiometricStore = {
        BiometricType: BiometricType
        BiometricMeasure: BiometricMeasure
        LastMod: UTCTick
    } with
        static member JsonObjCodec =
            (fun bt bm l -> {BiometricType = bt; BiometricMeasure = bm; LastMod = l;})
            <!> jreq "BiometricType" (Some << fun x -> x.BiometricType)
            <*> jreq "BiometricMeasure" (Some << fun x -> x.BiometricMeasure)
            <*> jreq "LastMod" (Some << fun x -> x.LastMod)
    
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
    } with
      static member JsonObjCodec =
        (fun id db co ag se we he lm rs lid qs mc rmc sc bi ->
          {Id = id; DateBirth = db; Country = co; Age = ag; Sex = se;  Weight = we; Height = he;
           LastMod = lm; RoadmapStatus = rs; LastProcessedGuidelineId = lid; QuestionsStore = qs;
           MedicalConditions = mc; RejectedMedicalConditions = rmc; Scores = sc; Biometrics = bi })
            
        <!> jreq "Id" (Some << fun x -> x.Id)
        <*> jreq "DateBirth" (Some << fun x -> x.DateBirth)
        <*> jreq "Country" (Some << fun x -> x.Country)
        <*> jreq "Age" (Some << fun x -> x.Age)
        <*> jreq "Sex" (Some << fun x -> x.Sex)
        <*> jreq "Weight" (Some << fun x -> x.Weight)
        <*> jreq "Height" (Some << fun x -> x.Height)
        <*> jreq "LastMod" (Some << fun x -> x.LastMod)
        <*> jreq "RoadmapStatus" (Some << fun x -> x.RoadmapStatus)
        <*> jreq "LastProcessedGuidelineId" (Some << fun x -> x.LastProcessedGuidelineId)
        <*> jreq "QuestionsStore" (Some << fun x -> x.QuestionsStore)
        <*> jreq "MedicalConditions" (Some << fun x -> x.MedicalConditions)
        <*> jreq "RejectedMedicalConditions" (Some << fun x -> x.RejectedMedicalConditions)
        <*> jreq "Scores" (Some << fun x -> x.Scores)
        <*> jreq "Biometrics" (Some << fun x -> x.Biometrics)
    
    type Coordinates = {
        Longitude: float
        Latitude: float
    } with
        static member JsonObjCodec =
            (fun long lat -> {
                Longitude = long
                Latitude = lat
            })
            <!> jreq "Longitude" (Some << fun x -> x.Longitude)
            <*> jreq "Latitude" (Some << fun x -> x.Latitude)
        
    type UserRecommendation = {
        ScreeningId: string        
        RecommendationId: string
        Title: string
        OneLiner: string
        Type: RecommendationType
        Importance: RecommendationImportance
        Description: string
        Why: string
        What: string
        When: DateTime
        Where: Coordinates // How do we solve this?
        ScreeningRisks: string
        ScreeningBenefits: string
        Periodicity: Periodicity
    } with
        static member JsonObjCodec =
            (fun id rid tt  ol tp imp desc why what whe where sr sb per -> {
                ScreeningId = id
                RecommendationId = rid 
                Title = tt
                OneLiner = ol
                Type = tp |> RecommendationType.FromString
                Importance = imp |> RecommendationImportance.FromString
                Description = desc
                Why = why
                What = what
                When = whe
                Where = where
                ScreeningRisks = sr
                ScreeningBenefits = sb
                Periodicity = per |> Periodicity.FromString
            })
            <!> jreq "ScreeningId" (Some << fun x -> x.ScreeningId)
            <*> jreq "RecommendationId" (Some << fun x -> x.RecommendationId)
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Type" (Some << fun x -> x.Type.ToString())
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "Why" (Some << fun x -> x.Why)
            <*> jreq "What" (Some << fun x -> x.What)
            <*> jreq "When" (Some << fun x -> x.When)
            <*> jreq "Where" (Some << fun x -> x.Where)
            <*> jreq "ScreeningRisks" (Some << fun x -> x.ScreeningRisks)
            <*> jreq "ScreeningBenefits" (Some << fun x -> x.ScreeningBenefits)
            <*> jreq "Periodicity" (Some << fun x -> x.Periodicity.ToString())

    type GuidelineInfo = {
        ID: string
        Name: string
        Link: string
        Description: string
        Multistage: bool
        Stages: string list
    } with 
        static member JsonObjCodec =
            (fun id nm lk desc ms stg  -> {
                ID = id
                Name = nm
                Link = lk
                Description = desc
                Multistage = ms
                Stages = stg
            })
            <!> jreq "ID" (Some << fun x -> x.ID)
            <*> jreq "Name" (Some << fun x -> x.Name)
            <*> jreq "Link" (Some << fun x -> x.Link)
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "Multistage" (Some << fun x -> x.Multistage)
            <*> jreq "Stages" (Some << fun x -> x.Stages)
        
    type GuidelineLevelRecommendation = {
        GuidelineInfo: GuidelineInfo
        UserRecommendations: UserRecommendation list
    } with
        static member JsonObjCodec =
            (fun ginf urec -> {GuidelineInfo = ginf; UserRecommendations = urec;})
            <!> jreq "GuidelineInfo" (Some << fun x -> x.GuidelineInfo)
            <*> jreq "UserRecommendations" (Some << fun x -> x.UserRecommendations)

    type Roadmap = {
        UserId: string
        Status: RoadmapStatus
        Recommendations: GuidelineLevelRecommendation list
    } with
        static member JsonObjCodec =
            (fun uid status reccs -> {UserId = uid; Status = status; Recommendations = reccs;})
            <!> jreq "UserId" (Some << fun x -> x.UserId)
            <*> jreq "Status" (Some << fun x -> x.Status)
            <*> jreq "Recommendations" (Some << fun x -> x.Recommendations)

    type NextQuestionPayload = {
        NextQuestionStore: QuestionStore Option
        UserState: User Option
    } with
        static member JsonObjCodec =
            (fun nqs us -> {NextQuestionStore = nqs; UserState = us;})
            <!> jreq "NextQuestionStore" (Some << fun x -> x.NextQuestionStore)
            <*> jreq "UserState" (Some << fun x -> x.UserState)
    
    (* Internal Types *) 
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
    
    type UserBackup = {
        DateAdded: UTCTick
        QuestionStore: QuestionStore
        UserState: User
    }
    
    type GuidelineData = {
        Info: GuidelineInfo
        Guideline: SelectionRules
        PotentialRecommendations: GuidelineRecommendation list
    }
    
    type NextQuestionTopicOrAnswer = {
        NextQuestionAnswer: bool option
        NextQuestionTopic: BiometricRules list option
    }
    
    type NextQuestionStoreContext = {
        NextQuestionStore: QuestionStore
        CurrentGuidelineId: int
    }
    

