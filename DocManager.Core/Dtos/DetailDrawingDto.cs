using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Core.Dtos
{
    public class DetailDrawingDto
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Designation { get; set; }

        public string? Format { get; set; }

        [ForeignKey(nameof(SpecificationId))]

        public int SpecificationId { get; set; }

        public SpecificationDto? specificationDto { get; set; }

        public AssemblyDrawingDto? assemblyDrawingDto { get; set; }
    }
}
