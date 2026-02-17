# VSTO Excel Addin HTTPS & TLS configuration - Issue with the legacy .NET

> *This provides a record of troubleshooting a legacy project that runs on the legacy .NET framework that relies on system wide security configuration.*

### The issue ...

Since .NET 4.7, `ServicePointManager.SecurityProtocol` is default to `SystemDefault` and this means application can pick the best-available security protocol automatically in order to talk to a HTTPS endpoint.

If the code is run on a console application, the default value will simply be `SystemDefault` and things works as expected.

The problem is when the same code is run from an `VSTO Excel add-in`, the default value will be `SSL3|TLS`, no matter our code is compiled to .NET 4 or 4.7 or 4.8. What a surprise isnt it?

With this default value, the add-in will not be able to connect to any endpoints that requires a more secure protocol.

### Why?

The reason is that VSTO runs our add-in in a separate AppDomain and the setup cannot obey the dll's target framework. 

At the time the AppDomain is created, the `TargetFrameworkName` is set to null by the framework. This in turn causes the `AppContextSwitch` to get initialized as legacy mode, which also in turn disable strong cryptography. 

As a result, attempting to setup `AppContextSwitch` (`Switch.System.Net.DontEnableSchUseStrongCrypto` / `Switch.System.Net.DontEnableSystemDefaultTlsVersions`) could not help at all because all the initialization logic happens even before the add-in dll is loaded.

### The solutions ...

❌ As mentioned, `AppContextSwitch` will not work since we will not able to configure the switches before the initialization logic runs.

⚠️ A potential option is registry (`SchUseStrongCrypto` / `SystemDefaultTlsVersions`) but I haven't tested it personally. It is not a solution in our situation as this means it could break again any time whenever we have new user, new machine or group policy changes.

✅ The final solution we take is to explicitly configure the `ServicePointManager.SecurityProtocol` at the plugin level. 

Note that the below code will results in runtime exception since `SystemDefault` will not be recognized by .NET 4.0:
```
ServicePointManager.SecurityProtocol = SecurityProtocolType.SystemDefault;
```

Therefore, the correct configuration is a hardcoded configuration:
```csharp
// Force TLS 1.2/1.3 only (I think this is a better choice as we should disable legacy protocol anyway)
ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

// ... or alternatively just append TLS 1.2/1.3 on top
ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
```

Since VSTO will not be updated anymore, so the only way is to manually maintain the protocol when TLS version need to be updated.

If possible, consider go modern and migrate away from this legacy framework and so the legacy won't bother you anymore :-)