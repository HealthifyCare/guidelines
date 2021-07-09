Decision
  { LogicalRules = Singlet (Sex Female)
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       OR
                                         (Any
                                            [Singlet
                                               (MedicalCondition
                                                  (ICD
                                                     { Code = "Z80.3"
                                                       Description =
                                                                    "Family history of malignant neoplasm of breast" }));
                                             Singlet
                                               (MedicalCondition
                                                  (Other
                                                     "Family history of peritoneal cancer"));
                                             Singlet
                                               (MedicalCondition
                                                  (Other
                                                     "Family history of BRCA 1/2 gene mutations"))],
                                          Any
                                            [Singlet
                                               (MedicalCondition
                                                  (ICD
                                                     { Code = "Z85.43"
                                                       Description =
                                                                    "Personal history of malignant neoplasm of ovary" }));
                                             Singlet
                                               (MedicalCondition
                                                  (ICD
                                                     { Code = "Z85.44"
                                                       Description =
                                                                    "Personal history of malignant neoplasm of other female genital organs" }))])
                         Branches =
                                   { Yes =
                                          GuidelineProposal
                                            (SimpleRecommendation
                                               { ID = "Z71.83"
                                                 Title = "Genetic Testing"
                                                 OneLiner =
                                                           "Cancer is not usually inherited, but some types – mainly breast, ovarian, colorectal and prostate cancer – can be strongly influenced by genes and can run in families."
                                                 Category = Screening
                                                 Importance = LifeSaving
                                                 Description =
                                                              "We all carry certain genes that are normally protective against cancer. These genes correct any DNA damage that naturally happens when cells divide.
Inheriting faulty versions or "variants" of these genes significantly raises your risk of developing cancer, because the altered genes cannot repair the damaged cells, which can build up and form a tumour. 
BRCA1 and BRCA2 are examples of genes that raise your cancer risk if they become altered. Having a variant BRCA gene greatly increases a woman's chance of developing breast cancer and ovarian cancer. They also increase a man's chance of developing male breast cancer and prostate cancer."
                                                 Why =
                                                      "Risk assessment is recommended to women who have family members with breast, ovarian,
tubal, or peritoneal cancer or have a personal history of these types of cancer."
                                                 What =
                                                       "A brief familial risk assessment tool, such as the Ontario Family History Assessment Tool, Manchester Scoring System, Referral Screening Tool, Pedigree Assessment Tool, 7-Question Family History Screening Tool, International Breast Cancer Intervention Study instrument (Tyrer-Cuzick), and brief versions of BRCAPRO.  Women with a positive result on the risk assessment tool should receive genetic counseling and, if indicated after counseling, genetic testing."
                                                 ScreeningRisks =
                                                                 "A positive result means you can take steps to manage your risk of developing cancer.
You can make certain lifestyle changes to lower your risk, have regular screening and have preventative treatment."
                                                 ScreeningBenefits =
                                                                    "The results of some genetic tests are inconclusive. This means doctors may identify a variation in a gene, but not know what effect it may have.  A positive result may cause permanent anxiety. Some people would rather not know about their risk and only want to be told if they actually develop cancer."
                                                 Grade = GradeB
                                                 Periodicity = Nothing
                                                 ICD =
                                                      Some
                                                        { Code = "Z71.83"
                                                          Description =
                                                                       "Encounter for nonprocreative genetic counseling" } })
                                     No = Rejection GradeD } }
                No = Rejection NoGrade } }