Proyecto listo para abrir en Visual Studio.

Instrucciones:
1. Descomprime el zip y abre GuiaCompleta.sln en Visual Studio 2019/2022.
2. Restaura/compila la solución (Ctrl+Shift+B).
3. Ejecuta el proyecto 'principal2' (clic derecho -> Set as Startup Project -> Debug -> Start).
Notas:
- El proyecto usa .NET Framework 4.7.2 (net472). Si tu VS no lo reconoce, instala el targeting pack o cambia el TargetFramework en los .csproj.
- Para pruebas de correo, instala y ejecuta smtp4dev y deja smtpServer=localhost en App.config.
