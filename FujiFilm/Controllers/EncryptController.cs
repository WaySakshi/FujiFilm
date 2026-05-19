using FujiFilm.Filters;
using FujiFilmBusiness.EncryptService;
using FujiFilmData.EntityModel;
using FujiFilmModel.EncryptModel;
using FujiFilmUtility.BcrPrint;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;


namespace FujiFilm.Controllers
{
    public class EncryptController : Controller
    {
        private readonly IEncryptService _encryptService;


        public EncryptController(IEncryptService encryptService)
        {
            _encryptService = encryptService;
        }
        public IActionResult Index(bool IsReprint)
        {
            ViewBag.IsReprint = IsReprint;
            return View(new EncryptViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> Index(EncryptViewModel model)
        {
            var result = await _encryptService.EncryptAsync(model);

            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return View(model); 
            }

            TempData["SuccessMessage"] = "Barcode generated and saved successfully!";

            ModelState.Clear();

            return View(new EncryptViewModel()); // now inputs will be blank
        }

        // ================= Grid Data =================
        public async Task<IActionResult> GetGridData([DataSourceRequest] DataSourceRequest request, bool IsReprint)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters.Add("IsPrinted", (IsReprint.ToString(), "="));

            (List<EncryptViewModel> data, int TotalCount) response = await _encryptService.GetAllAsync(filters);

            // Create Kendo-compatible result
            var result = new DataSourceResult
            {
                Data = response.data,
                Total = response.TotalCount
            };

            // Return JSON result
            return Json(result);
        }

        public async Task<IActionResult> PrintBarcode(List<EncryptViewModel> data)
        {
            try
            {
                if (data == null || data.Count == 0)
                    return BadRequest("No data received for printing.");

                var reportName = "fujifilm.trdx";
                var printUtility = new PrintUtility();
                var memoryStream = printUtility.PrintBarcode(reportName, data);

                if (memoryStream == null || memoryStream.Length == 0)
                    return BadRequest("PDF generation failed.");

                memoryStream.Position = 0; 
                Response.Headers.Add("Content-Disposition", "inline; filename=BarcodePrint.pdf");
                _encryptService.PrintBarcode(data);
                return File(memoryStream, "application/pdf");
            }   
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //================inport excel=====================
        [HttpPost]
        public async Task<IActionResult> ImportExcel()
        {
            try
            {
                if (Request.Form.Files.Count == 0)
                {
                    return Json(new { success = false, message = "No file uploaded." });
                }

                var file = Request.Form.Files[0];
                bool success = await _encryptService.ImportExcelAsync(file);

                if (success)
                {
                    return Json(new { success = true, message = "Excel imported successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to import Excel file." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }


    }

}
