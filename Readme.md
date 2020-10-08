# Development Notes

## Firebase Authentication
* For the initial application authentication with Firebase I followed the hints from [here](https://googleapis.dev/dotnet/Google.Apis.Auth/1.44.1/api/Google.Apis.Auth.OAuth2.GoogleCredential.html#Google_Apis_Auth_OAuth2_GoogleCredential_GetApplicationDefaultAsync_System_Threading_CancellationToken_). In summary, 
this included the setting of an environment variable in **guidelines_api** configuration, that gives the path to the JSON file that has the authentication credentials.
  * `GOOGLE_APPLICATION_CREDENTIALS=/Users/william.richard/Documents/Healthify/guidelines/src/guidelines_api/firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json`
  * About the variable [here](https://cloud.google.com/docs/authentication/getting-started)
* Although User Login OR Custom Tokens seem the way to go for API requests proper testing based on [this](https://firebase.google.com/docs/auth/admin/create-custom-tokens#node.js_2), 
I decided to comment out the `validateToken` function in `Program.fs` for faster testing. Now, no login is required. [This post](https://stackoverflow.com/questions/49934701/get-firebase-access-token-in-postman) presents another solution.
* I am using POSTMAN to test requests, and for GET requests, I am setting `X-API-KEY` to `some-secret-key-1234` for now.
* Important NextStep is how do we deploy the application in GCC, using docker :).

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
