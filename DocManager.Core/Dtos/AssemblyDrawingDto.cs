using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Core.Dtos
{
    public class AssemblyDrawingDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        //[MaxLength(20)]
        public string? Designation { get; set; }
        public string? Format { get; set; }

        public List<DetailDrawingDto> detailDrawings { get; set; } = new List<DetailDrawingDto>();

        [ForeignKey(nameof(SpecificationId))]
        public SpecificationDto? Specification { get; set; }
        public int SpecificationId { get; set; }
    }
}
