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