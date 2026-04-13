using OrderManagement.Domain.Common;

namespace OrderManagement.Domain.Entities;

public class Table : BaseEntity
{
    private Table() { } // Para EF

    public Table(int number, string name)
    {
        Number = number;
        Name = name;
        Status = TableStatus.Available;
    }

    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public TableStatus Status { get; private set; } = TableStatus.Available;

    public void MarkAsOccupied() => Status = TableStatus.Occupied;
    public void MarkAsAvailable() => Status = TableStatus.Available;
}
