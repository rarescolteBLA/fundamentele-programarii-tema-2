using System;
using System.Reflection;
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {

            Console.Write("Scrie numarul exercitiului:");
            string ex = Console.ReadLine();
            string EX = $"ex{ex}";
            MethodInfo method = typeof(Program).GetMethod(EX, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            if (method != null)
            {
                method.Invoke(null, null);
            }
            else
            {
                Console.WriteLine("nu exista un exercitiu cu numatl acesta");
            }
        }

    }
    static void ex1()
    {
        Console.WriteLine("pentru a afla cate numere dintro segventa sunt pare,\nscrie o segventa ne numere(pentru a iesi din problema scrie\"X\")");
        while (true)
        {
            string x = Console.ReadLine();
            if (x == "X") { break; }
            int Numar = int.Parse(x);
            if (Numar % 2 == 0)
            {
                Console.Write("-par\n");
            }
            else { Console.Write("-impar\n"); }
        }
    }
    static void ex2()
    {

        Console.WriteLine("pentru a afla cate numere dintro segventa sunt pozitive/negative/egale cu 0,\nscrie o segventa ne numere (pentru a iesi \"X\" pentru rezultat \"N\")");
        int nrPozitive = 0;
        int nrNegative = 0;
        int zero = 0;
        while (true)
        {
           
            string x = Console.ReadLine();
            if (x == "X") { break; }
            if (x == "N")
            {
                Console.WriteLine($"ïn total sunt \n{nrPozitive} numere pozitive\n{nrNegative} numere negative\n{zero} numere egale cu zero");
            }
            else
            {
                int i = int.Parse(x);
                if (i > 0) { nrPozitive++; }
                else if (i < 0) { nrNegative++; }
                else if (i == 0) { zero++; }
            }

        }
    }
    static void ex3()
    {
        Console.Write("pentru a afla suma si produsul fiecarui numar de la 1 la N\nN = ");
        int N = int.Parse(Console.ReadLine());
        int suma = 0;
        int produs = 0;
        for (int i = 1; i < N; i++)
        {
            suma += i;

            produs *= i;
        }
        Console.WriteLine($"suma = {suma}\nprodus = {produs}");
    }
    static void ex4()
    {
        Console.WriteLine("scrie o secventa de numere separate de  \" \":");
        string x = Console.ReadLine();
        Console.WriteLine("scrie un numar pe care sa il caut");
        string nr = Console.ReadLine();
        int A=0;
        int numarulNr = -1;
        bool found = false;
        for (int i = 0; i < x.Length; i++)
        {
            A = 0;
            while (x[i + A] == nr[A])
            {
                A++;
                if (A == nr.Length) { numarulNr++; found=true; break;  }
            }
            if (x[i]==' ') { numarulNr++; }
            if (found!) break;
        }
        Console.WriteLine($"numarul dat e pe pozitia{numarulNr}");

    }
    static void ex5()
    {
        Console.WriteLine("scrie o secventa de numere despartite de \"Enter\" (pentru a iesi \"X\")");
        int Pozitie = 0;
        while (true)
        {
            string nr = Console.ReadLine();
            if (nr == "X") { break; }
            else
            {
                int numar = int.Parse(nr);
                if (numar == Pozitie) { Console.WriteLine($"este egal cu pozitia pe care se afla(pozitia {Pozitie})"); }
                else { Console.WriteLine($"nu este egal cu pozitia pe care se afla(pozitia {Pozitie})"); }
                Pozitie++;
            }
        }
    }
    static void ex6()
    {
        Console.WriteLine("scrie o secventa de numere despartite de \"Enter\"(pentru a iesi \"X\" pentru rezultat \"N\")");
        int nrPrecedent = -2000000000;
        bool crescator = true;
        while (true)
        {
            string nr = Console.ReadLine();
            if (nr == "X") { break; }
            if (nr == "N")
            {
                Console.WriteLine($"in total sunt ");
            }
            else
            {
                int numar = int.Parse(nr);
                if (numar > nrPrecedent) { numar = nrPrecedent; }
                else { crescator = false; }
            }
            if (crescator) { Console.WriteLine("multimea data este crescatoare"); }
            else { Console.WriteLine("multimea data nu este crescatoare"); }

        }
    }
    static void ex7()
    {
        Console.WriteLine("scrie o secventa de numere despartite de \"Enter\"(pentru a iesi \"X\" pentru rezultat \"N\")");
        int nrMic = int.Parse(Console.ReadLine());
        int nrMare=nrMic;
        while (true)
        {
            string nr = Console.ReadLine();
            if (nr == "X") { break; }
            if (nr == "N")
            {
                Console.WriteLine($"cel mai mic numar este {nrMic} iar cel mai mare numar esta {nrMare}");
            }
            else
            {
                int numar = int.Parse(nr);
                if (numar > nrMare) { numar = nrMare; }
                else if(numar < nrMic) { numar = nrMic; }

            }
        }
    }
    static void ex8()
    {
        Console.Write("pentru a afla al N numar din secventa lui Fibonacci\nN = ");
        int NdinFibonacci = int.Parse(Console.ReadLine());
        int nrPrecedent = 0;
        int nrCurent = 1;
        for (int i = 1; i <= NdinFibonacci-1; i++)
        {
            (nrPrecedent, nrCurent) = (nrCurent, nrCurent + nrPrecedent);
        }
        Console.WriteLine($"{nrPrecedent}");
    }
    static void ex9()
    {
        Console.WriteLine("scrie o secventa de numere despartite de \"Enter\"(pentru a iesi \"X\" pentru rezultat \"N\")");
        int nrActual;
        int nrPrecedent=0;
        bool crescator = false;
        bool descrescator = false;
        while (true)
        {
            string nr = Console.ReadLine();
            if (nr == "X") { break; }
            if (nr == "N")
            {
                if (crescator) { Console.WriteLine("multimea data este monoton crescatoare"); }
                if (descrescator) { Console.WriteLine("multimea data este monoton descrescatoare");}
                nrPrecedent = 0;
                crescator = false;
                descrescator = false;
            }
            else
            {
                nrActual = int.Parse(nr);
                if (nrPrecedent == 0) { nrPrecedent = nrActual; }
                else
                {
                    if (nrPrecedent < nrActual) { crescator = true; nrPrecedent = nrActual; }
                    if (nrPrecedent > nrActual) { descrescator = true; nrPrecedent = nrActual; }
                    if (crescator == descrescator) { Console.WriteLine("multimea data nu este monotona"); break; }
                }
            }
        }
    }
    static void ex10()
    {
        Console.WriteLine("scrie o secventa de numere despartite de \"Enter\"(pentru a iesi \"X\" pentru rezultat \"N\")");
        int primulNr = int.Parse(Console.ReadLine());
        int NrConsecutive = 1;
        int NumarulMaximDeNumereConsecutive=0;
        while (true)
        {
            if (NrConsecutive > NumarulMaximDeNumereConsecutive){NumarulMaximDeNumereConsecutive = NrConsecutive;}
            string nr = Console.ReadLine();
            if (nr == "X") { break; }
            if (nr == "N")
            {
                Console.WriteLine($"numarul maxim de numere consecutive {NumarulMaximDeNumereConsecutive}");
            }
            else
            {
                int numar = int.Parse(nr);
                if (numar == primulNr) { NrConsecutive++;}
                else
                {
                    primulNr = numar;
                    NrConsecutive = 1;
                }


            }
        }
    }
    static void ex11()
    {
        Console.WriteLine("scrie o secventa de numere despartite de \"Enter\"(pentru a iesi \"X\" pentru rezultat \"N\")");
        int inversa=0;
        while (true)
        {
            
            string nr = Console.ReadLine();
            if (nr == "X") { break; }
            if (nr == "N")
            {
                Console.WriteLine($"suma inverselor numerelor din multimea introdusa este {inversa} ");
            }
            else
            {
                int numar = int.Parse(nr);
                inversa += -numar;
            }
        }
    }
    static void ex12()
    {
        Console.WriteLine("scrie o secventa de numere despartite de \"Enter\"(pentru a iesi \"X\" pentru rezultat \"N\")");
        int NrCrescator = 0;
        bool despartitor =false;
        int NrPropozitii = 0;
        while (true)
        {
            
            string nr = Console.ReadLine();
            if (nr == "X") { break; }
            if (nr == "N")
            {
                Console.WriteLine($"numarul de cuvinte este {NrPropozitii} ");
            }
            else
            {
                int numar = int.Parse(nr);
                if (numar == NrCrescator + 1)
                {
                    if (despartitor!) { NrPropozitii++; }
                    despartitor = true;
                    NrCrescator++;
                }
                else if (numar == 0)
                { 
                    despartitor = false;
                }
            }
        }
    }
    static void ex13()
    {
        int n;
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("NU");
            return;
        }

        int rupturi = 0;

        Console.Write("Primul numar: ");
        int primul = int.Parse(Console.ReadLine());
        int precedent = primul;
        int curent = 0;

        for (int i = 2; i <= n; i++)
        {
            Console.Write($"Numarul {i}: ");
            curent = int.Parse(Console.ReadLine());

            if (precedent > curent)
                rupturi++;

            precedent = curent;
        }

        int ultimul = precedent;

        
        if (ultimul > primul)
            rupturi++;

        if (rupturi <= 1)
            Console.WriteLine("DA");
        else
            Console.WriteLine("NU");
    }
    static void ex14()
    {
        Console.Write("Introdu numarul de elemente: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 2)
        {
            Console.WriteLine("Secventa este monotona (are mai putin de 2 elemente).");
            return;
        }

        Console.Write("Introdu primul numar: ");
        int prev = int.Parse(Console.ReadLine());

        bool crescatoare = true;
        bool descrescatoare = true;

        for (int i = 2; i <= n; i++)
        {
            Console.Write("Introdu numarul: ");
            int curent = int.Parse(Console.ReadLine());

            if (curent < prev)
                crescatoare = false;

            if (curent > prev)
                descrescatoare = false;

            prev = curent;
        }

        if (crescatoare)
            Console.WriteLine("Secventa este monotona crescatoare.");
        else if (descrescatoare)
            Console.WriteLine("Secventa este monotona descrescatoare.");
        else
            Console.WriteLine("Secventa NU este monotona.");
    }
    static void ex15()
    {
        Console.Write("Introdu numarul de elemente: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 3)
        {
            Console.WriteLine("NU este secventa bitonica.");
            return;
        }

        Console.Write("Introdu primul numar: ");
        int prev = int.Parse(Console.ReadLine());

        bool crescator = true;
        bool aScazut = false;
        bool bitonica = true;

        for (int i = 2; i <= n; i++)
        {
            Console.Write("Introdu numarul: ");
            int curent = int.Parse(Console.ReadLine());

            if (crescator)
            {
                if (curent < prev)
                {
                    crescator = false;
                    aScazut = true;
                }
            }
            else
            {
                if (curent > prev)
                {
                    bitonica = false;
                    break;
                }
            }

            prev = curent;
        }

        if (bitonica && aScazut)
            Console.WriteLine("Secventa este bitonica.");
        else
            Console.WriteLine("Secventa NU este bitonica.");
    }
    static void ex16()
    {
        Console.Write("Introdu numarul de elemente: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 3)
        {
            Console.WriteLine("Secventa este bitonica rotita.");
            return;
        }

        Console.Write("Introdu primul numar: ");
        int first = int.Parse(Console.ReadLine());
        int prev = first;

        int schimbari = 0;
        int directie = 0; 

        for (int i = 2; i <= n; i++)
        {
            Console.Write("Introdu numarul: ");
            int curent = int.Parse(Console.ReadLine());

            if (curent > prev)
            {
                if (directie == -1) schimbari++;
                directie = 1;
            }
            else if (curent < prev)
            {
                if (directie == 1) schimbari++;
                directie = -1;
            }

            prev = curent;
        }
        if (first > prev)
        {
            if (directie == 1) schimbari++;
        }
        else if (first < prev)
        {
            if (directie == -1) schimbari++;
        }

        if (schimbari <= 2)
            Console.WriteLine("Secventa este bitonica rotita.");
        else
            Console.WriteLine("Secventa NU este bitonica rotita.");
    }
    static void ex17()
    {
        Console.WriteLine("scrie o secventa formata din 0 si 1 acestea reprezinta \"(\" si \")\" programul iti va spune daca secventa este corecta");
        Console.Write("secventa = ");
        string secventa = Console.ReadLine();
        int zero = 0;
        int unu = 0;
        if (secventa[0] == '0' && secventa[secventa.Length - 1] == '1')
        {
            for (int i = 0; i < secventa.Length; i++)
            {
                if (secventa[i] == '0') { zero++; }
                else if (secventa[i] == '1') {  unu++; }
            }
            if (zero == unu) { Console.WriteLine($"secventa este buna si formata din {zero} paranteze"); }
            else { Console.WriteLine("secventa nu e buna"); }
        }
        else { Console.WriteLine("secventa nu e buna"); }
    }
}

