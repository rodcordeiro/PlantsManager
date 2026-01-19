## Scripts
### Generate migrations
```ps
dotnet ef migrations add InitialCreate `
  --project Infrastructure `
  --startup-project Presentation `
  --output-dir data/Migrations
```

### Remove migrations
```ps
dotnet ef migrations remove InitialCreate `
  --project Infrastructure `
  --startup-project Presentation
```

### Generate migrations
```ps
dotnet ef update `
  --project Infrastructure `
  --startup-project Presentation
```

### Mock mosquitto
```ps
$keep=$true
while ($keep) {
    $payload = @{
        deviceId  = "device-001"
        plantId   = "plant-001"
        timestamp = (Get-Date).ToString("o")
        sensors   = @{
            temperature = 26.3
            humidity    = 70
        }
    }

    $res = (Invoke-RestMethod `
        -Method POST `
        -Uri "http://localhost:5015/api/telemetry" `
        -Body ($payload | ConvertTo-Json) `
        -ContentType "application/json")
    Write-Host $res

    $keep=$?

    Start-Sleep -Seconds 5
}
```
```ps
& 'C:\Program Files\mosquitto\mosquitto_pub.exe' -h localhost  `
  -p 1883  `
  -u rodcordeiro  `
  -P @Drigo13  `
  -t /telemetry  `
  -m '{"deviceId":"d1","temp":25}'
```
