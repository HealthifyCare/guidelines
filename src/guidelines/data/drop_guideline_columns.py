import pandas as pd
import glob
import os

ALL = "*" 
readingFolder = "./lucid/" # DIR with CSV files
writingFolder = "./prod/" # DIR to write processed CSV files
columnsToKeep = ['Id', 'Name', 'Shape Library', 'Page ID', 'Contained By', 'Group', 'Line Source', 'Line Destination', 'Source Arrow' ,'Destination Arrow', 'Text Area 1' ,'Text Area 2', 'Text Area 3', 'Text Area 4', 'Text Area 5', 'Text Area 6', 'Text Area 7', 'Text Area 8', 'Text Area 9', 'Text Area 10']
# Needed as Panda transforms these types into Floats.
dataTypesDictionary = {'Page ID': 'Int32', 'Line Source': 'Int32', 'Line Destination': 'Int32'}

# Get directory with Lucid CSV guideline exports
allGuidelineFiles = [os.path.basename(filePath) for filePath in glob.glob(readingFolder + ALL)]

# For each file in directory
for guidelineFile in allGuidelineFiles:

    # Skipping one guideline - to be deleted once we fix the guideline 
    if guidelineFile in ['Cancer (Genetic testing).csv']:
        continue

    print("Now Processing - " + guidelineFile)

    # Read CSV for guideline
    currentGuideline = pd.read_csv(readingFolder + guidelineFile, delimiter=',', index_col=False, dtype=dataTypesDictionary)
    # Filter required columns
    updatedGuideline = currentGuideline[columnsToKeep]

    # Compute directory name and create it if it doesn't exist.
    newDirName = writingFolder + os.path.splitext(guidelineFile)[0]
    print("Saving in: " + newDirName + "/" + guidelineFile)

    if not os.path.exists(newDirName):
        os.makedirs(newDirName)

    # Save processed guideline in directory
    updatedGuideline.to_csv(newDirName + "/" + guidelineFile, index=False, sep=',')