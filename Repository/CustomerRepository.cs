using Pagewith_Ado.net.Models;
using System.Data;
using Microsoft.Data.SqlClient;



namespace Pagewith_Ado.net.Repository
{
    public class CustomerRepository
    {
        private readonly string _conn;

        public CustomerRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public int InsertCustomer(CustomerModel customer)
        {
            using SqlConnection con = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand("sp_InsertCustomer", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", customer.Name);
            cmd.Parameters.AddWithValue("@Mobile", customer.Mobile);
            cmd.Parameters.AddWithValue("@Email", customer.Email);
            cmd.Parameters.AddWithValue("@ProofType", customer.ProofType);
            cmd.Parameters.AddWithValue("@ProofRef", customer.ProofRef);
            cmd.Parameters.AddWithValue("@Address", customer.Address);

            con.Open();
            return cmd.ExecuteNonQuery();
        }

        public CustomerModel GetCustomer(int id)
        {
            CustomerModel c = new CustomerModel();

            using SqlConnection con = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand("sp_GetCustomerById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CustomerId", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                c = new CustomerModel
                {
                    CustomerId = id,
                    Name = dr["Name"] == DBNull.Value ? "" : dr["Name"].ToString(),
                    Mobile = dr["Mobile"] == DBNull.Value ? "" : dr["Mobile"].ToString(),
                    Email = dr["Email"] == DBNull.Value ? "" : dr["Email"].ToString(),
                    ProofType = dr["ProofType"] == DBNull.Value ? "" : dr["ProofType"].ToString(),
                    ProofRef = dr["ProofRef"] == DBNull.Value ? "" : dr["ProofRef"].ToString(),
                    Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString()
                };
            }
            return c;
        }
    }
}
