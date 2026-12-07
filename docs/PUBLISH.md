# Publish on Windows with IIS

Web: `mess.concernsoft.com`. API: `api-mess.concernsoft.com`. The scripts in `deploy/` and the *Deploy* workflow are meant to automate this, but the *Server scripts* test does not pass yet. Until it does, publish by hand and do not approve the *Deploy* workflow.

The web part of this guide has not been tried on an IIS machine yet.

## 1. Server

1. Smart App Control must be off, because it blocks unsigned programs. IIS must be on.
2. Install the .NET 10 Hosting Bundle and Node.js 24 for all users, then run `iisreset`.
3. DNS: A records `mess` and `api-mess` with the public IP of the server.
4. Open ports 80 and 443.

## 2. Build

```
cd smart-mess-backend
dotnet publish SmartMess.WebAPI -c Release -o C:\Publish\api

cd smart-mess-frontend
npm ci
npm run build
npm run package
```

Build the web app on Windows. The result is `web.zip`.

## 3. API

1. Copy `C:\Publish\api` to `C:\Sites\smart-mess\api` on the server.
2. Add `appsettings.Production.json` there. Never commit this file.

   ```json
   {
     "AllowedHosts": "api-mess.concernsoft.com;localhost;127.0.0.1",
     "ConnectionStrings": {
       "Default": "Server=<address>,<port>;Database=smart_mess;User Id=<user>;Password=<password>;TrustServerCertificate=True"
     },
     "Jwt": { "Secret": "<at least 32 random characters>" },
     "Owner": { "Username": "owner", "Name": "Mess Owner", "Password": "<at least 8 characters>" },
     "Files": { "Path": "C:\Sites\smart-mess\files" }
   }
   ```

   With a port in the server address, leave out the instance name.
3. Create the folders `C:\Sites\smart-mess\files` and `C:\Sites\smart-mess\api\logs`.
4. IIS: add the website `smart-mess-api` with that path, host name `api-mess.concernsoft.com` and port 80. Set its app pool to *No Managed Code*.
5. Give `IIS AppPool\smart-mess-api` *Modify* on `files` and `logs`.
6. Add a second binding: http, IP `127.0.0.1`, port `5260`, no host name. The web app uses it.

Check: `http://127.0.0.1:5260/health` on the server answers *Healthy*. Swagger is off in production.

## 4. Web

1. Extract `web.zip` to `C:\Sites\smart-mess\web`.
2. In its `web.config`, below `NODE_ENV`, add `<environmentVariable name="API_URL" value="http://127.0.0.1:5260" />`.
3. IIS: add the website `smart-mess-web` with that path, host name `mess.concernsoft.com` and port 80. Set its app pool to *No Managed Code*.

Check: the sign-in page opens. Do not sign in before HTTPS works.

## 5. HTTPS

1. Get certificates for both sites, for example with win-acme.
2. `smart-mess-web`: turn on HSTS with *Redirect Http to Https*.
3. `smart-mess-api`: remove the binding on port 80. Keep 443 and `127.0.0.1:5260`.

The mobile app uses `https://api-mess.concernsoft.com` as its server address.

## Updates

Back up the database, build again, stop the app pool, copy the new files and start it. Keep `appsettings.Production.json`, the `API_URL` line and the `files` folder. Database changes run when the API starts.
