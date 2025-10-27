namespace es
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona p = new Insegnante();
            p.Nome = "Mario Rossi";
            int anniInsegnamento=((Insegnante)p).AnniDiInsegnamento = 10;
            Console.WriteLine(anniInsegnamento);
            p = new Studente();
            bool religione=((Studente)p).InsegnamentoReligione=true;
           if (religione)
            {
                Console.WriteLine("Lo studente segue l'insegnamento della religione.");
            }
            else
            {
                Console.WriteLine("Lo studente non segue l'insegnamento della religione.");
            }
           object c = new Insegnante();
           ((Insegnante)c).Nome = "Giovanni Bianchi";
           Console.WriteLine(((Insegnante)c).Nome);
           ((Insegnante)c).AnniDiInsegnamento = 5;
           Console.WriteLine(((Insegnante)c).AnniDiInsegnamento);
           ((Studente)c).InsegnamentoReligione = false;
           Console.WriteLine(((Studente)c).InsegnamentoReligione);

        }
    }
}
