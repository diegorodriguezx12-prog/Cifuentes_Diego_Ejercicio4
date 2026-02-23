Console.WriteLine("=== Clasificación de Incidente de Seguridad === ");
Console.WriteLine("Seleccione el Tipo de Incidente:");
Console.WriteLine("Malware(1) -- Phishing(2) -- Acceso No Autorizado(3) -- Fuga de Información(4)");
Console.Write("Opción: ");
int tipoIncidente = int.Parse(Console.ReadLine());

Console.WriteLine("Activo Afectado:");
Console.WriteLine("PC(1) -- Servidor(2) -- Base de Datos(3) -- Red(4)");
Console.Write("Opcion: ");
int activo = int.Parse(Console.ReadLine());

Console.WriteLine("Datos Comprometidos:");
Console.WriteLine("Ninguno(1) -- Internos(2) -- Personales(3) -- Financieros(4)");
Console.Write("Opcion: ");
int datos = int.Parse(Console.ReadLine());

Console.Write("¿Se detecto persistencia? (S/N): ");
string persistencia = Console.ReadLine();

Console.Write("Numero de usuarios afectados: ");
int usuarios = int.Parse(Console.ReadLine());

if (tipoIncidente < 1 || tipoIncidente > 4)
{
    Console.WriteLine("Error: tipo de incidente no valido");
    return;
}
else if (activo < 1 || activo > 4)
{
    Console.WriteLine("Error: activo no valido");
    return;
}
else if (usuarios < 0)
{
    Console.WriteLine("Error: el numero de usuarios no puede ser negativo");
    return;
}

string severidad = "Baja";
string respuesta = "Monitoreo preventivo";
switch (tipoIncidente)
{
    case 1: // Malware
        if (activo == 2 || activo == 3) // Servidor o Base de Datos
        {
            if (persistencia == "S" || persistencia == "s")
            {
                severidad = "Critica";
                respuesta = "Aislamiento inmediato y analisis forense";
            }
            else
            {
                severidad = "Alta";
                respuesta = "Limpieza de sistema y cambio de credenciales";
            }
        }
        else
        {
            severidad = "Media";
            respuesta = "Escaneo de antivirus y revision de logs";
        }
        break;

    case 4:
        if (datos == 4)
        {
            severidad = "Critica";
            respuesta = "Notificacion legal y bloqueo de cuentas afectadas";
        }
        else if (datos == 3)
        {
            severidad = "Alta";
            respuesta = "Auditoria de permisos y cambio de politicas";
        }
        break;

    case 3:
        if (activo == 4) 
        {
            severidad = "Alta";
            respuesta = "Reconfiguracion de Firewall y VPN";
        }
        else
        {
            severidad = "Media";
            respuesta = "Revocacion de acceso y revision de cuentas";
        }
        break;

    default:
        if (usuarios > 50)
        {
            severidad = "Media";
            respuesta = "Capacitacion de usuarios y reseteo de contraseñas masivo";
        }
        else
        {
            severidad = "Baja";
            respuesta = "Bloqueo de remitente y alerta de seguridad";
        }
        break;
}

if (usuarios > 500 && severidad != "Critica")
{
    severidad = "Alta";
}
Console.WriteLine("-------------------------------------------");
Console.WriteLine("RESUMEN DEL INCIDENTE");
Console.WriteLine("Severidad final: " + severidad);
Console.WriteLine("Respuesta sugerida: " + respuesta);
Console.WriteLine("-------------------------------------------");