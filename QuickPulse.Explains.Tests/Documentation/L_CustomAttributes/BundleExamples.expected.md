# Bundle Examples
The retry policy takes a one-based attempt number.  
## Usage
Use the retry policy to calculate a delay.  
The next example shows the call.  
## Code-only bundle
```csharp
return RetryDelay.ForAttempt(1);
```
## Combined bundle
```csharp
public static string RetryMessage() => "Retry scheduled";
```
