using FujiFilmData.EntityModel;
using FujiFilmModel.EncryptModel;

namespace FujiFilmData.EncryptRepository
{
    public interface IEncryptRepository
    {
        Task<int> AddAsync(Encrypt entity);
        Task<(List<Encrypt>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<bool> PrintBarcode(List<EncryptViewModel> data);

        //============ReprintBarcode==========================
        Task<List<Encrypt>> GetAllReprintAsync();
        //=======Import excel=======
        Task<bool> SaveEncryptDataAsync(List<Encrypt> items);
    }
}
