using Library.Domain.Inventory;

namespace Library.Application.Inventory;

public sealed record BookCopyDto(Guid Id, Guid BookId, string InventoryCode, BookCopyStatus Status);
