## Local Environment

### JetBrains Rider
1. Install Rider.
2. Install .NET CORE SDK, Version 7.0.2
3. Create .NET Core Run Configuration for guidelines_api project and set the following environment variables:

* `GOOGLE_APPLICATION_CREDENTIALS=/{pathToRepo}/guidelines/src/guidelines_api/firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json`
* `X_API_KEY= KEY_VALUE`

4. Run with or without debugging.

### Command Line
1. Install .NET CORE SDK, Version 7.0.2
2. Set the following environment variables:

* `GOOGLE_APPLICATION_CREDENTIALS=/{pathToRepo}/guidelines/src/guidelines_api/firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json`
* `X_API_KEY= KEY_VALUE`
* `ASPNETCORE_URLS=http://*:8081`

3. Run `dotnet restore ./src/guidelines/*.fsproj` from project root.
4. Run `dotnet publish -c Release -o out` from project root.
5. Run `dotnet ./out/guidelines_api.dll` to start application.

### Run Docker Locally
1. Install [Docker](https://www.docker.com/) on your environment and start daemon.
2. Run `docker build -t healthifybackend .`, from project root where **Docker** file should reside, to build the docker image. You should see your image, named by your `healthifybackend` tag, by running `docker images`.
3. Run `docker run -dp 8081:8081 healthifybackend` to start service on port 8081. You should see the process running by `docker ps -a`.
 
 * `docker image rm healthifybackend` to delete the built image with tag `healthifybackend`.
 * `docker exec -it CONTAINER_ID bash` to ssh into the running container. 
 * `docker logs CONTAINER_ID` to see the logs from the running container.
 * `docker attach CONTAINER_ID` to attach to the running container.
 
 You should be able to access service at `localhost:8081`.

## Production Cloud Run
 #### First make sure the Logs are set to Error Level in the Logger
 
 [Here](https://cloud.google.com/run/docs/quickstarts/build-and-deploy/other) you can find the GCR Documentation.
 [Here](https://cloud.google.com/run/docs/configuring/containers#command-line) is information for Configuring Containers.
 [Here](https://cloud.google.com/run/docs/reference/container-contract#port) is information about the Container Runtime Contract that needs to be respected.
 
 We are currently using [THIS](https://console.cloud.google.com/home/dashboard?project=healthify-backend&folder=&supportedpurview=project) GCC project with Name: `Healthify Backend` and ID: `healthify-backend`
 1. First, there needs to exist a project `healthify-backend` which requires
 an active Billing Account, and Cloud Storage Object Admin rights (can be given from [IAM](https://console.cloud.google.com/iam-admin/iam?folder=&project=healthify-backend&supportedpurview=project)).
 2. Second, you need to install `gcloud` [command line tools](https://cloud.google.com/sdk/gcloud), and configure it with your proper GCC project user and `healthify-backend` project. 
 3. Run `gcloud builds submit --tag gcr.io/healthify-backend/healthifybackend`, executed from project root where **Docker** file should reside, to build the docker image and upload it to [GCC Container Registry](https://console.cloud.google.com/gcr/images/healthify-backend?project=healthify-backend&organizationId=285403497207&supportedpurview=project). In the end you should see the image in **[GCC Container Registry](https://console.cloud.google.com/gcr/images/healthify-backend?project=healthify-backend&organizationId=285403497207&supportedpurview=project) ** for the project **Healthify Backend**.
 4. Run `gcloud run deploy --image gcr.io/healthify-backend/healthifybackend --port 8081` to deploy the latest built image. You should see the service running in the [GCC Cloud Run Interface](https://console.cloud.google.com/run?organizationId=285403497207&project=healthify-backend&supportedpurview=project) for **Healthify Backend** project.
 
 You can find the URL where the services can be accessed in the [GCC Cloud Run Interface](https://console.cloud.google.com/run?organizationId=285403497207&project=healthify-backend&supportedpurview=project).

## Firebase Authentication
* For the initial application authentication with Firebase I followed the hints from [here](https://googleapis.dev/dotnet/Google.Apis.Auth/1.44.1/api/Google.Apis.Auth.OAuth2.GoogleCredential.html#Google_Apis_Auth_OAuth2_GoogleCredential_GetApplicationDefaultAsync_System_Threading_CancellationToken_). In summary, 
this included the setting of an environment variable in **guidelines_api** configuration, that gives the path to the JSON file that has the authentication credentials.
  * `GOOGLE_APPLICATION_CREDENTIALS=/Users/william.richard/Documents/Healthify/guidelines/src/guidelines_api/firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json`
  * About the variable [here](https://cloud.google.com/docs/authentication/getting-started)
* Although User Login OR Custom Tokens is the way to go for API requests proper testing based on [this](https://firebase.google.com/docs/auth/admin/create-custom-tokens#node.js_2), 
you can comment out the `validateToken` function in `Program.fs` for faster testing. Now, no login is required. [This post](https://stackoverflow.com/questions/49934701/get-firebase-access-token-in-postman) presents another solution.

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
* [Docker for DotNet - Aug 22](https://devblogs.microsoft.com/dotnet/announcing-builtin-container-support-for-the-dotnet-sdk/)
* [DotNet Docker Sample](https://github.com/dotnet/dotnet-docker/blob/main/samples/aspnetapp/Dockerfile)
## ICD10
* [ICD10_PCS Format](https://www.cms.gov/Medicare/Coding/ICD10/Downloads/2014-pcs-procedure-coding-system.pdf)
* [ICD10_CM Format](https://www.medicalbillingandcoding.org/icd-10-cm/)
* [Website](https://www.icd10data.com/ICD10PCS/Codes) for codes.
* [Regex](https://regex101.com/)