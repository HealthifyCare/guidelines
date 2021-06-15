import pandas as pd

allQ = pd.read_csv("Shared Vocabulary - MultiSelectQuestions.tsv", delimiter='\t', index_col=False)

columns = ["Option 1", "Option 2", "Option 3", "Option 4", "Option 5", "Option 6", "Option 7", "Option 8"]

for column in columns:
    allQ.loc[(allQ["Terms"]=="Back-end terms") & (allQ[column].str.startswith("Other ")), column] = \
        "MedicalCondition " + \
        allQ.loc[(allQ["Terms"]=="Back-end terms") &
                 (allQ[column].str.startswith("Other")) &
                 (allQ[column].str.endswith("\"")), column]\
            .str.replace("\"", "")

    allQ.loc[(allQ["Terms"] == "Back-end terms") & (allQ[column].str.startswith("ICD")), column] = \
        "MedicalCondition " + \
        allQ.loc[(allQ["Terms"] == "Back-end terms") &
                 (allQ[column].str.startswith("ICD")), column] \
            .str.replace("{ Code = \"", "") \
            .str.replace("\"; Description = \"", " ") \
            .str.replace("\" }", "")

pd.set_option('display.max_columns', None)
pd.set_option('display.width', None)

#print(allQ)

#allQ.loc[(allQ["Terms"]=="Back-end terms") & (allQ["Terms"].str.startswith("Other")), 'Option 1':'Option 8'] = "MedicalCondition." + allQ["Terms"]
# allQ.loc[allQ["Terms"]=="Back-end terms", 'Option 1':'Option 8'] = "MedicalCondition(" + allQ.loc[allQ["Terms"]=="Back-end terms", 'Option 1':'Option 8'] + ")"

back = allQ.loc[allQ["Terms"]=="Back-end terms"].iloc[:, 3:]
front = allQ.loc[allQ["Terms"]=="Front-end terms"].iloc[:, 3:]

print(back)

back.to_csv('Questions Formulation - MultiSelect - Backend.tsv', index=False, sep='\t')
front.to_csv('Questions Formulation - MultiSelect - Frontend.tsv', index=False, sep='\t')
