# MoneySaver.Identity

## Initial administrator

The service creates the administrator role at startup but does not create an administrator account by default. To bootstrap a new installation, set both `AdministratorSeed__Email` and `AdministratorSeed__Password` through a secure configuration mechanism before starting a single Identity instance. The password must have at least 16 characters, with upper and lower case, a digit, and a symbol. Bootstrap creates an active account only when the role has no members and refuses to promote an existing user. Remove both settings after successful provisioning.

Do not put the password in source control or shared configuration. Existing administrators and passwords are not changed by this process. Previous versions shipped a known initial credential: review existing deployments, rotate or disable affected accounts, and revoke existing sessions as appropriate. Bootstrap is not designed for simultaneous first-start instances; provision with one instance before scaling. A failed role assignment attempts to delete the newly created user; if cleanup also fails, startup reports that manual account review is required.

Run bootstrap tests with `dotnet test ..\MoneySaver.Identity.Tests\MoneySaver.Identity.Tests.csproj` from this directory.