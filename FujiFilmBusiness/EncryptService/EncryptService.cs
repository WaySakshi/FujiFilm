using ExcelDataReader;
using FujiFilmData.EncryptRepository;
using FujiFilmData.EntityModel;
using FujiFilmModel.EncryptModel;
using FujiFilmUtility.CustomEnums;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace FujiFilmBusiness.EncryptService
{
    public class EncryptService : IEncryptService
    {
        private readonly IEncryptRepository _repository;

        public EncryptService(IEncryptRepository repository)
        {
            _repository = repository;
        }
        public async Task<(bool IsSuccess, string Result, string ErrorMessage)> EncryptAsync(EncryptViewModel model)
        {
            // 1️⃣ Validate all input fields before encryption
            if (string.IsNullOrWhiteSpace(model.Param1) || model.Param1.Length != 3)
                return (false, null, "Param1 must be exactly 3 characters.");

            if (string.IsNullOrWhiteSpace(model.Param2) || model.Param2.Length != 1)
                return (false, null, "Param2 must be exactly 1 character.");

            if (string.IsNullOrWhiteSpace(model.Param3) || model.Param3.Length != 1)
                return (false, null, "Param3 must be exactly 1 character.");

            if (string.IsNullOrWhiteSpace(model.Param4) || model.Param4.Length != 8)
                return (false, null, "Param4 must be exactly 8 characters.");

            if (string.IsNullOrWhiteSpace(model.Param5) || model.Param5.Length != 6)
                return (false, null, "Param5 must be exactly 6 characters.");

            try
            {
                string result = DIAENC(model.Param1, model.Param2, model.Param3, model.Param4, model.Param5)
                .Replace("\0", "").Replace("\r", "").Replace("\n", "").Trim();

                if (string.IsNullOrWhiteSpace(result))
                {
                    return (false, null, $"Invalid barcode generated: '{result}'");
                }

                // 4️⃣ Save to database
                var entity = new Encrypt
                {
                    Param1 = model.Param1,
                    Param2 = model.Param2,
                    Param3 = model.Param3,
                    Param4 = model.Param4,
                    Param5 = model.Param5,
                    Result = result,
                    CreatedDate = DateTime.Now
                };

                await _repository.AddAsync(entity);

                return (true, result, "Barcode generated and saved successfully!");
            }
            catch (FileNotFoundException ex)
            {
                return (false, null, $"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, null, $"Unexpected error: {ex.Message}");
            }
        }

        public async Task<(List<EncryptViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            (List<Encrypt> data, int TotalCount) entities = await _repository.GetAllAsync(filters);

            List<EncryptViewModel> result = new List<EncryptViewModel>();

            result = entities.data.Select(e => new EncryptViewModel
            {
                Id = e.Id,
                Param1 = e.Param1,
                Param2 = e.Param2,
                Param3 = e.Param3,
                Param4 = e.Param4,
                Param5 = e.Param5,
                Result = e.Result,
                CreatedDate = e.CreatedDate,
                IsPrinted = e.IsPrinted
            }).ToList();
            return (result, entities.TotalCount);
        }

        // ================= Encryption Method =================
        public static string DIAENC(string param1, string param2, string param3, string param4, string param5)
        {
            string barcodeValue = String.Empty;
            //string exePath = Path.Combine(AppContext.BaseDirectory, "BcrEncryptFUJI.exe");

            string projectRoot = Directory.GetCurrentDirectory();
            if (projectRoot.Contains("FujiFilm\\FujiFilm"))
            {
                projectRoot = Directory.GetParent(projectRoot).ToString();
            }
            string exePath = Path.Combine(projectRoot, "FujiFilmUtility", "BcrEncrypt", "BcrEncryptFUJI.exe");

            //string exePath = Path.Combine(AppContext.BaseDirectory, "BcrEncryptFUJI.exe");

            if (!System.IO.File.Exists(exePath))
                throw new FileNotFoundException($"Cannot find the executable at {exePath}");

            string arguments = $"{param1} {param2} {param3} {param4} {param5}";

            var psi = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = arguments,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            };

            var output = new StringBuilder();
            using (var process = new Process())
            {
                process.StartInfo = psi;
                process.Start();

                while (!process.StandardOutput.EndOfStream)
                {
                    string line = process.StandardOutput.ReadLine();
                    if (!string.IsNullOrEmpty(line))
                        output.AppendLine(line);
                }

                process.WaitForExit();
            }
            barcodeValue = output.ToString();
            if (!string.IsNullOrEmpty(barcodeValue))
            {
                barcodeValue = RemoveSpecialCharacters(barcodeValue);
            }
            return barcodeValue;
        }

        private static string RemoveSpecialCharacters(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Keep only letters and digits (remove everything else)
            return Regex.Replace(input, @"[^a-zA-Z0-9]", "");
        }

        public async Task<bool> PrintBarcode(List<EncryptViewModel> data)
        {
            bool isUpdate = false;
            try
            {
                isUpdate = await _repository.PrintBarcode(data);
            }
            catch (Exception)
            {

                throw;
            }
            return isUpdate;
        }

        //================Reprintbarcode=========================
        public async Task<List<EncryptViewModel>> GetAllReprintAsync()
        {
            var entities = await _repository.GetAllReprintAsync();
            return entities.Select(e => new EncryptViewModel
            {
                Id = e.Id,
                Param1 = e.Param1,
                Param2 = e.Param2,
                Param3 = e.Param3,
                Param4 = e.Param4,
                Param5 = e.Param5,
                Result = e.Result,
                CreatedDate = e.CreatedDate,
                IsPrinted = e.IsPrinted
            }).ToList();
        }


        //===== Import excel =====================
        public async Task<bool> ImportExcelAsync(IFormFile file)
        {
            // ✅ Process Excel
            List<Encrypt> items = new List<Encrypt>();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using (var stream = file.OpenReadStream())
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    if (!reader.Read())
                        throw new Exception("Excel file is empty.");

                    // ✅ Validate header
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var expectedHeader = Enum.GetNames(typeof(Enums.EncryptExcelMapping))[i];
                        var actualHeader = reader.GetValue(i)?.ToString();
                        if (!string.Equals(expectedHeader, actualHeader, StringComparison.OrdinalIgnoreCase))
                            throw new Exception($"Invalid header at column {i + 1}. Expected '{expectedHeader}', got '{actualHeader}'.");
                    }

                    while (reader.Read())
                    {
                        if (reader.GetValue(0) == null) continue;

                        string result = DIAENC(
                            reader.GetValue(0)?.ToString(),
                            reader.GetValue(1)?.ToString(),
                            reader.GetValue(2)?.ToString(),
                            reader.GetValue(3)?.ToString(),
                            reader.GetValue(4)?.ToString()
                        );

                        items.Add(new Encrypt
                        {
                            Param1 = reader.GetValue(0)?.ToString(),
                            Param2 = reader.GetValue(1)?.ToString(),
                            Param3 = reader.GetValue(2)?.ToString(),
                            Param4 = reader.GetValue(3)?.ToString(),
                            Param5 = reader.GetValue(4)?.ToString(),
                            Result = result,
                            IsPrinted = false
                        });
                    }
                }
            }
            return await _repository.SaveEncryptDataAsync(items);
        }

        
    }
}
