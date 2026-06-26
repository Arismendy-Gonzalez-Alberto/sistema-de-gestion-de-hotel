using System;
using System.Collections.Generic;

// 1. Abstraccion
public abstract class Habitacion
{
    public int numero { get; set; }
    public decimal precio_base { get; set; }
    public bool disponible { get; set; }

    public Habitacion(int num, decimal precio)
    {
        numero = num;
        precio_base = precio;
        disponible = false;
    }


    public abstract decimal calcular_precio();

    public virtual string mostrar_informacion()
    {
        return $"Habitación {numero} - Precio base: {precio_base:C}";
    }
}

// 2. herencia
public class Habitacion_simple : Habitacion
{
    public Habitacion_simple(int num, decimal precio) : base(num, precio) { }

    public override decimal calcular_precio()
    {
        return precio_base;
    }

    public override string mostrar_informacion()
    {
        return $"Habitación Simple {numero} - Costo: {calcular_precio():C}";
    }
}

public class Habitacion_doble : Habitacion
{
    
    private int _cantidadCamas;

    public int cantidad_camas
    {
        get => _cantidadCamas;
        set
        {
            if (value <= 0)
                throw new ArgumentException("La cantidad de camas debe ser mayor que cero.");
            _cantidadCamas = value;
        }
    }

    public Habitacion_doble(int num, decimal precio, int cantidad_Camas) : base(num, precio)
    {
        cantidad_camas = cantidad_Camas;
    }

    public override decimal calcular_precio()
    {
        
        return precio_base * 1.2m;
    }

    public override string mostrar_informacion()
    {
        return $"Habitación Doble {numero} - {cantidad_camas} camas - Costo: {calcular_precio():C}";
    }
}

public class Suite : Habitacion
{
    public bool Jacuzzi { get; set; }

    public Suite(int num, decimal precio, bool jacuzzi) : base(num, precio)
    {
        Jacuzzi = jacuzzi;
    }

    public override decimal calcular_precio()
    {
        
        return precio_base * 2.0m;
    }

    public override string mostrar_informacion()
    {
        string jacuzzi = Jacuzzi ? "con jacuzzi" : "sin jacuzzi";
        return $"Suite {numero} - {jacuzzi} - Costo: {calcular_precio():C}";
    }
}

// 3. encapsulamiento
public class Cliente
{
    private string _nombre;
    private string _email;
    private string _telefono;

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre no puede estar vacío.");
            _nombre = value;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                throw new ArgumentException("Email inválido. Debe contener '@'.");
            _email = value;
        }
    }

    public string Telefono
    {
        get => _telefono;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
                throw new ArgumentException("Teléfono inválido. Debe tener al menos 10 dígitos.");
            _telefono = value;
        }
    }

    public Cliente(string nombre, string email, string telefono)
    {
        Nombre = nombre;
        Email = email;
        Telefono = telefono;
    }

    public override string ToString()
    {
        return $"{Nombre} - {Email} - {Telefono}";
    }
}

//  4. polimorfismo
public class Reserva
{
    public Cliente Cliente { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    private List<Habitacion> _habitaciones = new List<Habitacion>();

    public IReadOnlyList<Habitacion> Habitaciones => _habitaciones;

    public Reserva(Cliente cliente, DateTime inicio, DateTime fin)
    {
        Cliente = cliente;
        FechaInicio = inicio;
        FechaFin = fin;
    }

    public void AgregarHabitacion(Habitacion habitacion)
    {
        if (habitacion.disponible)
            throw new InvalidOperationException("La habitación ya está ocupada.");
        habitacion.disponible = true;
        _habitaciones.Add(habitacion);
    }

    
    public decimal calculo_total()
    {
        decimal total = 0;
        foreach (var h in _habitaciones)
        {
            total += h.calcular_precio();
        }
        return total;
    }

    public void mostrar_detalle()
    {
        Console.WriteLine($"Reserva a nombre de: {Cliente.Nombre}");
        Console.WriteLine($"Período: {FechaInicio:dd/MM/yyyy} - {FechaFin:dd/MM/yyyy}");
        Console.WriteLine("Habitaciones reservadas:");
        foreach (var h in _habitaciones)
        {
            
            Console.WriteLine($"  - {h.mostrar_informacion()}");
        }
        Console.WriteLine($"Total a pagar: {calculo_total():C}");
    }
}

// 5. Progrma principal
class Program
{
    static void Main()
    {
        try
        {
            
            Cliente cliente1 = new Cliente("Ana Pérez", "ana@mail.com", "5551234567");
            Cliente cliente2 = new Cliente("Carlos Gómez", "carlos@mail.com", "5559876543");

            
            Habitacion_simple simple = new Habitacion_simple(101, 100.00m);
            Habitacion_doble doble = new Habitacion_doble(202, 150.00m, 2);
            Suite suite = new Suite(303, 300.00m, true);

            
            Reserva reserva = new Reserva(cliente1, DateTime.Now, DateTime.Now.AddDays(3));
            reserva.AgregarHabitacion(simple);
            reserva.AgregarHabitacion(doble);
            reserva.AgregarHabitacion(suite);

            
            reserva.mostrar_detalle();

            
            Console.WriteLine("\n--- Prueba de encapsulamiento ---");
            try
            {
                Cliente invalido = new Cliente("", "correo", "123");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error controlado: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}