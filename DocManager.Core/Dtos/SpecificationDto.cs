using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Core.Dtos
{
    public class SpecificationDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Designation { get; set; }

        public List<DetailDrawingDto> detailDrawings { get; set; } = new List<DetailDrawingDto>();

        public List<AssemblyDrawingDto> assemblyDrawings { get; set; } = new List<AssemblyDrawingDto>();


        //[ForeignKey(nameof(assemblyDrawingId))]
        //public AssemblyDrawingDto? assemblyDrawing { get; set; }
        //public int assemblyDrawingId { get; set; }
    }
}
