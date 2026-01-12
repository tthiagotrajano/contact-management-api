using ContactManagement.Interfaces;
using ContactManagement.Model;
using ContactManagement.ViewModel;
using Dapper;
using Npgsql;

namespace ContactManagement.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly string _connectionString;

        public ContactRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private NpgsqlConnection GetConnection() => new(_connectionString);

        public ContactViewModel Insert(Contact contact)
        {
            using var conn = GetConnection();
            var insertedContact = conn.QuerySingle<Contact>(
                @"INSERT INTO contacts (name, email, phone, user_id)
                  VALUES (@Name, @Email, @Phone, @UserId)
                  RETURNING *;",
                contact);

            return new ContactViewModel
            {
                Id = insertedContact.Id,
                Name = insertedContact.Name,
                Email = insertedContact.Email,
                Phone = insertedContact.Phone
            };
        }

        public ContactViewModel Update(Contact contact)
        {
            using var conn = GetConnection();

            var updatedContact = conn.QuerySingle<Contact>(
                @"UPDATE contacts
                  SET name = @Name,
                      email = @Email,
                      phone = @Phone
                  WHERE id = @Id
                  RETURNING *;",
                contact);

            return new ContactViewModel
            {
                Id = updatedContact.Id,
                Name = updatedContact.Name,
                Email = updatedContact.Email,
                Phone = updatedContact.Phone
            };
        }

        public void Delete(long id)
        {
            using var conn = GetConnection();
            conn.Execute("DELETE FROM contacts WHERE id = @Id", new { Id = id });
        }

        public Contact? GetById(long id, long userId)
        {
            using var conn = GetConnection();
            var sql = @"
                        SELECT 
                            id,
                            name,
                            email,
                            phone,
                            user_id AS UserId,
                            create_date AS CreateDate,
                            update_date AS UpdateDate
                        FROM contacts
                        WHERE id = @Id AND user_id = @UserId";

            return conn.QueryFirstOrDefault<Contact>(sql, new { Id = id, UserId = userId });
        }


        public List<Contact> GetAllByUser(long userId)
        {
            using var conn = GetConnection();
            var sql = @"
                        SELECT 
                            id,
                            name,
                            email,
                            phone,
                            user_id AS UserId,
                            create_date AS CreateDate,
                            update_date AS UpdateDate
                        FROM contacts
                        WHERE user_id = @UserId";

            return conn.Query<Contact>(sql, new { UserId = userId }).ToList();
        }

        public bool ExistsPhoneForUser(string phone, long userId)
        {
            using var conn = GetConnection();
            var count = conn.ExecuteScalar<int>(
                "SELECT COUNT(1) FROM contacts WHERE user_id = @UserId AND phone = @Phone",
                new { UserId = userId, Phone = phone });
            return count > 0;
        }
    }
}
