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
    public class DetailDrawingRepository : IDetailDrawingRepository
    {
        private DataContext _context;

        public DetailDrawingRepository (DataContext context)
        {  
            _context = context; 
        }
        public int Add(DetailDrawingDto detailDrawing)
        {
            if (detailDrawing == null)
            {
                throw new ArgumentNullException("detailDrawing");
            }
            else if (detailDrawing.Name == null || detailDrawing.Name.Trim().Length == 0)
            {
                throw new ArgumentException("Ошибка! Нет наименования");
            }

            _context.DetailDrawing.Add(detailDrawing);
            _context.SaveChanges();

            return detailDrawing.Id;
        }

       

        public List<DetailDrawingDto> GetAll()
        {
            var result = _context.DetailDrawing.ToList();
            return result;
        }

        public DetailDrawingDto GetById(int id)
        {
            var result = _context.DetailDrawing.FirstOrDefault(d => d.Id == id);

            if (result == null)
            {
                throw new ArgumentException("Чертежа детали с таким Id нет!");
            }

            return result;
        }
        public void DeleteById(int id)
        {
            var crnt = GetById(id);
            _context.DetailDrawing.Remove(crnt);

            _context.SaveChanges();
        }
        public void Update(DetailDrawingDto detailDrawing)
        {
            var crnt = GetById(detailDrawing.Id);
            crnt.Name = detailDrawing.Name;
            crnt.Designation = detailDrawing.Designation;
            crnt.Format = detailDrawing.Format;

            _context.SaveChanges();
        }
    }
}
