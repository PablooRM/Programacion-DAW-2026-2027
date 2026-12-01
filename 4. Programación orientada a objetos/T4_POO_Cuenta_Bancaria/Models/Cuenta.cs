namespace T4_POO_Cuenta_Bancaria.Models;

using static System.Console;

public class Cuenta
{
    public string Titular { get; }
    public string Dni { get; }
    public decimal Saldo { get; private set;}
    public bool EsOperativa { get; private set;}

    public Cuenta(string titular, string dni)
    {
        Titular = titular;
        Dni = dni;
        Saldo = 0;
        EsOperativa = true;
    }

    public void Ingresar(decimal cantidadIng)
    {
        if (EsOperativa == false)
        {
            WriteLine("Cuenta bloqueada");
        }
        else if (cantidadIng <= 0)
        {
            WriteLine("La cantidad ingresada tiene que ser superior a 0");
        }
        else
        {
            Saldo += cantidadIng;
        }
    }

    public void Retirar(decimal cantidadRet)
    {
        if (EsOperativa == false)
        {
            WriteLine("Cuenta bloqueada");
        }
        else if (cantidadRet > 0 && Saldo >= cantidadRet )
        {
            Saldo -= cantidadRet;
        }
        else
        {
            WriteLine("Error al retirar saldo:\n no puedes retirar más de lo que tienes");
        }
    }

    public void BloquearCuenta()
    {
        EsOperativa = false;
    }
    
    public void DesbloquearCuenta()
    {
        EsOperativa = true;
    }

    public bool SonIguales(Cuenta cuentaAComparar)
    {
        if (Titular == cuentaAComparar.Titular && Dni == cuentaAComparar.Dni)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    public override string ToString()
    {
        return $"{Titular} con DNI {Dni}\nSaldo: {Saldo}\nEstado de la cuenta: {(EsOperativa ? "Activa" : "Bloqueada")}";
    }
}