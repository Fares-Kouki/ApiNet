using Library.Domain.Common;
using Library.Domain.Books;

namespace Library.Domain.Inventory;

public sealed class BookCopy : AuditableEntity<Guid>
{
    private BookCopy() : base(Guid.Empty) { }

    public BookCopy(Guid id, BookId bookId, string inventoryCode) : base(id)
    {
        BookId = bookId;
        InventoryCode = inventoryCode;
        Status = BookCopyStatus.Available;
    }

    public BookId BookId { get; private set; }
    public string InventoryCode { get; private set; } = default!;
    public BookCopyStatus Status { get; private set; }

    public void MarkOnLoan()
    {
        if (Status != BookCopyStatus.Available)
            throw new InvalidOperationException($"Copy is not available (status={Status}).");
        Status = BookCopyStatus.OnLoan;
        Touch();
    }

    public void MarkReturned()
    {
        if (Status != BookCopyStatus.OnLoan)
            throw new InvalidOperationException($"Copy is not on loan (status={Status}).");
        Status = BookCopyStatus.Available;
        Touch();
    }

    public void MarkLost()
    {
        if (Status == BookCopyStatus.Removed)
            throw new InvalidOperationException("Removed copy cannot be marked lost.");
        Status = BookCopyStatus.Lost;
        Touch();
    }

    public void RemoveFromInventory()
    {
        Status = BookCopyStatus.Removed;
        Touch();
    }
}
