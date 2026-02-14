// See https://aka.ms/new-console-template for more information
using System;


/*Vehiculo vehiculo = new Vehiculo ();
vehiculo.modelo = "F3";
vehiculo.marca = "Ferrari";
vehiculo.matricula = "33746383";
vehiculo.Dueno = "Carlos";
vehiculo.Ano = 2026;
vehiculo.Estado = "nuevo";



Console.WriteLine(vehiculo.modelo);
Console.WriteLine(vehiculo.marca);
Console.WriteLine(vehiculo.matricula);
Console.WriteLine(vehiculo.Dueno);
Console.WriteLine(vehiculo.Ano);
Console.WriteLine(vehiculo.Estado);
Console.WriteLine(vehiculo.mostrarDetalles());
class Vehiculo
{
    public string modelo {get;set;}
    public void mostrarmodelo()
    {
        Console.WriteLine("el modelo del Vehiculo es " + modelo);
    }
    public string marca{get;set;}
    public void mostrarmarca()
    {
        Console.WriteLine("la marca del vehiculo es" + marca);
    }
    public string matricula{get;set;}
    public void mostrarmatricula()
    {
        Console.WriteLine("la matricula del vehiculo es " + matricula);
    }
    private string dueno{get;set;}
    public string Dueno
    {
        get {return dueno;}

        set {dueno = Value;}
            
    }
    public void mostrardueno()
    {
        Console.WriteLine("el dueno del vehiculo es" + dueno);
    }
    private int ano{get;set;}
    public int Ano
    {
        get{return ano;}
        set{ ano = value;}
    }
    public void mostrarano()
    {
        Console.WriteLine("el ano del vehiculo es " + ano);
    }
    private string estado{get;set;}
    public string Estado
    {
        get{return estado;}
        set{estado = value;}
    }
    public void mostrarestado()
    {
        Console.WriteLine("el estado del vehiculo es " + estado);
    }
    public string mostrarDetalles()
    {
        return "\nmodelo" + mostrarmodelo +
        "\nmarca" + mostrarmarca +
        "\nmatricula" + mostrarmatricula +
        "\ndueno" + mostrardueno() +
        "\nano" + mostrarano +
        "\nestado" + mostrarestado;

        
        
    }
    
}*/
using System;
using System.ComponentModel;
using Microsoft.VisualBasic;

Vehiculo vehiculo = new ();

vehiculo.modelo = "F3";
vehiculo.marca = "Ferrari";
vehiculo.dueno = "Carlos";
vehiculo.matricula = "23457854";
vehiculo.estado = "Nuevo ";
vehiculo.velocidad = " De 0 A 100 KM/H";
vehiculo.lugar = "lugar de comprar cyber dealer";

Console.WriteLine("ingrese los detalles del vehiculo que decea saber");
string datosVehiculo = Console.ReadLine().Trim();




switch (datosVehiculo)
{
    case "1":
    case "modelo":
    Console.WriteLine("El  modelo del Vehiculo es " + vehiculo.modelo);
    break;

    case "2":
    case "marca":
    Console.WriteLine("La marca del Vehiculo es "+ vehiculo.marca);
    break;

    case "3":
    case "dueno":
    Console.WriteLine("El dueno del vehiculo es " + vehiculo.dueno);
    break;

    case "4":
    case "matricula":
    Console.WriteLine("la matricula del vehiculo es " + vehiculo.matricula);
    break;

    case "5":
    case "la velocidad":
    Console.WriteLine("la velocidad del vehiculo es " + vehiculo.velocidad);
    break;

    case "6":
    case "estado":
    Console.WriteLine("el estado del vehiculo es" + vehiculo.estado);
    break;

    case "7":
    case "el lugar de venta del vehiculo es":
    Console.WriteLine("el lugar de venta del vehiculo es " + vehiculo.lugar);
    break;
    
    case "8":
    case "todos los detalles del vehiculo":
    Console.WriteLine(vehiculo.mostrarTodosLosDetalles());
    break;

    default:
    Console.WriteLine("elige una de la opciones");
    break;

}

class Vehiculo
{
    public string modelo{get; set;}
    public string marca{get;set;}
    public string dueno{get;set;}
    private string _matricula{get;set;}
    public string matricula {
                    get{return _matricula;}
                    set{_matricula = value;}
    }
    private string _velocidad {get;set;}
    public string velocidad
    {
        get{return _velocidad;}
        set{_velocidad = value;}
    }
    private string _lugar {get;set;}
    public string lugar{
        get{return _lugar; }
        set{_lugar = value;}
    }
    private string _estado {get;set;}
public string estado
    {
        get{return _estado;}
        set{_estado = value;}
    }
    public string mostrarTodosLosDetalles()
    {
        return "\nmodelo" + modelo 
        + "\nmarca" + marca 
        + "\ndueno" + dueno 
        + "\nmatricula" + matricula
        + "\nvelocidad" + velocidad 
        + "\nlugar" + lugar
        + "\nestado" + estado;
    }
}



/*public String modelo{get;set;} = "";
    public String marca {get;set;}= "";
    public String matricula {get;set;} = "";
    private string dueno {get;set;} = "";*/