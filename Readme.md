# Development Notes

## Environment Preparation

### JetBrains Rider on MAC
1. Install Rider
2. Install .NET CORE SDK, Version 3.1
3. Create .NET Core Run Configuration for guidelines_api project and set the following environment variable:

`GOOGLE_APPLICATION_CREDENTIALS=/{pathToRepo}/guidelines/src/guidelines_api/firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json`

4. Run with or without debugging.

## Firebase Authentication
* For the initial application authentication with Firebase I followed the hints from [here](https://googleapis.dev/dotnet/Google.Apis.Auth/1.44.1/api/Google.Apis.Auth.OAuth2.GoogleCredential.html#Google_Apis_Auth_OAuth2_GoogleCredential_GetApplicationDefaultAsync_System_Threading_CancellationToken_). In summary, 
this included the setting of an environment variable in **guidelines_api** configuration, that gives the path to the JSON file that has the authentication credentials.
  * `GOOGLE_APPLICATION_CREDENTIALS=/Users/william.richard/Documents/Healthify/guidelines/src/guidelines_api/firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json`
  * About the variable [here](https://cloud.google.com/docs/authentication/getting-started)
* Although User Login OR Custom Tokens seem the way to go for API requests proper testing based on [this](https://firebase.google.com/docs/auth/admin/create-custom-tokens#node.js_2), 
I decided to comment out the `validateToken` function in `Program.fs` for faster testing. Now, no login is required. [This post](https://stackoverflow.com/questions/49934701/get-firebase-access-token-in-postman) presents another solution.
* I am using POSTMAN to test requests, and for GET requests, I am setting `X-API-KEY` to `some-secret-key-1234` for now.
* Important NextStep is how do we deploy the application in GCC, using docker :).

UPDATE 1: 
We have enabled Firebase token validation (POSTMAN was configured to support this). Also, we have moved the X-API-KEY as an environment variable for security reasons.
In Rider this is set from the running configuration, on the server we will need to set it from docker (currently hardcoded in dockerfile, but that is not secure - most probably we need to use docker Secret), or via a script if we do not use docker.

## Others
* At one moment while debugging I have also defined a second environment variable to evaluate 
to **true** the `env.IsDevelopment()` in the `configureApp` function. After I found the solutions above,
I tried to run without it and it worked, but I am not sure if it did not remain set in my session,
although I have deleted it from JetBrains. The variable is:
  * `ASPNETCORE_ENVIRONMENT = Development`


## F# Valuable Links
* [F# Tutorials](https://fsharpforfunandprofit.com/)
* [F# Microsoft Tutorials](https://docs.microsoft.com/en-us/dotnet/fsharp/tour)
* [Railway Oriented Programming](https://fsharpforfunandprofit.com/posts/recipe-part2/)
* [Giraffe Repo](https://github.com/giraffe-fsharp/Giraffe/blob/master/DOCUMENTATION.md)
* [Giraffe Video](https://www.youtube.com/watch?v=HyRzsPZ0f0k&t=461s)
* [Google Service Accounts](https://cloud.google.com/iam/docs/service-accounts#service_account_keys) - Required for App Firebase Log In
  * [Authenticating as a Service Account](https://cloud.google.com/docs/authentication/production#providing_credentials_to_your_application)
* [Adding Firebase Admin SDK to Server](https://firebase.google.com/docs/admin/setup/?authuser=2)
  * [Library Used](https://github.com/Firebase/firebase-admin-dotnet)
* [Uninstall VS MAC](https://raw.githubusercontent.com/MicrosoftDocs/visualstudio-docs/master/mac/resources/uninstall-vsmac.sh)


## Giraffe Swagger

Currently the Swagger support is still in early development as can be see [here](https://github.com/giraffe-fsharp/Giraffe/issues/428).  
It's probably that they are waiting for some changes in the .NET Core to make endpoint routing work. Even when a stable version will be available,
we will need to upgrade our Giraffe library, which will involve core refactoring in our API, because the new versions do some stuff differently.  
 
There is also a more rudimentary approach called Giraffe.Swagger, but the effors of maintaining it are deprecated as mentioned [here](https://github.com/giraffe-fsharp/Giraffe.Swagger/issues/4). I tried to integrate it in the project
for several hours, but I was not able to make it build the swagger.json - even the example provided doesn't generate the file. Therefore, I decided to not invest more time in this,
and go with POSTMAN, where we can create request templates for each route in the application, and share them with the Frontend team.

## Google Cloud Compute
We use the **Healthify Dev** project, where we have the **roadmap-gen** VM instance for serving the API. Currently the repo is under the user **mariu**. The command
history shows that the application was runned under a different session, using tmux
* [GCC VM Link](https://console.cloud.google.com/compute/instancesDetail/zones/us-central1-a/instances/roadmap-gen?authuser=2&organizationId=285403497207&project=healthify-care-dev)

## Docker
See the very explicit comments in the docker file at the root of the directory. I assume that file should be called on the server using command:

`docker build -t imageName -f pathToDockerFile`

Though, currently it is not used. We could test it out later on.

## NextStep
1. Find out how to run the app in VM under a more general user to which all devs can have access.
2. Understand what are the deployment commands for running the application on the VM, directly or using docker. Check below commands log. Especially get the gist
of the tmux process (https://tmuxcheatsheet.com/)
3. Find what URL is used for accessing API by frontend
4. Prepare POSTMAN example
5. Go over Radu's Request list
6. Don't forget to RE-ADD Firebase Token Validation, before production deployment.

## Last commands run by marius on VM

`ls
cd ..
ls
cd algunion
ls
cd ..
ls
cd mariu
ls
cd guid*
ls
cd src
ls
cd guidelines_api/src/gui*
ls
tmux attach 0
tmux attach-session -t 0
tmux attach 0
tmux attach-session -t 0
tmux attach-session -t 1
tmux
ls
cd ..
ls
cd algunion
ls
cd mariu
ls
cd ..
ls
cd mariu
ls
cd guidelines
ls`


AND

`sudo apt update
sudo apt upgrade
ls
^V
lsb_release -a
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.debsudo apt-get update;   sudo apt-get install -y apt-transport-https &&   sudo apt-get update &&   sudo apt-get install -y dotnet-sdk-3.1
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt update
sudo apt-get install -y apt-transport-https
sudo apt upgrade
sudo apt-get install -y dotnet-sdk-3.1
ls
git clone https://github.com/HealthifyCare/guidelines.git
ls
cd guidelines
ls
cd src
ls
cd guidelines_api
ls
cd src
ls
cd ..
ls
sh build.sh
ls
cd src
ls
cd guidelines_api
ls
dotnet watch run
`


## Questions for Marius
(let's add them here for the next session)
1. Go over remaining application files.
2. How did you want to run the app in production in the VM (docker, tmux, etc.)
3. Any security concerns for production?


## ICD10
* [ICD10_PCS Format](https://www.cms.gov/Medicare/Coding/ICD10/Downloads/2014-pcs-procedure-coding-system.pdf)
* [ICD10_CM Format](https://www.medicalbillingandcoding.org/icd-10-cm/)
* [Website](https://www.icd10data.com/ICD10PCS/Codes) for codes.
* [Regex](https://regex101.com/)


## Cloud Run
 [Here](https://cloud.google.com/run/docs/quickstarts/build-and-deploy/other) you can found GCC Documentation.
 [Here](https://cloud.google.com/run/docs/configuring/containers#command-line) is information for Configuring Containers.
 [Here](https://cloud.google.com/run/docs/reference/container-contract#port) is information about the Container Runtime Contract that needs to be respected.
 
 1. First, there needs to exist a project `healthify-backend` which requires
 an active Billing Account, and Cloud Storage Object Admin rights (can be given from IAM).
 2. Second, you need to install `gcloud` command line tools, and configure it to proper GCC user and project. 
 
 Then the main commands are:
 a. `gcloud builds submit --tag gcr.io/healthify-backend/healthifybackend` executed from project root where Docker file resides. In the end you should see the image in GCC Container Registry for healthify-backend project.
 b.Then `gcloud run deploy --image gcr.io/healthify-backend/healthifybackend --port 8081`. If successful, you should see your service running in the GCC Service Cloud under Cloud Run for healthify-backend project.