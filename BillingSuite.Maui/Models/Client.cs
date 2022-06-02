using SQLite;

namespace BillingSuite.Models;

[Table("clients")]
public class Client : BaseEntity
{
    [Indexed(Name = "idx_clients_fullname", Order = 0)]
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
}
