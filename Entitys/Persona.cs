using System;
public abstract class Persona
{
    private string nombre;
    private string apellido;

    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }

    public string Apellido
    {
        get { return apellido; }
        set { apellido = value; }
    }
}