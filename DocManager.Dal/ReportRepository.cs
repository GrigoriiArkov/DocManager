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
    public class ReportRepository : IReportRepository
    {
        private DataContext _context;
        private readonly SpecificationRepository _specificationRepository;

        public ReportRepository (DataContext context)
        {
            _context = context;
            _specificationRepository = new SpecificationRepository(_context);
            
        }
        public (List<AssemblyDrawingDto> AssemblyDrawings, List<DetailDrawingDto> DetailDrawings) GetAssemblyDrawingsAndDetailDrawingsBySpecificationId(int SpecificationId)
        {
            var specification = _specificationRepository.GetById(SpecificationId);

            var detailDrawings = _context.DetailDrawing.Where(d => d.SpecificationId == SpecificationId).ToList();
            var assemblyDrawings = _context.AssemblyDrawing.Where(a => a.SpecificationId == SpecificationId).ToList();

            return (assemblyDrawings, detailDrawings);
        }
    }
}
