Decision
  { LogicalRules =
                  AND
                    (Singlet (Sex Female),
                     Singlet
                       (MedicalCondition
                          (ICD { Code = "Z33.1"
                                 Description = "Pregnant state, incidental" })))
    Branches =
              { Yes =
                     GuidelineProposal
                       (SimpleRecommendation
                          { ID = "R.00050"
                            Title = "Asymptomatic Bacteuria"
                            OneLiner =
                                      "While few infants and toddlers have asymptomatic bacteriuria, the incidence is up to 15% or greater in women and men age 65 to 80 years and as high as 40% to 50% after age 80."
                            Category = Screening
                            Importance = WellBeing
                            Description =
                                         "Asymptomatic bacteriuria occurs when the urinary tract is colonized with significant amounts of pathogenic bacteria, primarily from the gastrointestinal tract, in the absence of symptoms or signs of a urinary tract infection. The most common pathogen is Escherichia coli, although other bacteria such as Klebsiella, Proteus mirabilis, and group B streptococcus can be involved."
                            Why =
                                 "Because of the location and length of the female urethra, women are predisposed to infections of the urinary tract, including asymptomatic bacteriuria. Physiologic changes in both pregnant and older women increase the risk of asymptomatic bacteriuria and a urinary tract infection."
                            What =
                                  "Urine culture at 12 to 16 weeks of gestation or at the first prenatal visit. Urine culture is currently recommended for screening in pregnancy and is the established method for diagnosis."
                            ScreeningRisks = ""
                            ScreeningBenefits = ""
                            Grade = GradeB
                            Periodicity = Nothing
                            ICD = None })
                No = Rejection GradeD } }