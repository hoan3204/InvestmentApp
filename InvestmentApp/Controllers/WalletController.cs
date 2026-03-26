using InvestmentApp.Data;
using InvestmentApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InvestmentApp.Controllers
{
    [Authorize]
    public class WalletController : Controller
    {
        private readonly ApplicationDbContext _context;
        public WalletController(ApplicationDbContext context)
        {
            _context = context;
        }

        //hien thi vi
      
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var wallet = _context.Wallets.FirstOrDefault(w => w.UserId == userId);

            if (wallet == null )
            {
                wallet = new Wallet
                {
                    UserId = userId,
                    Balance = 0
                };
                _context.Wallets.Add(wallet);
                _context.SaveChanges();
            }
            return View(wallet);
        }

        //get deposit

        public IActionResult Deposit()
        {
            return View();
        }

        //Post Deposit
        [HttpPost]
        public IActionResult Deposit(decimal amount)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var wallet = _context.Wallets.FirstOrDefault(w => w.UserId == userId);

            if (wallet != null )
            {
                wallet.Balance += amount;

                //luu transaction
                var trasaction = new Transaction
                {
                    UserId = userId,
                    Amount = amount,
                    Type = "Deposit"
                };

                _context.Transactions.Add(trasaction);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
