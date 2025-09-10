using FiFoApi.Models;
using FiFoApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FifoPlApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FifoPlController : ControllerBase
    {
        private readonly FifoDbContext _context;
        private readonly FifoService _fifoPlService;

        public FifoPlController(FifoDbContext context, FifoService fifoPlService)
        {
            _context = context;
            _fifoPlService = fifoPlService;
        }
        //get all transactions
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Transactions.ToList());
        }

        [HttpPost]
        public IActionResult Add(TransactionDto transaction)
        {
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetAll), new { id = transaction.Id }, transaction);
        }

        // ✅ Calculate using Service
        [HttpGet("calculate")]
        public IActionResult Calculate()
        {
            var transactions = _context.Transactions.ToList();
            var result = _fifoPlService.CalculateProfitLoss(transactions);
            return Ok(result); // returns product-wise P&L
        }

        // Add this to your FifoPlController.cs
        [HttpGet("dashboard-summary")]
        public IActionResult GetDashboardSummary()
        {
            var transactions = _context.Transactions.ToList();
            var pnlByProduct = _fifoPlService.CalculateProfitLoss(transactions);

            var summary = new DashboardSummaryDto
            {
                TotalPnl = pnlByProduct.Values.Sum(),
                TotalTransactions = transactions.Count,
                TotalProducts = pnlByProduct.Keys.Count,
                ProfitableProducts = pnlByProduct.Values.Count(pnl => pnl > 0),
                PnlByProduct = pnlByProduct
            };

            return Ok(summary);
        }



    }
}