namespace Domain;

public class Orders
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public int Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}
