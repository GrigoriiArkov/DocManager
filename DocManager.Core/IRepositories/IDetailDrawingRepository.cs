using DocManager.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Core.IRepositories
{
    public interface IDetailDrawingRepository
    {
        public int Add(DetailDrawingDto detailDrawing);

        public List<DetailDrawingDto> GetAll();

        public DetailDrawingDto GetById(int id);

        public void DeleteById(int id);

        public void Update(DetailDrawingDto detailDrawing);
    }
}
