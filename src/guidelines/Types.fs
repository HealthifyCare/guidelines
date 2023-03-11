namespace Guidelines

module Types =
    open System
    open FSharpPlus
    open BasicTypes
    open Fleece.Newtonsoft
    open Fleece.Newtonsoft.Operators
    open Questions
    open System.Text.RegularExpressions
    open Logger
    open TypesUtils  

    let logger = Logger.Logger("Types")
    
    type UserUpdatedStatus =
    | UserUpdateSuccess
    | UserUpdateFailure of string
    with
        override this.ToString() =
            match this with
            | UserUpdateSuccess -> "UserUpdateSuccess"
            | UserUpdateFailure error -> "UserUpdateFailure: " + error
            
        static member FromString (s: string) =
            match s with
            | "UserUpdateSuccess" -> UserUpdateSuccess
            | _ when s.StartsWith("UserUpdateFailure: ") ->
                UserUpdateFailure (s.Trim())
            | _ -> 
                logger.error("UserUpdatedStatus.FromString()", [s], "Invalid UserUpdatedStatus:")
                failwith (sprintf "Invalid UserUpdatedStatus: %s" s)
                
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (UserUpdatedStatus.FromString s)
            | _ ->
                logger.error("UserUpdatedStatus.OfJson()", [j], "Jstring expected in UserUpdatedStatus:")
                Error (Uncategorized (sprintf "Jstring expected in: %A" j))
    
    type WeightStatus = 
    | UnderWeight
    | NormalWeight
    | OverWeight
    | Obese
    
    with
        override this.ToString() =
            match this with
            | UnderWeight -> "ICD R63.6 Underweight"
            | NormalWeight -> "Other Normalweight"
            | OverWeight -> "ICD  R66.3 Overweight"
            | Obese -> "ICD E66.9 Obesity, unspecified"
                
        static member FromString (s: string) =
            match toTitleCase s with
            | "ICD R63.6 Underweight" -> UnderWeight
            | "Other Normalweight" -> NormalWeight
            | "ICD R66.3 Overweight" -> OverWeight
            | "ICD E66.9 Obesity, unspecified" -> Obese
            | _ ->
                logger.error("WeightStatus.FromString()", [s], "Invalid WeightStatus:")
                failwith (sprintf "Invalid WeightStatus: %s" s)

    type RecommendationCategory =
        | Screening
        | Behavior
        | Treatment
        | Test
        | Genetic
        | Intervention
        | NoCategory
    with
        override this.ToString() =  
            match this with
            | Screening -> "Screening"
            | Behavior -> "Behavior"
            | Treatment -> "Treatment"
            | Test -> "Test"
            | Genetic -> "Genetic"
            | Intervention -> "Intervention"
            | NoCategory -> "NoCategory"
            
        static member FromString s =
            match toTitleCase s with
            | "Screening" -> Screening
            | "Behavior" -> Behavior
            | "Treatment" -> Treatment
            | "Test" -> Test
            | "Genetic" -> Genetic
            | "Intervention" -> Intervention
            | "NoCategory" -> NoCategory
            | _ ->
                logger.error("RecommendationCategory.FromString()", [s], "Invalid RecommendationCategory:")
                failwith (sprintf "Invalid RecommendationCategory: %s" s)
            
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
            | _ ->
                logger.error("RecommendationImportance.FromString()", [s], "Invalid RecommendationImportance:")
                failwith (sprintf "Invalid RecommendationImportance: %s" s)            
            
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
            | NoGrade -> "No Grade"
            
        static member FromString (s: string) =
            match s with
            | "Grade A" -> GradeA
            | "Grade B" -> GradeB
            | "Grade C" -> GradeC
            | "Grade D" -> GradeD
            | "Grade I" -> GradeI
            | "No Grade" -> NoGrade
            | _ ->
                logger.error("Grade.FromString()", [s], "Invalid Grade:")
                failwith (sprintf "Invalid Grade: %s" s)
            
        static member ToJson grade =
            JString (grade.ToString())
        
        static member OfJson grade =
            match grade with
            | JString s -> Ok (Grade.FromString s)
            | _ ->
                logger.error("Grade.OfJson()", [grade], "Jstring expected in Grade:")
                Error (Uncategorized (sprintf "Jstring expected in Grade: %A" grade))            
    
    type Periodicity =
        | Nothing
        | OneTime
        | Repeated of string
        | EveryXYears of int
        | EveryXMonths of int
    with
        override this.ToString() =
            match this with
            | Nothing -> "NA"
            | OneTime -> "OneTime"
            | Repeated details -> "Repeated - " + details
            | EveryXYears period -> "Every " + (string period) + " Years"
            | EveryXMonths period -> "Every " + (string period) + " Months"
            
        static member FromString (s: string) =
            match s with
            | "NA" -> Nothing
            | "OneTime" -> OneTime
            | _ when s.StartsWith("Repeated -") ->
                Repeated (s.Replace("Repeated -", "").Trim())
            | _ when s.StartsWith("Every") && s.EndsWith("Years") ->
                match Int32.TryParse(s.Replace("Every", "").Replace("Years", "")) with
                | false, _ ->
                    logger.error("Periodicity.FromString()", [s], "Invalid Periodicity[Years]:")
                    failwith (sprintf "Invalid Periodicity[Years]: %s" s)
                | true, period -> EveryXYears period 
            | _ -> 
                logger.error("Periodicity.FromString()", [s], "Invalid Periodicity:")
                failwith (sprintf "Invalid Periodicity: %s" s) 
            
    type SimpleRecommendation = {
        ID: string
        Title: string
        OneLiner: string
        Category: RecommendationCategory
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
                Category = tp |> RecommendationCategory.FromString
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
            <*> jreq "Category" (Some << fun x -> x.Category.ToString())
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "Why" (Some << fun x -> x.Why)
            <*> jreq "What" (Some << fun x -> x.What)
            <*> jreq "ScreeningRisks" (Some << fun x -> x.ScreeningRisks)
            <*> jreq "ScreeningBenefits" (Some << fun x -> x.ScreeningBenefits)
            <*> jreq "Grade" (Some << fun x -> x.Grade.ToString())
            <*> jreq "Periodicity" (Some << fun x -> x.Periodicity.ToString())
            <*> jopt "ICD" (fun x -> x.ICD)
            
    type RawRecommendation = string
    
    type Rank = int
    
    type RecommendationRelation =
    | AND 
    | OR
    
    with
        override this.ToString() =  
        match this with
        | AND -> "AND"
        | OR -> "OR"
        
        static member FromString (s: string) =
            match s with
            | "AND" -> AND
            | "OR" -> OR
            | _ ->
                logger.error("RecommendationRelation.FromString()", [s], "Invalid RecommendationRelation:")
                failwith (sprintf "Invalid RecommendationRelation: %s" s)
            
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (RecommendationRelation.FromString s)
            | _ ->
                logger.error("RecommendationRelation.OfJson()", [j], "Jstring expected in RecommendationRelation:")
                Error (Uncategorized (sprintf "Jstring expected in: %A" j))
            
    type NestedRecommendationRelation = {
        ParentId: string
        FirstId: string
        SecondId: string
        Relation: RecommendationRelation
    } with
        static member JsonObjCodec =
            (fun pid fid sid rel -> {
                ParentId = pid
                FirstId = fid
                SecondId = sid
                Relation = rel
            })            
            
            <!> jreq "ParentId" (Some << fun x -> x.ParentId)
            <*> jreq "FirstId" (Some << fun x -> x.FirstId)
            <*> jreq "SecondId" (Some << fun x -> x.SecondId)
            <*> jreq "Relation" (Some << fun x -> x.Relation)
            
    type SequentialRecommendationRank = {
        ParentId: string
        RecommendationId: string
        Rank: Rank
    } with
        static member JsonObjCodec =
            (fun pid rid rnk -> {
                ParentId = pid
                RecommendationId = rid
                Rank = rnk
            })            
            <!> jreq "ParentId" (Some << fun x -> x.ParentId)
            <*> jreq "RecommendationId" (Some << fun x -> x.RecommendationId)
            <*> jreq "Rank" (Some << fun x -> x.Rank)            

    type GuidelineRecommendation =
        | SimpleRecommendation of SimpleRecommendation
        | ComposedRecommendation of ComposedRecommendation
        | SequentialRecommendation of SequentialRecommendation
        | NestedRecommendation of NestedRecommendation
        | Raw of RawRecommendation
    with
        static member JsonObjCodec =
            SimpleRecommendation <!> jreq "SimpleRecommendation" (function SimpleRecommendation v -> Some v | _ -> None)            
            <|> (ComposedRecommendation <!> jreq "ComposedRecommendation" (function ComposedRecommendation v -> Some v | _ -> None))
            <|> (SequentialRecommendation <!> jreq "SequentialRecommendation" (function SequentialRecommendation v -> Some v | _ -> None))
            <|> (NestedRecommendation <!> jreq "NestedRecommendation" (function NestedRecommendation v -> Some v | _ -> None))
            <|> (Raw <!> jreq "Raw" (function Raw v -> Some v | _ -> None))
    
    and ComposedRecommendation = {
        ID: string
        Title: string
        OneLiner: string
        Importance: RecommendationImportance
        Description: string
        Relation: RecommendationRelation
        RecommendationsList: GuidelineRecommendation list
    } with
        static member JsonObjCodec =
            (fun id tt ol imp desc rel rl -> {
                ID = id
                Title = tt
                OneLiner = ol
                Importance = imp |> RecommendationImportance.FromString
                Description = desc
                Relation = rel
                RecommendationsList = rl
            })            
            
            <!> jreq "Id" (Some << fun x -> x.ID)
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "Relation" (Some << fun x -> x.Relation)
            <*> jreq "RecommendationsList" (Some << fun x -> x.RecommendationsList)
            
    and NestedRecommendation = {
        ID: string
        Title: string
        OneLiner: string
        Importance: RecommendationImportance
        Description: string
        NestedRelations: NestedRecommendationRelation list
        RecommendationsList: GuidelineRecommendation list
    } with
        static member JsonObjCodec =
            (fun id tt ol imp desc rel rl -> {
                ID = id
                Title = tt
                OneLiner = ol
                Importance = imp |> RecommendationImportance.FromString
                Description = desc
                NestedRelations = rel
                RecommendationsList = rl
            })            
            
            <!> jreq "Id" (Some << fun x -> x.ID)
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "NestedRelations" (Some << fun x -> x.NestedRelations)
            <*> jreq "RecommendationsList" (Some << fun x -> x.RecommendationsList)
    
    and SequentialRecommendation = {
        ID: string
        Title: string
        OneLiner: string
        Importance: RecommendationImportance
        Description: string
        SequentialRelations: SequentialRecommendationRank list
        RecommendationsList: GuidelineRecommendation list
    } with
        static member JsonObjCodec =
            (fun id tt ol desc imp rel rl -> {
                ID = id
                Title = tt
                OneLiner = ol
                Importance = imp |> RecommendationImportance.FromString
                Description = desc
                SequentialRelations = rel
                RecommendationsList = rl
            })            
            
            <!> jreq "Id" (Some << fun x -> x.ID)
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "SequentialRelations" (Some << fun x -> x.SequentialRelations)
            <*> jreq "RecommendationsList" (Some << fun x -> x.RecommendationsList)               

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
            | _ ->
                logger.error("Comparator.FromString()", [s], "Invalid Comparator:")
                failwith (sprintf "Invalid Comparator: %s" s) 
            
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (Comparator.FromString s)
            | _ ->
                logger.error("Comparator.OfJson()", [j], "Jstring expected in Comparator:")
                Error (Uncategorized (sprintf "Jstring expected in: %A" j))

    [<CustomEquality; CustomComparison>]
    type MedicalCondition =
        | ICD of ICD
        | Other of string
    with
    
        override this.ToString() =
            match this with
            | ICD icd -> "ICD " + icd.ToString()
            | Other s -> "Other " + (s |> firstLetterUp)
        
        static member FromString (s: string) =
            let ts = s |> trim
            match ts with
            | _ when ts.StartsWith("ICD") ->
                MedicalCondition.ICD (ICD.FromString (ts.Replace("ICD ", "").Trim() |> firstLetterUp))
            | _ when ts.StartsWith("Other") ->
                let otherRegex = Regex(Regex.Escape("Other "));
                MedicalCondition.Other (otherRegex.Replace(ts, "", 1).Trim() |> firstLetterUp)
            | _ ->
                logger.error("MedicalCondition.FromString()", [s], "Invalid MedicalCondition:")
                failwith (sprintf "Invalid MedicalCondition: %s" ts)
            
        static member JsonObjCodec =
            ICD <!> jreq "ICD" (function ICD v -> Some v | _ -> None)            
            <|> (Other <!> jreq "Other" (function Other v -> Some (firstLetterUp v) | _ -> None))
            
        override this.GetHashCode() = this.ToString().GetHashCode()
        
        member private this.InternalEqual (next: Object) = 
            match next with
            | :? MedicalCondition as nextMedicalCondition ->
                match nextMedicalCondition with
                | ICD nextICD ->
                    match this with
                    | ICD thisICD ->
                        thisICD.ToString().ToLower() = nextICD.ToString().ToLower()
                    | Other _ -> false
                | Other nextOther ->
                    match this with
                    | ICD _ -> false
                    | Other thisOther ->
                        thisOther.ToString().ToLower() = nextOther.ToString().ToLower()
            | _ -> false
            
        member this.CompareTo (next: Object) = 
            match next with
            | :? MedicalCondition as nextMedicalCondition ->
                match nextMedicalCondition with
                | ICD nextICD ->
                    match this with
                    | ICD thisICD ->
                        thisICD.ToString().ToLower().CompareTo (nextICD.ToString().ToLower())
                    | Other thisOther ->
                        thisOther.ToString().ToLower().CompareTo (nextICD.ToString().ToLower())
                | Other nextOther ->
                    match this with
                    | ICD thisICD ->
                        thisICD.ToString().ToLower().CompareTo (nextOther.ToString().ToLower())
                    | Other thisOther ->
                        thisOther.ToString().ToLower().CompareTo (nextOther.ToString().ToLower())
            | _ -> -1            
            
        interface IEquatable<MedicalCondition> with
            member this.Equals next =
                this.InternalEqual next
        
        override this.Equals next =
            this.InternalEqual next
            
        interface IComparable with
            member this.CompareTo other =
                match other with
                | :? MedicalCondition as mc -> (this :> IComparable<_>).CompareTo mc
                | _ -> -1
                
        interface IComparable<MedicalCondition> with
            member this.CompareTo other = this.CompareTo other
 
    [<CustomEquality; CustomComparison>]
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
            | _ ->
                logger.error("ScoreType.OfJson()", [j], "Jstring expected in ScoreType:")
                Error (Uncategorized (sprintf "Jstring expected in: %A" j))
                
        override this.GetHashCode() = this.ToString().GetHashCode()
        
                
        member private this.InternalEqual (next: Object) = 
            match next with
            | :? ScoreType as nextScoreType ->
                match nextScoreType with
                | Other nextOther ->
                    match this with
                    | Other thisOther ->
                        thisOther.ToLower() = nextOther.ToLower()
                    | BMI | OST | ORAI | OSIRIS | SCORE | FRAX -> false
                | BMI | OST | ORAI | OSIRIS | SCORE | FRAX ->
                    match this with
                    | Other _ -> false
                    | BMI | OST | ORAI | OSIRIS | SCORE | FRAX ->
                        this.ToString() = next.ToString()
            | _ -> false
            
        member this.CompareTo (next: Object) = 
            match next with
            | :? ScoreType as nextScoreType ->
                match nextScoreType with
                | Other nextOther ->
                    match this with
                    | Other thisOther ->
                        thisOther.ToString().CompareTo (nextOther.ToString())
                    | BMI | OST | ORAI | OSIRIS | SCORE | FRAX -> 
                        this.ToString().CompareTo (nextOther.ToString())
                | BMI | OST | ORAI | OSIRIS | SCORE | FRAX ->
                    match this with
                    | Other thisOther ->
                        thisOther.ToString().CompareTo (next.ToString())
                    | BMI | OST | ORAI | OSIRIS | SCORE | FRAX ->
                        this.ToString().CompareTo (next.ToString())
            | _ -> -1
        
        interface IEquatable<ScoreType> with
            member this.Equals next =
                this.InternalEqual next
        
        override this.Equals next =
            this.InternalEqual next
            
        interface IComparable with
            member this.CompareTo other =
                match other with
                | :? ScoreType as st -> (this :> IComparable<_>).CompareTo st
                | _ -> -1            
            
        interface IComparable<ScoreType> with
            member this.CompareTo other = this.CompareTo other
                
    [<CustomEquality; CustomComparison>]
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
            | Specified s -> s |> firstLetterUp
            
        static member FromString (s:String) =
            match s.Trim().ToUpper() with
            | "SBP" | "SYSTOLIC BLOOD PRESSURE" -> SBP
            | "DBP" | "DIASTOLIC BLOOD PRESSURE" -> DBP
            | "GLYCEMIA" -> Glycemia
            | _ -> Specified (s |> firstLetterUp)
                    
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (BiometricType.FromString s)
            | _ ->
                logger.error("BiometricType.OfJson()", [j], "Jstring expected in BiometricType:")
                Error (Uncategorized (sprintf "Jstring expected in: %A" j))
                
        override this.GetHashCode() = this.ToString().GetHashCode()
        
        member private this.InternalEqual (next: Object) = 
            match next with
            | :? BiometricType as nextBiometricType ->
                match nextBiometricType with
                | Specified nextSpecified ->
                    match this with
                    | Specified thisSpecified ->
                        thisSpecified.ToLower() = nextSpecified.ToLower()
                    | SBP | DBP | Glycemia -> false
                | SBP | DBP | Glycemia ->
                    match this with
                    | Specified _ -> false
                    | SBP | DBP | Glycemia ->
                        this.ToString() = next.ToString()
            | _ -> false
            
        member this.CompareTo (next: Object) = 
            match next with
            | :? BiometricType as nextBiometricType ->
                match nextBiometricType with
                | Specified nextSpecified ->
                    match this with
                    | Specified thisSpecified ->
                        thisSpecified.ToString().CompareTo (nextSpecified.ToString())
                    | SBP | DBP | Glycemia -> 
                        this.ToString().CompareTo (nextSpecified.ToString())
                | SBP | DBP | Glycemia ->
                    match this with
                    | Specified thisSpecified ->
                        thisSpecified.ToString().CompareTo (next.ToString())
                    | SBP | DBP | Glycemia ->
                        this.ToString().CompareTo (next.ToString())
            | _ -> -1
        
        interface IEquatable<BiometricType> with
            member this.Equals next =
                this.InternalEqual next
        
        override this.Equals next =
            this.InternalEqual next
            
        interface IComparable with
            member this.CompareTo other =
                match other with
                | :? BiometricType as bt -> (this :> IComparable<_>).CompareTo bt
                | _ -> -1                
            
        interface IComparable<BiometricType> with
            member this.CompareTo other = this.CompareTo other

    type ScoreMeasure = decimal
        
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
            | _ ->
                logger.error("SexMeasure.OfJson()", [j], "Jstring expected in SexMeasure:")
                Error (Uncategorized (sprintf "Jstring expected in: %A" j))
        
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
            
        member this.ToComparingString() =
            this.ToString().Trim().ToLower()
            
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
            | _ ->
                logger.error("BiometricRules.FromString()", [s], "Invalid BiometricRules:")
                failwith (sprintf "Invalid BiometricRules: %s" s)
            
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
                | _ ->
                    logger.error("RoadmapStatus.FromString()", [s], "Invalid RoadmapStatus:")
                    failwith (sprintf "Invalid RoadmapStatus: %s" s)
                
            static member ToJson t =
                JString (t.ToString())
        
            static member OfJson j =
                match j with
                | JString s -> Ok (RoadmapStatus.FromString s)
                | _ ->
                    logger.error("RoadmapStatus.OfJson()", [j], "Jstring expected in RoadmapStatus:")
                    Error (Uncategorized (sprintf "Jstring expected in: %A" j))
        
    [<CustomEquality; CustomComparison>]        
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
            
        interface IEquatable<QuestionStore> with
            member this.Equals other =
                other.QuestionId.Equals this.QuestionId &&
                other.SourceGuidelineId.Equals this.SourceGuidelineId &&
                other.Question.Equals this.Question &&
                other.BiometricRules.Equals this.BiometricRules
                
        interface IComparable with
            member this.CompareTo other =
                match other with
                | :? QuestionStore as qs -> (this :> IComparable<_>).CompareTo qs
                | _ -> -1                   
            
        interface IComparable<QuestionStore> with
            member this.CompareTo other = other.QuestionId.CompareTo this.QuestionId          
            
        override this.Equals other =
            match other with
            | :? QuestionStore as qs -> (this :> IEquatable<_>).Equals qs
            | _ -> false
        
        override this.GetHashCode () = this.GetHashCode()                    
    
    [<CustomEquality; CustomComparison>]  
    type MedicalConditionStore = {
        MedicalCondition: MedicalCondition
        LastMod: UTCTick
    } with
        static member JsonObjCodec =
            (fun mc l -> {MedicalCondition = mc; LastMod = l;})
            <!> jreq "MedicalCondition" (Some << fun x -> x.MedicalCondition)
            <*> jreq "LastMod" (Some << fun x -> x.LastMod)
            
        static member FromString (s: string) =
            { MedicalCondition = MedicalCondition.FromString s;
              LastMod = DateTimeOffset.Now.ToUnixTimeSeconds() }
            
        interface IEquatable<MedicalConditionStore> with
            member this.Equals other =
                other.MedicalCondition.Equals this.MedicalCondition
            
        override this.Equals other =
            match other with
            | :? MedicalConditionStore as mcs -> (this :> IEquatable<_>).Equals mcs
            | _ -> false
        
        override this.GetHashCode () = this.MedicalCondition.GetHashCode()
        
        interface IComparable with
            member this.CompareTo other =
                match other with
                | :? MedicalConditionStore as mcs -> (this :> IComparable<_>).CompareTo mcs
                | _ -> -1

        interface IComparable<MedicalConditionStore> with
            member this.CompareTo other = other.MedicalCondition.CompareTo this.MedicalCondition          
                    

    [<CustomEquality; CustomComparison>]  
    type RejectedMedicalConditionStore = {
        RejectedMedicalCondition: MedicalCondition
        LastMod: UTCTick
    } with
        static member JsonObjCodec =
            (fun rmc l -> {RejectedMedicalCondition = rmc; LastMod = l;})
            <!> jreq "RejectedMedicalCondition" (Some << fun x -> x.RejectedMedicalCondition)
            <*> jreq "LastMod" (Some << fun x -> x.LastMod)
            
        static member FromString (s: string) =
            {RejectedMedicalCondition = MedicalCondition.FromString s;
             LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()}      
             
        interface IEquatable<RejectedMedicalConditionStore> with
            member this.Equals other =
                other.RejectedMedicalCondition.Equals this.RejectedMedicalCondition
            
        override this.Equals other =
            match other with
            | :? RejectedMedicalConditionStore as rmcs -> (this :> IEquatable<_>).Equals rmcs
            | _ -> false
        
        override this.GetHashCode () = this.RejectedMedicalCondition.GetHashCode()
        
        interface IComparable with
            member this.CompareTo other =
                match other with
                | :? RejectedMedicalConditionStore as rmcs -> (this :> IComparable<_>).CompareTo rmcs
                | _ -> -1

        interface IComparable<RejectedMedicalConditionStore> with
            member this.CompareTo other = other.RejectedMedicalCondition.CompareTo this.RejectedMedicalCondition                           
            
    type GeneralMedicalConditionStore =
        | AsMedicalConditionStore of MedicalConditionStore
        | AsRejectedMedicalConditionStore of RejectedMedicalConditionStore
        | AsNoMedicalCondition         
    
    [<CustomEquality; CustomComparison>]      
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
             
        interface IEquatable<ScoreStore> with
            member this.Equals other =
                other.ScoreType.Equals this.ScoreType &&
                other.ScoreMeasure.Equals this.ScoreMeasure
            
        override this.Equals other =
            match other with
            | :? ScoreStore as ss -> (this :> IEquatable<_>).Equals ss
            | _ -> false
        
        override this.GetHashCode () = this.ToString().GetHashCode()
        
        interface IComparable with
            member this.CompareTo other =
                match other with
                | :? ScoreStore as ss -> (this :> IComparable<_>).CompareTo ss
                | _ -> -1

        interface IComparable<ScoreStore> with
            member this.CompareTo other = other.ScoreType.CompareTo this.ScoreType           
    
    [<CustomEquality; CustomComparison>]       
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
            
        interface IEquatable<BiometricStore> with
            member this.Equals other =
                other.BiometricType.Equals this.BiometricType &&
                other.BiometricMeasure.Equals this.BiometricMeasure
            
        override this.Equals other =
            match other with
            | :? BiometricStore as bs -> (this :> IEquatable<_>).Equals bs
            | _ -> false
            
        override this.GetHashCode () = this.ToString().GetHashCode()

        interface IComparable with
            member this.CompareTo other =
                match other with
                | :? BiometricStore as bs -> (this :> IComparable<_>).CompareTo bs
                | _ -> -1

        interface IComparable<BiometricStore> with
            member this.CompareTo other = other.BiometricType.CompareTo this.BiometricType              
    
    type UserId = string
    
    type User = {
        Id: UserId
        DateOfBirth: DateTime // TODO: Should be trimmed to day only, without hour
        Country: string
        State: string
        SexAtBirth: SexMeasure
        EthnicBackground: string // TODO: Change as Type in the future
        Education: string // TODO: Change as Type in the future
        Occupation: string // TODO: Change as Type in the future
        Nationality: string // TODO: Change as Type in the future
        SexualOrientation: string // TODO: Change as Type in the future
        RelationshipStatus: string // TODO: Change as Type in the future
        Children: int
        Phone: int64 // TODO: Should be made optional
        Email: string
        RegistrationCompleted: bool
        Age: AgeMeasure
        Weight: BiometricMeasure
        Height: BiometricMeasure
        LastMod: UTCTick // TODO: Should be excluded from tests somehow, as value is unique each time. Custom comparator.
        RoadmapStatus: RoadmapStatus
        LastProcessedGuidelineId: int
        QuestionsStore: QuestionStore list
        MedicalConditions: MedicalConditionStore list
        RejectedMedicalConditions: RejectedMedicalConditionStore list
        Scores: ScoreStore list
        Biometrics: BiometricStore list
    } with 
        
        static member JsonObjCodec =
        (fun id db co st se eb educ occup nat sexo rels chi pho ema regc ag we he lm rs lid qs mc rmc sc bi ->
          {Id = id; DateOfBirth = db; Country = co; State = st; SexAtBirth = se; EthnicBackground = eb; 
           Education = educ; Occupation = occup; Nationality = nat; SexualOrientation = sexo; 
           RelationshipStatus = rels; Children = chi; Phone = pho; Email = ema
           RegistrationCompleted = regc; Age = getAge(db); Weight = we; Height = he;
           LastMod = lm; RoadmapStatus = rs; LastProcessedGuidelineId = lid; QuestionsStore = qs;
           MedicalConditions = mc; RejectedMedicalConditions = rmc; Scores = sc; Biometrics = bi })
            
        <!> jreq "Id" (Some << fun x -> x.Id)
        <*> jreq "DateOfBirth" (Some << fun x -> x.DateOfBirth)
        <*> jreq "Country" (Some << fun x -> x.Country)
        <*> jreq "State" (Some << fun x -> x.State)
        <*> jreq "SexAtBirth" (Some << fun x -> x.SexAtBirth)
        <*> jreq "EthnicBackground" (Some << fun x -> x.EthnicBackground)
        <*> jreq "Education" (Some << fun x -> x.Education)
        <*> jreq "Occupation" (Some << fun x -> x.Occupation)
        <*> jreq "Nationality" (Some << fun x -> x.Nationality)                                
        <*> jreq "SexualOrientation" (Some << fun x -> x.SexualOrientation)                                        
        <*> jreq "RelationshipStatus" (Some << fun x -> x.RelationshipStatus)                                                
        <*> jreq "Children" (Some << fun x -> x.Children)                                                        
        <*> jreq "Phone" (Some << fun x -> x.Phone)                                                                
        <*> jreq "Email" (Some << fun x -> x.Email)                                                                        
        <*> jreq "RegistrationCompleted" (Some << fun x -> x.RegistrationCompleted)                                                                         
        <*> jreq "Age" (Some << fun x -> getAge(x.DateOfBirth))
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
            

    type RecommendationType =
        | Simple
        | And
        | Or
        | Nested
        | Sequential
    with
        override this.ToString() =  
            match this with
            | Simple -> "Simple"
            | And -> "And"
            | Or -> "Or"            
            | Nested -> "Nested"
            | Sequential -> "Sequential"

        static member FromString s =
            match toTitleCase s with
            | "Simple" -> Simple
            | "And" -> And
            | "Or" -> Or                 
            | "Nested" -> Nested
            | "Sequential" -> Sequential       
            | _ ->
                logger.error("RecommendationType.FromString()", [s], "Invalid RecommendationType:")
                failwith (sprintf "Invalid RecommendationType: %s" s)
        
    type GuidelineUserRecommendation =
        | SimpleUserRecommendation of SimpleUserRecommendation
        | ComposedUserRecommendation of ComposedUserRecommendation
        | SequentialUserRecommendation of SequentialUserRecommendation
        | NestedUserRecommendation of NestedUserRecommendation
    with
        static member JsonObjCodec =
            SimpleUserRecommendation <!> jreq "SimpleUserRecommendation" (function SimpleUserRecommendation v -> Some v | _ -> None)            
            <|> (ComposedUserRecommendation <!> jreq "ComposedUserRecommendation" (function ComposedUserRecommendation v -> Some v | _ -> None))
            <|> (SequentialUserRecommendation <!> jreq "SequentialUserRecommendation" (function SequentialUserRecommendation v -> Some v | _ -> None))
            <|> (NestedUserRecommendation <!> jreq "NestedUserRecommendation" (function NestedUserRecommendation v -> Some v | _ -> None))
        
    and SimpleUserRecommendation = {
        ScreeningId: string        
        RecommendationId: string
        Type: RecommendationType
        Title: string
        OneLiner: string
        Category: RecommendationCategory
        Importance: RecommendationImportance
        Description: string
        Why: string
        What: string
        When: DateTime
        Where: Coordinates // How do we solve this?
        ScreeningRisks: string
        ScreeningBenefits: string
        Grade: Grade
        Periodicity: Periodicity
    } with
        static member JsonObjCodec =
            (fun id rid tp tt ol ct imp desc why what whe where sr sb gr per -> {
                ScreeningId = id
                RecommendationId = rid
                Type = tp |> RecommendationType.FromString
                Title = tt
                OneLiner = ol
                Category = ct |> RecommendationCategory.FromString
                Importance = imp |> RecommendationImportance.FromString
                Description = desc
                Why = why
                What = what
                When = whe
                Where = where
                ScreeningRisks = sr
                ScreeningBenefits = sb
                Grade = gr |> Grade.FromString
                Periodicity = per |> Periodicity.FromString
            })
            <!> jreq "ScreeningId" (Some << fun x -> x.ScreeningId)
            <*> jreq "RecommendationId" (Some << fun x -> x.RecommendationId)
            <*> jreq "Type" (Some << fun x -> x.Type.ToString())
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Category" (Some << fun x -> x.Category.ToString())
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "Why" (Some << fun x -> x.Why)
            <*> jreq "What" (Some << fun x -> x.What)
            <*> jreq "When" (Some << fun x -> x.When)
            <*> jreq "Where" (Some << fun x -> x.Where)
            <*> jreq "ScreeningRisks" (Some << fun x -> x.ScreeningRisks)
            <*> jreq "ScreeningBenefits" (Some << fun x -> x.ScreeningBenefits)
            <*> jreq "Grade" (Some << fun x -> x.Grade.ToString())
            <*> jreq "Periodicity" (Some << fun x -> x.Periodicity.ToString())

    and ComposedUserRecommendation = {
        ScreeningId: string
        RecommendationId: string
        Type: RecommendationType
        Importance: RecommendationImportance
        Title: string
        OneLiner: string
        Description: string
        When: DateTime
        Relation: RecommendationRelation
        RecommendationsList: GuidelineUserRecommendation list
    } with
        static member JsonObjCodec =
            (fun sid rid tp imp tt ol desc whe rel rl -> {
                ScreeningId = sid
                RecommendationId = rid
                Type = tp |> RecommendationType.FromString
                Importance = imp |> RecommendationImportance.FromString
                Title = tt
                OneLiner = ol
                Description = desc
                When = whe
                Relation = rel
                RecommendationsList = rl
            })            
            
            <!> jreq "ScreeningId" (Some << fun x -> x.ScreeningId)
            <*> jreq "RecommendationId" (Some << fun x -> x.RecommendationId)
            <*> jreq "Type" (Some << fun x -> x.Type.ToString())
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "When" (Some << fun x -> x.When)
            <*> jreq "Relation" (Some << fun x -> x.Relation)
            <*> jreq "RecommendationsList" (Some << fun x -> x.RecommendationsList)
            
    and NestedUserRecommendation = {
        ScreeningId: string
        RecommendationId: string
        Type: RecommendationType
        Importance: RecommendationImportance
        Title: string
        OneLiner: string
        Description: string
        When: DateTime
        NestedRelations: NestedRecommendationRelation list
        RecommendationsList: GuidelineUserRecommendation list
    } with
        static member JsonObjCodec =
            (fun sid rid tp imp tt ol desc whe rel rl -> {
                ScreeningId = sid
                RecommendationId = rid
                Type = tp |> RecommendationType.FromString
                Importance = imp |> RecommendationImportance.FromString
                Title = tt
                OneLiner = ol
                Description = desc
                When = whe
                NestedRelations = rel
                RecommendationsList = rl
            })            
            
            <!> jreq "ScreeningId" (Some << fun x -> x.ScreeningId)
            <*> jreq "RecommendationId" (Some << fun x -> x.RecommendationId)
            <*> jreq "Type" (Some << fun x -> x.Type.ToString())
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "When" (Some << fun x -> x.When)
            <*> jreq "NestedRelations" (Some << fun x -> x.NestedRelations)
            <*> jreq "RecommendationsList" (Some << fun x -> x.RecommendationsList)
    
    and SequentialUserRecommendation = {
        ScreeningId: string
        RecommendationId: string
        Type: RecommendationType
        Importance: RecommendationImportance
        Title: string
        OneLiner: string
        Description: string
        When: DateTime
        SequentialRelations: SequentialRecommendationRank list
        RecommendationsList: GuidelineUserRecommendation list
    } with
        static member JsonObjCodec =
            (fun sid rid tp imp tt ol desc whe rel rl -> {
                ScreeningId = sid
                RecommendationId = rid
                Type = tp |> RecommendationType.FromString
                Importance = imp |> RecommendationImportance.FromString
                Title = tt
                OneLiner = ol
                Description = desc
                When = whe
                SequentialRelations = rel
                RecommendationsList = rl
            })            
            
            <!> jreq "ScreeningId" (Some << fun x -> x.ScreeningId)
            <*> jreq "RecommendationId" (Some << fun x -> x.RecommendationId)
            <*> jreq "Type" (Some << fun x -> x.Type.ToString())
            <*> jreq "Importance" (Some << fun x -> x.Importance.ToString())
            <*> jreq "Title" (Some << fun x -> x.Title)
            <*> jreq "OneLiner" (Some << fun x -> x.OneLiner)
            <*> jreq "Description" (Some << fun x -> x.Description)
            <*> jreq "When" (Some << fun x -> x.When)
            <*> jreq "SequentialRelations" (Some << fun x -> x.SequentialRelations)
            <*> jreq "RecommendationsList" (Some << fun x -> x.RecommendationsList)
            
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
        UserRecommendations: GuidelineUserRecommendation list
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
    with
        static member JsonObjCodec =
            [AND <!> jreq "AND" (function AND (firstLogicalRules, secondLogicalRules) -> Some (firstLogicalRules, secondLogicalRules) | _ -> None)
             OR <!> jreq "OR" (function OR (firstLogicalRules, secondLogicalRules) -> Some (firstLogicalRules, secondLogicalRules) | _ -> None)
             Any <!> jreq "Any" (function Any logicalRules -> Some logicalRules | _ -> None)
             Single <!> jreq "Single" (function Single logicalRules -> Some logicalRules | _ -> None)
             All <!> jreq "All" (function All logicalRules -> Some logicalRules | _ -> None)
             Not <!> jreq "Not" (function Not logicalRules -> Some logicalRules | _ -> None)
             Singlet <!> jreq "Singlet" (function Singlet biometricRules -> Some biometricRules | _ -> None)
            ] |> jchoice
   
    type Decision = {
        LogicalRules: LogicalRules;
        Branches: Branches;
    } with
        static member JsonObjCodec =
            (fun lr br -> {LogicalRules = lr; Branches = br;})
            <!> jreq "LogicalRules" (Some << fun x -> x.LogicalRules)
            <*> jreq "Branches" (Some << fun x -> x.Branches)
    
    and Branches = {
        Yes: SelectionRules;
        No: SelectionRules;
    } with 
        static member JsonObjCodec =
            (fun y n -> {Yes = y; No = n;})
            <!> jreq "Yes" (Some << fun x -> x.Yes)
            <*> jreq "No" (Some << fun x -> x.No)
    
    and SelectionRules =
        | Decision of Decision
        | GuidelineProposal of GuidelineRecommendation
        | Rejection of Grade
        | Delay
        
    with
        static member JsonObjCodec =
            [Decision <!> jreq "Decision" (function Decision decision -> Some decision | _ -> None) 
             GuidelineProposal <!> jreq "GuidelineProposal" (function GuidelineProposal guidelineRecommendation -> Some guidelineRecommendation | _ -> None)
             Rejection <!> jreq "Rejection" (function Rejection grade -> Some grade | _ -> None)
             (fun () -> Delay) <!> jreq "Delay" (function Delay -> Some () | _ -> None)
            ] |> jchoice
    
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
    

