namespace ShopLite.Services;
public interface IInventoryService
{
    Task<bool> TryDeductAsync(int productId, int? variantId, int quantity); // trừ kho
    Task RollbackAsync(int productId, int? variantId, int quantity);       // hoàn kho khi hủy/refund
}