# ELIMINAR REFERENCIAS DE PROYECTOS DE LA SOLUCIÓN
dotnet sln ..\Codex.sln remove ..\Codex.PruebasIntegracion\Codex.PruebasIntegracion.csproj
dotnet sln ..\Codex.sln remove ..\Codex.PruebasUnitarias\Codex.PruebasUnitarias.csproj
dotnet sln ..\Codex.sln remove ..\Codex.Dominio\Codex.Dominio.csproj
dotnet sln ..\Codex.sln remove ..\Codex.Infraestructura\Codex.Infraestructura.csproj
dotnet sln ..\Codex.sln remove ..\Codex.Persistencia\Codex.Persistencia.csproj
dotnet sln ..\Codex.sln remove ..\Codex.Aplicacion\Codex.Aplicacion.csproj
dotnet sln ..\Codex.sln remove ..\Codex.BlazorWASM\Codex.BlazorWASM.csproj
dotnet sln ..\Codex.sln remove ..\Codex.BlazorServer\Codex.BlazorServer.csproj
dotnet sln ..\Codex.sln remove ..\Codex.ServicioAPI\Codex.ServicioAPI.csproj
dotnet sln ..\Codex.sln remove ..\Codex.Wst\Codex.Wst.csproj

# ELIMINAR REFERENCIAS DOCUMENTACIÓN
dotnet sln ..\Codex.sln remove ..\Documentacion\Archivos\BaseDatos\01-Tablas\01-Notificacion_Email_Cat.sql --solution-folder "Documentacion"
dotnet sln ..\Codex.sln remove ..\Documentacion\Archivos\BaseDatos\02-Procedimientos\01-pa_s_Consultar_Notificacion_Email_Cat.sql --solution-folder "Documentacion"
dotnet sln ..\Codex.sln remove ..\Documentacion\Archivos\BaseDatos\03-Inserciones\01-Notificacion_Email_Cat.sql --solution-folder "Documentacion"

# AGREGAR REFERENCIAS DE PROYECTOS DE LA SOLUCIÓN
dotnet sln ..\Codex.sln add ..\Codex.PruebasIntegracion\Codex.PruebasIntegracion.csproj --solution-folder "00 Pruebas"
dotnet sln ..\Codex.sln add ..\Codex.PruebasUnitarias\Codex.PruebasUnitarias.csproj --solution-folder "00 Pruebas"
dotnet sln ..\Codex.sln add ..\Codex.Dominio\Codex.Dominio.csproj --solution-folder "04 Core"
dotnet sln ..\Codex.sln add ..\Codex.Infraestructura\Codex.Infraestructura.csproj --solution-folder "03 Infraestructura"
dotnet sln ..\Codex.sln add ..\Codex.Persistencia\Codex.Persistencia.csproj --solution-folder "03 Infraestructura"
dotnet sln ..\Codex.sln add ..\Codex.Aplicacion\Codex.Aplicacion.csproj --solution-folder "02 Aplicacion"
dotnet sln ..\Codex.sln add ..\Codex.BlazorServer\Codex.BlazorServer.csproj --solution-folder "01 Presentacion"
dotnet sln ..\Codex.sln add ..\Codex.BlazorWASM\Codex.BlazorWASM.csproj --solution-folder "01 Presentacion"
dotnet sln ..\Codex.sln add ..\Codex.ServicioAPI\Codex.ServicioAPI.csproj --solution-folder "01 Presentacion"
dotnet sln ..\Codex.sln add ..\Codex.Wst\Codex.Wst.csproj --solution-folder "01 Presentacion"

# AGREGAR REFERENCIAS DOCUMENTACIÓN
dotnet sln Codex.sln add ..\Documentacion\Archivos\BaseDatos\01-Tablas\01-Notificacion_Email_Cat.sql --solution-folder "Documentacion"
dotnet sln Codex.sln add ..\Documentacion\Archivos\BaseDatos\02-Procedimientos\01-pa_s_Consultar_Notificacion_Email_Cat.sql --solution-folder "Documentacion"
dotnet sln Codex.sln add ..\Documentacion\Archivos\BaseDatos\03-Inserciones\01-Notificacion_Email_Cat.sql --solution-folder "Documentacion"