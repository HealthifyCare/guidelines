import pandas as pd

allQ = pd.read_csv("Shared Vocabulary - MultiSelectQuestions.tsv", delimiter='\t', index_col=False)

columns = ["Option 1", "Option 2", "Option 3", "Option 4", "Option 5", "Option 6", "Option 7", "Option 8", "Option 9", "Option 10", "Option 11", "Option 12", "Option 13"]


BACKEND_TERMS = "Back-end terms"
FRONTEND_TERMS = "Front-end terms"
TERMS = "Terms"
MEDICAL_CONDITION = "MedicalCondition"
SPACE = " "

for column in columns:
    allQ.loc[(allQ[TERMS] == BACKEND_TERMS) & (allQ[column].str.startswith("Other ")), column] = \
        MEDICAL_CONDITION + SPACE + \
        allQ.loc[(allQ[TERMS] == BACKEND_TERMS) &
                 (allQ[column].str.startswith("Other")) &
                 (allQ[column].str.endswith("\"")), column] \
            .str.replace("\"", "")

    allQ.loc[(allQ[TERMS] == BACKEND_TERMS) & (allQ[column].str.startswith("ICD")), column] = \
        MEDICAL_CONDITION + SPACE + \
        allQ.loc[(allQ[TERMS] == BACKEND_TERMS) &
                 (allQ[column].str.startswith("ICD")), column] \
            .str.replace("{ Code = \"", "") \
            .str.replace("\"; Description = \"", " ") \
            .str.replace("\" }", "")

pd.set_option('display.max_columns', None)
pd.set_option('display.width', None)

#print(allQ)

#allQ.loc[(allQ[TERMS] == BACKEND_TERMS) & (allQ[TERMS].str.startswith("Other")), 'Option 1':'Option 8'] = "MedicalCondition." + allQ[TERMS]
# allQ.loc[allQ[TERMS] == BACKEND_TERMS, 'Option 1':'Option 8'] = "MedicalCondition(" + allQ.loc[allQ[TERMS] == BACKEND_TERMS, 'Option 1':'Option 8'] + ")"

back = allQ.loc[allQ[TERMS] == BACKEND_TERMS].iloc[:, 3:]
front = allQ.loc[allQ[TERMS] == FRONTEND_TERMS].iloc[:, 3:]

print(back)

back.to_csv('Questions Formulation - MultiSelect - Backend.tsv', index=False, sep='\t')
front.to_csv('Questions Formulation - MultiSelect - Frontend.tsv', index=False, sep='\t')
