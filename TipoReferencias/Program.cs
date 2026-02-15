string linea_texto = "esto es una linea de "+
    "texto que se va a concatenar\n "+
    "en varias lineas para mostrar\n"+
    "que se pueden concatenar\n"+
    "sin necesidad de usar el operador + "+
    "en cada linea";

Console.WriteLine(linea_texto);


string lineb_texto = @"esto es una linea de
             esta es lasegunda linea de texto
             esta es la tercera linea de texto
             sta es la cuarta linea de texto";


Console.WriteLine(lineb_texto);

string texto = "   Hola a todos"   ;

Console.WriteLine($"cantidad de caracteres {texto.Length}");
Console.WriteLine($"texto en mayuscula {texto.ToUpper()}");
Console.WriteLine($"texto en minuscula {texto.ToLower()}");
Console.WriteLine($"texto con espacios eliminados {texto.Trim()}");
Console.WriteLine($"texto con caracteres reemplazados {texto.Replace('o','a')}");
Console.WriteLine($"texto con caracteres eliminados {texto.Remove(5)}");
Console.WriteLine($"texto con caracteres insertados {texto.Insert(5," mundo")}");
Console.WriteLine($"texto con caracteres extraidos {texto.Substring(0,5)}");
Console.WriteLine($"texto con caracteres divididos {string.Join("-",texto.Split(' '))}");
Console.WriteLine($"texto con caracteres buscados {texto.IndexOf('o')}");
Console.WriteLine($"texto con caracteres comparados {string.Compare(texto,"Hola a todos")}");
Console.WriteLine($"texto con caracteres formateados {string.Format("El texto es: {0}",texto)}");
Console.WriteLine($"texto con caracteres concatenados {string.Concat(texto,"!")}");
Console.WriteLine($"texto con caracteres verificados {string.IsNullOrEmpty(texto)}");
Console.WriteLine($"texto con caracteres verificados {string.IsNullOrWhiteSpace(texto)}");
Console.WriteLine($"texto con caracteres verificados {string.IsNullOrEmpty("")}");
Console.WriteLine($"texto con caracteres verificados {texto.StartsWith("Hola")}  {texto.EndsWith("Adops")}");

Console.ReadKey();
