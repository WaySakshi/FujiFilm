using Azure;
using FujiFilmData.Context;
using FujiFilmData.EntityModel;
using FujiFilmData.Filters;
using FujiFilmModel.EncryptModel;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace FujiFilmData.EncryptRepository
{
    public class EncryptRepository : IEncryptRepository
    {
        private readonly ApplicationDbContext _context;

        public EncryptRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(Encrypt entity)
        {
            _context.FF_Encrypt.Add(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<(List<Encrypt>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (page, pageSize) = filters.ExtractPaging();
            var query = _context.FF_Encrypt.AsNoTracking();
            query = query.OrderByDescending(e => e.CreatedDate).ApplyFilters(filters);
            int totalCount = await query.CountAsync();
            var data = await query.ApplyPaging(page, pageSize).ToListAsync();
            return (data, totalCount);

            //return await _context.FF_Encrypt
            //                     .AsNoTracking().ApplyFilters(filters)
            //                     .Where(e => e.IsPrinted == IsReprint)
            //                     .OrderByDescending(e => e.CreatedDate)
            //                     .ToListAsync();
        }
        public async Task<bool> PrintBarcode( List<EncryptViewModel> data)
        {
            bool isUpdate = false;
            try
            {
                var ids = data.Select(d => d.Id).ToList();

                _context.FF_Encrypt
                    .Where(x => ids.Contains(x.Id))
                    .ExecuteUpdate(s => s.SetProperty(p => p.IsPrinted, true));
                isUpdate = true;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isUpdate;
        }

        //=============================Reprintbarcode===============================
        public async Task<List<Encrypt>> GetAllReprintAsync()
        {
            return await _context.FF_Encrypt
                                 .AsNoTracking()
                                 .Where(e => e.IsPrinted == true)
                                 .OrderByDescending(e => e.CreatedDate)
                                 .ToListAsync();
        }

        //========Import excel ======================
        public async Task<bool> SaveEncryptDataAsync(List<Encrypt> items)
        {
            try
            {
                using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
                using (var command = new SqlCommand("dbo.SaveEncryptBarcodeData", connection))
                {
                    // Must specify this so SQL Server knows it's a stored procedure
                    command.CommandType = CommandType.StoredProcedure;

                    // Create DataTable with column definitions EXACTLY matching the TVP type
                    var tvp = new DataTable();
                    tvp.Columns.Add("Param1", typeof(string));
                    tvp.Columns.Add("Param2", typeof(string));
                    tvp.Columns.Add("Param3", typeof(string));
                    tvp.Columns.Add("Param4", typeof(string));
                    tvp.Columns.Add("Param5", typeof(string));
                    tvp.Columns.Add("Result", typeof(string));

                    // Populate DataTable
                    foreach (var item in items)
                    {
                        tvp.Rows.Add(item.Param1, item.Param2, item.Param3, item.Param4, item.Param5, item.Result);
                    }

                    // Add TVP parameter
                    var param = command.Parameters.AddWithValue("@Items", tvp);
                    param.SqlDbType = SqlDbType.Structured;
                    param.TypeName = "dbo.EncryptBarcodeTVP"; // Must match your SQL user-defined table type

                    // Open connection and execute
                    await connection.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }

                return true;
            }
            catch (SqlException sqlEx)
            {
                // Optional: Add logging or custom handling
                throw new Exception($"SQL Error: {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"General Error: {ex.Message}", ex);
            }
        }



    }
}
