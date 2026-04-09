using DocManager.Core;
using DocManager.Core.Dtos;
using DocManager.Core.IRepositories;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Dal
{
    public class SpecificationRepository : ISpecificationRepository
    {
        private DataContext _context;

        public SpecificationRepository (DataContext context)
        {
            _context = context;
        }
        public int Add(SpecificationDto specification)
        {
            if (specification == null)
            {
                throw new ArgumentNullException("specification");
            }
            else if (specification.Name == null || specification.Name.Trim().Length==0)
            {
                throw new ArgumentException("Ошибка! Нет наименования");
            }

            _context.Specification.Add(specification);
            _context.SaveChanges();

            return specification.Id;
        }

        public List<SpecificationDto> GetAll()
        {
            var result = _context.Specification.ToList();
            return result;
        }

        public SpecificationDto GetById(int id)
        {
            var result = _context.Specification.FirstOrDefault(s => s.Id == id);

            if (result == null)
            {
                throw new ArgumentException("Спецификации таким Id нет!");
            }

            return result;
        }
        public void DeleteById(int id)
        {
            var crnt = GetById(id);
            _context.Specification.Remove(crnt);

            _context.SaveChanges();
        }
        public void Update(SpecificationDto specification)
        {
            var crnt = GetById(specification.Id);
            crnt.Name = specification.Name;
            crnt.Designation = specification.Designation;

            _context.SaveChanges();
        }
    }
}
