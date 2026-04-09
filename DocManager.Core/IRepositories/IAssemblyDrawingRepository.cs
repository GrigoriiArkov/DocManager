using DocManager.Core.Dtos;
using Microsoft.EntityFrameworkCore.Update.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Core.IRepositories
{
    public interface IAssemblyDrawingRepository
    {
        public int Add(AssemblyDrawingDto assemblyDrawing);

        public List<AssemblyDrawingDto> GetAll();

        public AssemblyDrawingDto GetById(int id);

        public void DeleteById (int id);

        public void Update(AssemblyDrawingDto assemblyDrawing);
        
    }
}
