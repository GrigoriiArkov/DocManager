using DocManager.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Core.IRepositories
{
    public interface IReportRepository
    {
        public (List<AssemblyDrawingDto> AssemblyDrawings, List<DetailDrawingDto> DetailDrawings)
            GetAssemblyDrawingsAndDetailDrawingsBySpecificationId (int  SpecificationId);
    }
}
