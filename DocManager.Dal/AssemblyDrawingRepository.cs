using DocManager.Core;
using DocManager.Core.Dtos;
using DocManager.Core.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Dal
{
    public class AssemblyDrawingRepository : IAssemblyDrawingRepository
    {
        private DataContext _context;

        public AssemblyDrawingRepository (DataContext context)
        {
            _context = context;
        }

        public int Add(AssemblyDrawingDto assemblyDrawing)
        {
            if (assemblyDrawing == null)
            {
                throw new ArgumentNullException("assemblyDrawing");
            }
            else if (assemblyDrawing.Name == null || assemblyDrawing.Name.Trim().Length==0)
            {
                throw new ArgumentException("Ошибка! Нет наименования");
            }

            _context.AssemblyDrawing.Add(assemblyDrawing);
            _context.SaveChanges();

            return assemblyDrawing.Id;
        }
        public List<AssemblyDrawingDto> GetAll()
        {
            var result = _context.AssemblyDrawing.ToList();
            return result;
        }

        public AssemblyDrawingDto GetById(int id)
        {
            var result = _context.AssemblyDrawing.FirstOrDefault (a => a.Id == id);

            if (result == null)
            {
                throw new ArgumentException("Сборочного чертежа с таким Id нет!");
            }

            return result;
        }
        public void DeleteById(int id)
        {
            var crnt = GetById(id);
            _context.AssemblyDrawing.Remove(crnt);

            _context.SaveChanges();

        }
        public void Update(AssemblyDrawingDto assemblyDrawing)
        {
            var crnt = GetById(assemblyDrawing.Id);
            crnt.Name = assemblyDrawing.Name;
            crnt.Designation = assemblyDrawing.Designation;
            crnt.Format = assemblyDrawing.Format;

            _context.SaveChanges();

            //_context.AssemblyDrawing.Update(assemblyDrawing);
        }
    }
}
