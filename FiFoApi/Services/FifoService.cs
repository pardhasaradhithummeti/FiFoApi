using FiFoApi.Models;

namespace FiFoApi.Services
{
    public class FifoService
    {
        public Dictionary<string, decimal> CalculateProfitLoss(List<TransactionDto> transactions)
        {
            var pnlByProduct = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            var inventory = new Dictionary<string, Queue<TransactionDto>>(StringComparer.OrdinalIgnoreCase);

            foreach (var txn in transactions.OrderBy(t => t.Date))
            {
                if (!inventory.ContainsKey(txn.Product))
                {
                    inventory[txn.Product] = new Queue<TransactionDto>();

                }

                if (!pnlByProduct.ContainsKey(txn.Product))
                {
                    pnlByProduct[txn.Product] = 0;
                }

                if (txn.TxnType == TxnType.Buy)

                {
                    inventory[txn.Product].Enqueue(new TransactionDto
                    {
                        Date = txn.Date,
                        Product = txn.Product,
                        TxnType = txn.TxnType,
                        Quantity = txn.Quantity,
                        PricePerUnit = txn.PricePerUnit
                    });
                }
                else if (txn.TxnType == TxnType.Sell)

                {
                    int remaining = txn.Quantity;

                    while (remaining > 0 && inventory[txn.Product].Count > 0)
                    {
                        var buyBatch = inventory[txn.Product].Peek();

                        int qtyToMatch = Math.Min(remaining, buyBatch.Quantity);

                        decimal profitLoss = qtyToMatch * (txn.PricePerUnit - buyBatch.PricePerUnit);
                        pnlByProduct[txn.Product] += profitLoss;

                        buyBatch.Quantity -= qtyToMatch;
                        remaining -= qtyToMatch;

                        if (buyBatch.Quantity == 0)
                        {
                            inventory[txn.Product].Dequeue();
                        }
                    }
                }

            }
            return pnlByProduct;

        }
    }
}