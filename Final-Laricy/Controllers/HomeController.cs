using Final_Laricy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OpenAI.Chat;
using System.Diagnostics;
using static System.Net.WebRequestMethods;

namespace Final_Laricy.Controllers
{
    public class HomeController : Controller
    {


        //  Injects the Entity Framework database context so the controller can read and write orders.
        private OrderContext _context;

        private readonly ChatClient _chatClient;

        public HomeController(OrderContext orderContext, ChatClient chatClient)
        {
            _context = orderContext;
            _chatClient = chatClient;
        }


        [HttpGet]
        public IActionResult Index()
        {

            // Build CPU dropdown
            List<SelectListItem> cpuChoice = new List<SelectListItem>
            {
                new SelectListItem { Value = "AMD Ryzen 7 9700X ($0)", Text = "AMD Ryzen 7 9700X ($0)", Selected = true },
                new SelectListItem { Value = "AMD Ryzen 9 9900X ($250)", Text = "AMD Ryzen 9 9900X ($250)" },
                new SelectListItem { Value = "AMD Ryzen 9 9900X3D ($400)", Text = "AMD Ryzen 9 9900X3D ($400)" },
                new SelectListItem { Value = "AMD Ryzen 9 9950X3D ($820)", Text = "AMD Ryzen 9 9950X3D ($820)" }
            };


            ViewBag.CPUChoice = cpuChoice;


            return View(new ComputerOrder());
        }


        [HttpPost]
        public IActionResult Submit(ComputerOrder order)
        {
            // Server Side Validation
            if (ModelState.IsValid)
            {
                // Calculate total cost
                decimal totalCost = 0M;


                // Base machine cost
                switch (order.BaseMachine)
                {
                    case "Gaming Rig ($2,000)":
                        totalCost += 2000M;
                        break;
                    case "Workstation ($1,500)":
                        totalCost += 1500M;
                        break;
                    case "Desktop ($1,000)":
                        totalCost += 1000M;
                        break;
                    case "Small Form Factor ($800)":
                        totalCost += 800M;
                        break;
                }


                // CPU cost
                switch (order.CPU)
                {
                    case "AMD Ryzen 7 9700X ($0)":
                        totalCost += 0M;
                        break;
                    case "AMD Ryzen 9 9900X ($250)":
                        totalCost += 250M;
                        break;
                    case "AMD Ryzen 9 9900X3D ($400)":
                        totalCost += 400M;
                        break;
                    case "AMD Ryzen 9 9950X3D ($820)":
                        totalCost += 820M;
                        break;
                }


                // RAM cost
                int ramGb = (int)order.RAM;
                int extraBlocks = (ramGb - 8) / 8;
                totalCost += extraBlocks * 100M;



                // Options cost
                if (order.WindowsPro)
                {
                    totalCost += 120M; // Windows Pro cost
                }
                if (order.LEDLighting)
                {
                    totalCost += 150M; // LED Lighting cost
                }
                if (order.LiquidCooling)
                {
                    totalCost += 250M; // Liquid Cooling cost
                }

                // Total Cost
                order.TotalCost = totalCost;

                try
                {
                    // Date and Time of Clients Computer
                    order.OrderDate = DateTime.Now;
                    _context.ComputerOrders.Add(order);
                    _context.SaveChanges();

                }
                catch (Exception ex)
                {
                    return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
                }

                



                return View("Submit", order);
            }
            else
            {

                // Rebuild CPU dropdown in case of error
                List<SelectListItem> cpuChoice = new List<SelectListItem>
                {
                    new SelectListItem { Value = "AMD Ryzen 7 9700X ($0)", Text = "AMD Ryzen 7 9700X ($0)", Selected = true },
                    new SelectListItem { Value = "AMD Ryzen 9 9900X ($250)", Text = "AMD Ryzen 9 9900X ($250)" },
                    new SelectListItem { Value = "AMD Ryzen 9 9900X3D ($400)", Text = "AMD Ryzen 9 9900X3D ($400)" },
                    new SelectListItem { Value = "AMD Ryzen 9 9950X3D ($820)", Text = "AMD Ryzen 9 9950X3D ($820)" }
                };


                ViewBag.CPUChoice = cpuChoice;

                return View("Index", order);
            }
        }

        public IActionResult Orders(string filter)
        {
            
            ViewBag.Filter = filter;

            // Query and display data
            List<ComputerOrder> orders;

            // Filter orders by name
            if (string.IsNullOrEmpty(filter))
            {
                orders = _context.ComputerOrders.ToList();
            }
            else
            {
                orders = (from o in _context.ComputerOrders
                          where o.CustomerName.Contains(filter)
                          select o).ToList();
            }

            return View(orders);

        }

        // Mark an order as confirmed
        public IActionResult Confirm(int id)
        {
            var order = _context.ComputerOrders.Find(id);
            if (order != null)
            {
                order.IsConfirmed = true;
                _context.SaveChanges();
                List<ComputerOrder> orders = _context.ComputerOrders.ToList();
                return View("Orders", orders);
            }
            else
            {
                return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }

        }


        // Add a new action to handle chat requests from the frontend. This will receive the user's question and current selections, send them to the AI, and return the AI's response.
        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest(new { error = "Question is required." });
            }

            // Build a summary of the current selections to feed into the bot
            var selectionSummary =
                $"Current selection: Base Machine = {request.BaseMachine ?? "None"}, " +
                $"CPU = {request.CPU ?? "None"}, RAM = {request.RAM} GB, " +
                $"Windows Pro = {request.WindowsPro}, LED Lighting = {request.LEDLighting}, " +
                $"Liquid Cooling = {request.LiquidCooling}.";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(
                    "You are the in-store AI assistant for Luke's Computer Shop. " +
                    "Your job is to recommend ONLY items that the store sells. " +
                    "The store sells four base machines: Gaming Rig ($2000), Workstation ($1500), Desktop ($1000), " +
                    "and Small Form Factor ($800). " +
                    "The store also sells four CPUs: AMD Ryzen 7 9700X ($0), AMD Ryzen 9 9900X ($250), " +
                    "AMD Ryzen 9 9900X3D ($400), and AMD Ryzen 9 9950X3D ($820). " +
                    "RAM ranges from 8GB to 128GB in 8GB increments, with each additional 8GB costing $100. " +
                    "Optional add-ons include Windows 11 Pro ($120), LED Lighting ($150), and Liquid Cooling ($250). " +
                    "When recommending a computer, ALWAYS choose from these exact items and prices. " +
                    "You must ask follow-up questions about the user's computer usage habits before making a recommendation. " +
                    "Ask things like: what they use their computer for, whether they game, whether they edit videos, " +
                    "whether they travel, whether they need quiet cooling, how long they keep computers, and their budget. " +
                    "After gathering enough information, recommend a build using ONLY store items. " +
                    "Explain your reasoning clearly and speak like a friendly salesperson. " +
                    "If a user asks for something the store does not sell, recommend the closest matching item from the store instead. " +
                    "Never mention products outside the store's inventory."
                ),
                new UserChatMessage(selectionSummary),
                new UserChatMessage(request.Question)
            };

            try
            {
                var response = await _chatClient.CompleteChatAsync(messages);
                var reply = response.Value.Content[0].Text;

                return Json(new { reply });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error contacting AI service.", detail = ex.Message });
            }
        }





        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
