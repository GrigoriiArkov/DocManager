using DocManager.Core;
using DocManager.Core.Dtos;
using DocManager.Core.IRepositories;
using DocManager.Dal;

namespace DocManager
{
    public class Program
    {
        static void Main(string[] args)
        {
            DataContext dataContext = new DataContext();
            dataContext.Database.EnsureCreated();

            SpecificationRepository s1Repository = new SpecificationRepository(dataContext);
            int катерId = s1Repository.Add(new SpecificationDto() { Name = "Катер", Designation = "АБВ.001.000" });

            SpecificationRepository s2Repository = new SpecificationRepository(dataContext);
            int машинаId = s2Repository.Add(new SpecificationDto() { Name = "Машина", Designation = "АБВ.002.000" });

            AssemblyDrawingRepository a1Repository = new AssemblyDrawingRepository(dataContext);
            var e = a1Repository.Add(new AssemblyDrawingDto() { Name = "Катер СБ", Designation = "АБВ.001.000 СБ", 
                Format = "A1", SpecificationId = катерId});

            AssemblyDrawingRepository a2Repository = new AssemblyDrawingRepository(dataContext);
            var r = a2Repository.Add(new AssemblyDrawingDto() { Name = "Машина СБ", Designation = "АБВ.002.000 СБ",
                Format = "A2", SpecificationId = машинаId});

            DetailDrawingRepository d11Repository = new DetailDrawingRepository(dataContext);
            var t = d11Repository.Add(new DetailDrawingDto() { Name = "Киль", Designation = "АБВ.001.001",
                Format = "A3", SpecificationId = катерId});

            DetailDrawingRepository d12Repository = new DetailDrawingRepository(dataContext);
            var y = d12Repository.Add(new DetailDrawingDto() { Name = "Форпик", Designation = "АБВ.001.002",
                Format = "A4", SpecificationId = катерId});

            DetailDrawingRepository d13Repository = new DetailDrawingRepository(dataContext);
            var u = d13Repository.Add(new DetailDrawingDto() { Name = "Штурвал", Designation = "АБВ.001.003", 
                Format = "A4", SpecificationId = катерId});

            DetailDrawingRepository d21Repository = new DetailDrawingRepository(dataContext);
            var i = d21Repository.Add(new DetailDrawingDto() { Name = "Капот", Designation = "АБВ.002.001", 
                Format = "A3", SpecificationId = машинаId});

            DetailDrawingRepository d22Repository = new DetailDrawingRepository(dataContext);
            var o = d22Repository.Add(new DetailDrawingDto() { Name = "Дверь", Designation = "АБВ.002.002",
                Format = "A4", SpecificationId = машинаId});

            DetailDrawingRepository d23Repository = new DetailDrawingRepository(dataContext);
            var p = d23Repository.Add(new DetailDrawingDto() { Name = "Подвеска", Designation = "АБВ.002.003",
                Format = "A3", SpecificationId = машинаId});

            DetailDrawingRepository d24Repository = new DetailDrawingRepository(dataContext);
            var a = d24Repository.Add(new DetailDrawingDto() { Name = "Коробка", Designation = "АБВ.002.004",
                Format = "A2", SpecificationId = машинаId});

            DetailDrawingRepository d25Repository = new DetailDrawingRepository(dataContext);
            var s = d25Repository.Add(new DetailDrawingDto() { Name = "Руль", Designation = "АБВ.002.005",
                Format = "A4", SpecificationId = машинаId});

            var report1Repository = new ReportRepository(dataContext);
            var result1 = report1Repository.GetAssemblyDrawingsAndDetailDrawingsBySpecificationId(1);

            result1.AssemblyDrawings.ForEach(drawing => Console.Write (drawing.Name + " "));
            Console.WriteLine($"Результат");
            Console.WriteLine($"Найдено сборочных чертежей {result1.AssemblyDrawings.Count}");
            Console.WriteLine($"Найдено чертежей деталей {result1.DetailDrawings.Count}");

            var report2Repository = new ReportRepository(dataContext);
            var result2 = report2Repository.GetAssemblyDrawingsAndDetailDrawingsBySpecificationId(2);

            Console.WriteLine(result2);
            Console.WriteLine($"Результат");
            Console.WriteLine($"Найдено сборочных чертежей {result2.AssemblyDrawings.Count}");
            Console.WriteLine($"Найдено чертежей деталей {result2.DetailDrawings.Count}");
            Console.ReadLine();

            //var q1 = s1Repository.GetAll();

            //dataContext.SaveChanges();
        }
    }
}