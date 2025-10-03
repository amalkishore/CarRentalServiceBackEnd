using CarRentalApi.Models;
using Microsoft.Data.SqlClient;

namespace CarRentalApi.Data
{
    public class VehicleRepository
    {
        private readonly string _conn;

        public VehicleRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public List<VehicleDto> GetVehiclesByType(string type)
        {
            var list = new List<VehicleDto>();
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("SELECT VehicleID, VehicleName FROM TBL_VEHICLELIST WHERE VehicleType = @t", con);
            cmd.Parameters.AddWithValue("@t", type);
            con.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new VehicleDto
                {
                    VehicleID = (int)rdr["VehicleID"],
                    VehicleName = rdr["VehicleName"].ToString()
                });
            }
            return list;
        }

        public List<VehicleFullDto> GetAllVehicles()
        {
            var list = new List<VehicleFullDto>();
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("SELECT VehicleID, VehicleName, RentPerDay FROM TBL_VEHICLELIST", con);
            con.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new VehicleFullDto
                {
                    VehicleID = (int)rdr["VehicleID"],
                    VehicleName = rdr["VehicleName"].ToString(),
                    RentPerDay = (decimal)rdr["RentPerDay"]
                });
            }
            return list;
        }

        public decimal GetRentPerDay(int vehicleId)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("SELECT RentPerDay FROM TBL_VEHICLELIST WHERE VehicleID = @id", con);
            cmd.Parameters.AddWithValue("@id", vehicleId);
            con.Open();
            var val = cmd.ExecuteScalar();
            return val == null ? 0 : (decimal)val;
        }

        public int InsertVehicleInfo(int vehicleId, int numberOfVehicles)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(
                "INSERT INTO TBL_VEHICLE_INFO (VehicleID, NumberOfVehicles) VALUES (@vid, @num); SELECT SCOPE_IDENTITY();",
                con
            );
            cmd.Parameters.AddWithValue("@vid", vehicleId);
            cmd.Parameters.AddWithValue("@num", numberOfVehicles);
            con.Open();
            var inserted = cmd.ExecuteScalar();
            return Convert.ToInt32(inserted);
        }
    }
}
