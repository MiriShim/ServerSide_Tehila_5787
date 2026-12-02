using Entities;

namespace EF_CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SylabusDBContext context = new SylabusDBContext();

              if (  context.Database.EnsureCreated())
                    Console.WriteLine("Created !");
              else
                    Console.WriteLine("context.Database.EnsureCreated() == false");

         }


        public static List<Subject> GetSubjects()
        {
            try
            {
                using SylabusDBContext sylabusDBContext = new SylabusDBContext();
                var list = sylabusDBContext.Subjects.ToList();
                return list;
            }
            catch (Exception e)
            {
                Console.Beep();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(  $"Error !!!! {e.Message } - {e.InnerException?.Message }");
                Console.ForegroundColor = ConsoleColor.White  ;
                return null;

            }    
        }

        public static  Subject  GetSubjectById(int id)
        {
            try
            {
                using SylabusDBContext sylabusDBContext = new SylabusDBContext();
                var list = sylabusDBContext.Subjects.Find(4) ;
                return list;
            }
            catch (Exception e)
            {
                
                return null;

            }
        }

        public static Subject GetSubjectByName(string  name)
        {
            try
            {
                using SylabusDBContext sylabusDBContext = new SylabusDBContext();
                var list = sylabusDBContext.Subjects.FirstOrDefault (a=>a.Name==name );
                return list;
            }
            catch (Exception e)
            {
                 
                return null;

            }
        }
    }
}
