using System;

namespace proyectoFinal
{
    internal class CunetaBancaria
    {
        class Banco
        {
            //atirbutos 
            private string titular;
            private string numeroCuenta;
            private float saldo;
            //metodo constructor
            public Banco(string titular, string numeroCuenta, float saldo)
            {
                this.titular = titular;
                this.numeroCuenta = numeroCuenta;
                this.saldo = saldo;
            }
            //metodos
            //depositar
            public void Depositar(float cantidad)
            {
                Console.WriteLine("[Cantidad a depositar]");
                cantidad = float.Parse(Console.ReadLine());
                if (cantidad > 0)
                {
                    saldo = +cantidad;
                    Console.WriteLine("[transaccion realizada con exito]");
                }
                else
                {
                    Console.WriteLine("la cantidad debe ser psitiva");
                }
            }
            //retirar
            public void retirar(float cantidad)
            {
                Console.WriteLine("[Cantidad a retirar]");
                cantidad = float.Parse(Console.ReadLine());
                if (cantidad > saldo)
                {
                    Console.WriteLine("[Saldo insufisiente]");
                }
                else
                {
                    saldo = -cantidad;
                    Console.WriteLine("[transaccion realizada con exito]");
                }
            }
            //mostrar informacion
            public void mostrarInfo()
            {
                Console.WriteLine("[Datos del usuario]");
                Console.WriteLine("[------------------]");
                Console.WriteLine("[Nombre del titular]: " + titular);
                Console.WriteLine("[Numero de cuenta]: " + numeroCuenta);
                Console.WriteLine("[Saldo disponible]: " + saldo);
                Console.WriteLine("[------------------]");
            }
            //int main()
            static void Main(string[] args)
            {
                //variables
                string titular;
                string numeroCuenta;
                float saldo = 0, cantidad = 0;
                int opc;
                //objeto
                Banco cuenta1 = null;
                do
                {
                    Console.WriteLine("---[Banco nacional]---");
                    Console.WriteLine("[1] Crear cuenta");
                    Console.WriteLine("[2] Depositar");
                    Console.WriteLine("[3] Retirar");
                    Console.WriteLine("[4] Mostrar informacion");
                    Console.WriteLine("[5] Salir");
                    opc = int.Parse(Console.ReadLine());
                    switch (opc)
                    {
                        case 1:
                            Console.WriteLine("[Registro de usuario]");
                            Console.WriteLine("[Nombre del titular]");
                            titular = Console.ReadLine();
                            Console.WriteLine("[Numero de cuenta]");
                            numeroCuenta = Console.ReadLine();
                            cuenta1 = new Banco(titular, numeroCuenta, saldo);
                            Console.WriteLine("[Cuenta creada con exito]");
                            break;
                        case 2:
                            if (cuenta1 == null)
                            {
                                Console.WriteLine("[primero cree una cuneta por favor]");
                            }
                            else
                            {
                                Console.WriteLine("---[Banco nacional]---");
                                cuenta1.Depositar(cantidad);
                            }
                            break;
                        case 3:
                            if (cuenta1 == null)
                            {
                                Console.WriteLine("[primero cree una cuneta por favor]");
                            }
                            else
                            {
                                Console.WriteLine("---[Banco nacional]---");
                                cuenta1.retirar(cantidad);
                            }
                            break;
                        case 4:
                            if (cuenta1 == null)
                            {
                                Console.WriteLine("[primero cree una cuneta por favor]");
                            }
                            else
                            {
                                Console.WriteLine("---[Banco nacional]---");
                                cuenta1.mostrarInfo();
                            }
                            break;
                        case 5:
                            Console.WriteLine("[Gracias por su visita]");
                            break;
                        default:
                            Console.WriteLine("[Opcion no valida]");
                            break;
                    }
                } while (opc != 5);
            }
        }
    }
}
//para crear nuevos proyectos en visual studio usar el comando: 
// "dotnet new console -o nombredelproyecto"

//para depurar el proyecto usar comando:
// "> .NET: Generate Assets for Build and Debug"