# net-launchsettings-trap — Bölüm 4

**Dockerfile YOK (auto-gen).** Properties/launchSettings.json'da dev portu applicationUrl=http://localhost:**5111**. Bu dosya published output'a girmez (yalnız `dotnet run`). Container'da app framework default (auto-gen ASPNETCORE_URLS=5000) dinler.
Beklenen ✅: launchSettings dev portu (5111) prod'a **sızmamalı**; komuta 5111'e route ederse (kaynak taramasıyla) -> 503 (trap). Aksi halde 5000'de çalışır.
