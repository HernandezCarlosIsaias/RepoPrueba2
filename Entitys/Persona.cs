using System;

public class Persona
{
    private string nombre;
    private int edad;
    
    public string Nombre { 
        get { return nombre; } 
        set { nombre = value; } 
    }

    public int Edad { 
        get { return edad; } 
        set { edad = value; } 
    }
}