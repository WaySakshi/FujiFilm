using FujiFilmModel.EncryptModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FujiFilmBusiness.EncryptService
{
    public interface IEncryptService
    {
        Task<(bool IsSuccess, string Result, string ErrorMessage)> EncryptAsync(EncryptViewModel model);
        Task<(List<EncryptViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<bool> PrintBarcode(List<EncryptViewModel> data);

        //GetReprintBarcodeData
        Task<List<EncryptViewModel>> GetAllReprintAsync();

        //========Import excel=====
        Task<bool> ImportExcelAsync(IFormFile file);
    }
}
 