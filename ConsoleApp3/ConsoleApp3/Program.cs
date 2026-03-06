using System;
using System.IO;
using System.Collections.Generic;

class Cajero
{
    // Matriz de cuentas: numero, clave, nombre
    static string[,] cuentas;
    // Matriz de saldos
    static decimal[,] saldos;

    // Lista de movimientos (máximo 5 por cuenta)
    static List<string>[] movimientos;

    static int totalCuentas;
    static string archivo = "cuentas.txt";

    static void Main()
    {
        Cargar(); // leer archivo y llenar matrices

        Console.WriteLine("   CAJERO AUTOMÁTICO   ");

        int indice = IniciarSesion();
        if (indice == -1)
        {
            Console.WriteLine("Acceso denegado.");
            return;
        }

        int opcion = 0;
        do
        {
            Console.WriteLine("\n1. Depósito o Consignación");
            Console.WriteLine("2. Retiro");
            Console.WriteLine("3. Consulta de saldo");
            Console.WriteLine("4. Consulta últimos 5 movimientos");
            Console.WriteLine("5. Cambio de clave");
            Console.WriteLine("6. Salir");
            Console.Write("Elija una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: Depositar(indice); break;
                case 2: Retirar(indice); break;
                case 3: ConsultarSaldo(indice); break;
                case 4: ConsultarMovimientos(indice); break;
                case 5: CambiarClave(indice); break;
                case 6: Console.WriteLine("Adiós."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }

        } while (opcion != 6);
    }

    // ------------------ FUNCIONES ------------------

    static void Cargar()
    {
        string[] lineas = File.ReadAllLines(archivo);
        totalCuentas = lineas.Length;

        cuentas = new string[totalCuentas, 3];
        saldos = new decimal[totalCuentas, 1];
        movimientos = new List<string>[totalCuentas];

        for (int i = 0; i < totalCuentas; i++)
        {
            string[] datos = lineas[i].Split(',');
            cuentas[i, 0] = datos[0]; // cuenta
            cuentas[i, 1] = datos[1]; // clave
            cuentas[i, 2] = datos[3]; // nombre
            saldos[i, 0] = decimal.Parse(datos[2]); // saldo

            movimientos[i] = new List<string>();
        }
    }

    static void Guardar()
    {
        using (StreamWriter sw = new StreamWriter(archivo))
        {
            for (int i = 0; i < totalCuentas; i++)
            {
                sw.WriteLine($"{cuentas[i, 0]},{cuentas[i, 1]},{saldos[i, 0]},{cuentas[i, 2]}");
            }
        }
    }

    static int IniciarSesion()
    {
        Console.Write("Ingrese el número de la cuenta: ");
        string numCuenta = Console.ReadLine();

        Console.Write("Ingrese la clave: ");
        string clave = Console.ReadLine();

        for (int i = 0; i < totalCuentas; i++)
        {
            if (cuentas[i, 0] == numCuenta && cuentas[i, 1] == clave)
            {
                Console.WriteLine($"Bienvenido(a) {cuentas[i, 2]}");
                return i;
            }
        }
        return -1;
    }

    static void Depositar(int indice)
    {
        Console.Write("Monto a depositar: ");
        decimal monto = decimal.Parse(Console.ReadLine());

        saldos[indice, 0] += monto;
        movimientos[indice].Add($"Depósito: +{monto} (Saldo: {saldos[indice, 0]})");
        LimitarMovimientos(indice);

        Console.WriteLine("Depósito realizado. Nuevo saldo: " + saldos[indice, 0]);
        Guardar(); // 🔹 actualiza el archivo
    }

    static void Retirar(int indice)
    {
        Console.Write("Monto a retirar: ");
        decimal monto = decimal.Parse(Console.ReadLine());

        if (monto <= saldos[indice, 0])
        {
            saldos[indice, 0] -= monto;
            movimientos[indice].Add($"Retiro: -{monto} (Saldo: {saldos[indice, 0]})");
            LimitarMovimientos(indice);

            Console.WriteLine("Retiro realizado. Nuevo saldo: " + saldos[indice, 0]);
            Guardar(); // 🔹 actualiza el archivo
        }
        else
        {
            Console.WriteLine("Fondos insuficientes.");
        }
    }

    static void ConsultarSaldo(int indice)
    {
        Console.WriteLine($"Su saldo es: {saldos[indice, 0]}");
    }

    static void ConsultarMovimientos(int indice)
    {
        Console.WriteLine("Últimos movimientos:");
        if (movimientos[indice].Count == 0)
        {
            Console.WriteLine("No tiene movimientos registrados.");
        }
        else
        {
            foreach (string mov in movimientos[indice])
            {
                Console.WriteLine(mov);
            }
        }
    }

    static void CambiarClave(int indice)
    {
        Console.Write("Ingrese su clave actual: ");
        string claveActual = Console.ReadLine();

        if (claveActual == cuentas[indice, 1])
        {
            Console.Write("Ingrese la nueva clave: ");
            string nuevaClave = Console.ReadLine();
            cuentas[indice, 1] = nuevaClave;

            Console.WriteLine("Clave actualizada con éxito.");
            Guardar(); // 🔹 actualiza el archivo
        }
        else
        {
            Console.WriteLine("Clave incorrecta.");
        }
    }

    // Mantener solo los últimos 5 movimientos
    static void LimitarMovimientos(int indice)
    {
        if (movimientos[indice].Count > 5)
        {
            movimientos[indice].RemoveAt(0); // elimina el más viejo
        }
    }
}
    
    
