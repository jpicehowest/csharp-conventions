using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

/// <summary>
/// Demonstrates C# coding conventions with a complete example
/// This file showcases best practices for naming, formatting, and code organization
/// </summary>
namespace CodingConventionsDemo
{
    // ============================================================================
    // INTERFACES - Use PascalCase with 'I' prefix
    // ============================================================================

    /// <summary>
    /// Interface for payment processing operations
    /// </summary>
    public interface IPaymentProcessor
    {
        decimal ProcessPayment(decimal amount, string currency);
        bool ValidatePaymentMethod(string paymentMethod);
    }

    /// <summary>
    /// Interface for logging operations
    /// </summary>
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message, Exception exception);
    }

    // ============================================================================
    // ENUMS - Use PascalCase for enum name and values
    // ============================================================================

    /// <summary>
    /// Customer membership levels
    /// </summary>
    public enum MembershipLevel
    {
        Bronze,
        Silver,
        Gold,
        Platinum
    }

    /// <summary>
    /// Order status enumeration
    /// </summary>
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }

    // ============================================================================
    // CLASSES - Use PascalCase for class names
    // ============================================================================

    /// <summary>
    /// Represents a customer in the system
    /// </summary>
    public class Customer
    {
        // ========================================================================
        // CONSTANTS - Use PascalCase
        // ========================================================================
        
        public const int MaxOrdersPerDay = 10;
        public const decimal DefaultDiscountRate = 0.05m;

        // ========================================================================
        // PRIVATE FIELDS - Use camelCase with underscore prefix
        // ========================================================================
        
        private string _firstName;
        private string _lastName;
        private string _email;
        private DateTime registrationDate;
        private MembershipLevel _membershipLevel;
        private List<Order> _orders;

        // ========================================================================
        // PROPERTIES - Use PascalCase
        // ========================================================================

        /// <summary>
        /// Gets or sets the customer's first name
        /// </summary>
        public string FirstName
        {
            get {
                return _firstName;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("First name cannot be empty");
                }
                _firstName = value;
            }
        }

        /// <summary>
        /// Gets or sets the customer's last name
        /// </summary>
        public string LastName
        {
            get => _lastName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Last name cannot be empty");
                }
                _lastName = value;
            }
        }

        /// <summary>
        /// Gets or sets the customer's email address
        /// </summary>
        public string Email
        {
            get => _email;
            set
            {
                if (!IsValidEmail(value))
                {
                    throw new ArgumentException("Invalid email format");
                }
                _email = value;
            }
        }

        /// <summary>
        /// Gets the customer's registration date
        /// </summary>
        public DateTime RegistrationDate
        {
            get
            {
                return registrationDate;
            }
        }

        /// <summary>
        /// Gets or sets the customer's membership level
        /// </summary>
        public MembershipLevel MembershipLevel
        {
            get => _membershipLevel;
            set => _membershipLevel = value;
        }

        /// <summary>
        /// Gets the full name of the customer
        /// Expression-bodied property
        /// </summary>
        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }

        /// <summary>
        /// Gets the number of years since registration
        /// </summary>
        public int YearsSinceRegistration => DateTime.Now.Year - registrationDate.Year;

        /// <summary>
        /// Gets whether the customer is a premium member
        /// </summary>
        public bool IsPremiumMember => _membershipLevel == MembershipLevel.Gold || 
                                       _membershipLevel == MembershipLevel.Platinum;

        // ========================================================================
        // CONSTRUCTORS - Use PascalCase, parameters use camelCase
        // ========================================================================

        /// <summary>
        /// Initializes a new instance of the Customer class
        /// </summary>
        /// <param name="firstName">The customer's first name</param>
        /// <param name="lastName">The customer's last name</param>
        /// <param name="email">The customer's email address</param>
        public Customer(string firstName, string lastName, string email)
        {
            _firstName = firstName;
            _lastName = lastName;
            _email = email;
            registrationDate = DateTime.Now;
            _membershipLevel = MembershipLevel.Bronze;
            _orders = new List<Order>();
        }

        /// <summary>
        /// Initializes a new instance with membership level
        /// </summary>
        /// <param name="firstName">The customer's first name</param>
        /// <param name="lastName">The customer's last name</param>
        /// <param name="email">The customer's email address</param>
        /// <param name="membershipLevel">Initial membership level</param>
        public Customer(string firstName, string lastName, string email, MembershipLevel membershipLevel)
            : this(firstName, lastName, email)
        {
            _membershipLevel = membershipLevel;
        }

        // ========================================================================
        // METHODS - Use PascalCase, parameters use camelCase
        // ========================================================================

        /// <summary>
        /// Adds an order to the customer's order history
        /// </summary>
        /// <param name="order">The order to add</param>
        public void AddOrder(Order order)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            if (_orders.Count >= MaxOrdersPerDay)
            {
                throw new InvalidOperationException($"Maximum {MaxOrdersPerDay} orders per day exceeded");
            }

            _orders.Add(order);
        }

        /// <summary>
        /// Calculates the total amount spent by the customer
        /// </summary>
        /// <returns>Total amount spent</returns>
        public decimal GetTotalSpent()
        {
            decimal sum = 0;
            foreach (Order order in _orders)
            {
                sum += order.TotalAmount;
            }
            return sum;
        }

        /// <summary>
        /// Gets all orders with a specific status
        /// </summary>
        /// <param name="status">The order status to filter by</param>
        /// <returns>List of orders with the specified status</returns>
        public List<Order> GetOrdersByStatus(OrderStatus status)
        {
            // Modern LINQ syntax
            return _orders
                .Where(order => order.Status == status)
                .OrderByDescending(order => order.OrderDate)
                .ToList();
        }

        /// <summary>
        /// Calculates the discount rate based on membership level
        /// </summary>
        /// <returns>Discount rate as a decimal</returns>
        public decimal GetDiscountRate()
        {
            // Pattern matching with switch expression (modern C#)
            return _membershipLevel switch
            {
                MembershipLevel.Bronze => 0.05m,
                MembershipLevel.Silver => 0.10m,
                MembershipLevel.Gold => 0.15m,
                MembershipLevel.Platinum => 0.20m,
                _ => 0.00m
            };
        }

        /// <summary>
        /// Generates a customer report
        /// Demonstrates string handling best practices
        /// </summary>
        /// <returns>Formatted customer report</returns>
        public string GenerateReport()
        {
            string report = "";

            report += "=== Customer Report ===" + Environment.NewLine;
            report += "Name: " + FullName + Environment.NewLine;
            report += "Email: " + Email + Environment.NewLine;
            report += "Membership: " + _membershipLevel + Environment.NewLine;
            report += "Member Since: " + registrationDate.ToString("yyyy-MM-dd") + Environment.NewLine;
            report += "Years Active: " + YearsSinceRegistration.ToString() + Environment.NewLine;
            report += "Total Orders: " + _orders.Count.ToString() + Environment.NewLine;
            report += "Total Spent: $" + GetTotalSpent().ToString("N2") + Environment.NewLine;
            report += "Discount Rate: " + GetDiscountRate().ToString("P0") + Environment.NewLine;

            return report;
        }

        /// <summary>
        /// Validates email format
        /// Private helper method
        /// </summary>
        /// <param name="email">Email address to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            // Simple email validation (use regex in production)
            return email.Contains("@") && email.Contains(".");
        }

        /// <summary>
        /// Upgrades the customer's membership level
        /// </summary>
        public void UpgradeMembership()
        {
            // Switch statement with braces on new lines
            switch (_membershipLevel)
            {
                case MembershipLevel.Bronze:
                    _membershipLevel = MembershipLevel.Silver;
                    break;
                case MembershipLevel.Silver:
                    _membershipLevel = MembershipLevel.Gold;
                    break;
                case MembershipLevel.Gold:
                    _membershipLevel = MembershipLevel.Platinum;
                    break;
                default:
                    // Already at maximum level
                    break;
            }
        }

        /// <summary>
        /// Returns a string representation of the customer
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"Customer: {FullName} ({Email})";
        }
    }

    // ============================================================================
    // ORDER CLASS
    // ============================================================================

    /// <summary>
    /// Represents an order in the system
    /// </summary>
    public class Order
    {
        private int _orderId;
        private DateTime _orderDate;
        private OrderStatus _status;
        private List<OrderItem> _items;

        /// <summary>
        /// Gets the order ID
        /// </summary>
        public int OrderId => _orderId;

        /// <summary>
        /// Gets the order date
        /// </summary>
        public DateTime OrderDate => _orderDate;

        /// <summary>
        /// Gets or sets the order status
        /// </summary>
        public OrderStatus Status
        {
            get => _status;
            set => _status = value;
        }

        /// <summary>
        /// Gets the total amount for the order
        /// </summary>
        public decimal TotalAmount
        {
            get
            {
                // Calculate total using LINQ
                return _items.Sum(item => item.Quantity * item.UnitPrice);
            }
        }

        /// <summary>
        /// Initializes a new order
        /// </summary>
        /// <param name="orderId">The order ID</param>
        public Order(int orderId)
        {
            _orderId = orderId;
            _orderDate = DateTime.Now;
            _status = OrderStatus.Pending;
            _items = new List<OrderItem>();
        }

        /// <summary>
        /// Adds an item to the order
        /// </summary>
        /// <param name="productName">Name of the product</param>
        /// <param name="quantity">Quantity ordered</param>
        /// <param name="unitPrice">Unit price</param>
        public void AddItem(string productName, int quantity, decimal unitPrice)
        {
            // Input validation with meaningful exceptions
            if (string.IsNullOrWhiteSpace(productName))
            {
                throw new ArgumentException("Product name cannot be empty", nameof(productName));
            }

            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be positive", nameof(quantity));
            }

            if (unitPrice < 0)
            {
                throw new ArgumentException("Unit price cannot be negative", nameof(unitPrice));
            }

            var orderItem = new OrderItem(productName, quantity, unitPrice);
            _items.Add(orderItem);
        }

        /// <summary>
        /// Processes the order and updates status
        /// </summary>
        public void ProcessOrder()
        {
            // Always use braces, even for single statements
            if (_status != OrderStatus.Pending)
            {
                throw new InvalidOperationException("Only pending orders can be processed");
            }

            _status = OrderStatus.Processing;
        }

        /// <summary>
        /// Gets a summary of the order
        /// </summary>
        /// <returns>Order summary string</returns>
        public string GetSummary()
        {
            var summary = new StringBuilder();
            
            summary.AppendLine($"Order #{_orderId}");
            summary.AppendLine($"Date: {_orderDate:yyyy-MM-dd HH:mm}");
            summary.AppendLine($"Status: {_status}");
            summary.AppendLine($"Items: {_items.Count}");
            summary.AppendLine($"Total: ${TotalAmount:N2}");

            return summary.ToString();
        }
    }

    // ============================================================================
    // ORDER ITEM CLASS
    // ============================================================================

    /// <summary>
    /// Represents an item in an order
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Gets the product name
        /// </summary>
        public string ProductName { get; private set; }

        /// <summary>
        /// Gets the quantity
        /// </summary>
        public int Quantity { get; private set; }

        /// <summary>
        /// Gets the unit price
        /// </summary>
        public decimal UnitPrice { get; private set; }

        /// <summary>
        /// Gets the total price for this item
        /// Expression-bodied property
        /// </summary>
        public decimal TotalPrice => Quantity * UnitPrice;

        /// <summary>
        /// Initializes a new order item
        /// </summary>
        /// <param name="productName">Product name</param>
        /// <param name="quantity">Quantity</param>
        /// <param name="unitPrice">Unit price</param>
        public OrderItem(string productName, int quantity, decimal unitPrice)
        {
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }

    // ============================================================================
    // PAYMENT PROCESSOR IMPLEMENTATION
    // ============================================================================

    /// <summary>
    /// Implementation of the payment processor interface
    /// </summary>
    public class CreditCardPaymentProcessor : IPaymentProcessor
    {
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance
        /// </summary>
        /// <param name="logger">Logger instance for logging operations</param>
        public CreditCardPaymentProcessor(ILogger logger)
        {
            // Null-coalescing throw expression (modern C#)
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Processes a payment
        /// </summary>
        /// <param name="amount">Payment amount</param>
        /// <param name="currency">Currency code</param>
        /// <returns>Processed amount</returns>
        public decimal ProcessPayment(decimal amount, string currency)
        {
            try
            {
                // Log the operation
                _logger.LogInfo($"Processing payment of {amount} {currency}");

                // Simulate payment processing
                if (amount <= 0)
                {
                    throw new ArgumentException("Amount must be positive", nameof(amount));
                }

                // Payment logic here
                return amount;
            }
            catch (Exception ex)
            {
                // Catch specific exceptions and log appropriately
                _logger.LogError("Payment processing failed", ex);
                throw;
            }
        }

        /// <summary>
        /// Validates a payment method
        /// </summary>
        /// <param name="paymentMethod">Payment method to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        public bool ValidatePaymentMethod(string paymentMethod)
        {
            if (paymentMethod != null)
            {
                method = paymentMethod;
            }
            else
            {
                method = string.Empty;
            }
            
            return method.Equals("CreditCard", StringComparison.OrdinalIgnoreCase) ||
                   method.Equals("DebitCard", StringComparison.OrdinalIgnoreCase);
        }
    }

    // ============================================================================
    // SIMPLE LOGGER IMPLEMENTATION
    // ============================================================================

    /// <summary>
    /// Simple console logger implementation
    /// </summary>
    public class ConsoleLogger : ILogger
    {
        /// <summary>
        /// Logs an informational message
        /// </summary>
        /// <param name="message">Message to log</param>
        public void LogInfo(string message)
        {
            Console.WriteLine($"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
        }

        /// <summary>
        /// Logs an error message with exception details
        /// </summary>
        /// <param name="message">Error message</param>
        /// <param name="exception">Exception that occurred</param>
        public void LogError(string message, Exception exception)
        {
            Console.WriteLine($"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            
            if (exception != null)
            {
                Console.WriteLine($"Exception: {exception.Message}");
                Console.WriteLine($"Stack Trace: {exception.StackTrace}");
            }
        }
    }

    // ============================================================================
    // PROGRAM CLASS - Entry point
    // ============================================================================

    /// <summary>
    /// Main program class demonstrating all conventions
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main entry point of the application
        /// </summary>
        /// <param name="args">Command line arguments</param>
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Coding Conventions Demo ===\n");

            try
            {
                // Create logger instance
                ILogger logger = new ConsoleLogger();

                // Create customer with proper naming conventions
                var customer = new Customer("John", "Doe", "john.doe@example.com", MembershipLevel.Gold);

                // Display customer information
                Console.WriteLine(customer.GenerateReport());
                Console.WriteLine();

                // Create and process orders
                var order1 = new Order(1001);
                order1.AddItem("Laptop", 1, 999.99m);
                order1.AddItem("Mouse", 2, 29.99m);
                order1.AddItem("Keyboard", 1, 79.99m);

                customer.AddOrder(order1);

                Console.WriteLine(order1.GetSummary());
                Console.WriteLine();

                // Process payment
                var paymentProcessor = new CreditCardPaymentProcessor(logger);
                decimal totalAmount = order1.TotalAmount;
                decimal discountRate = customer.GetDiscountRate();
                decimal discountedAmount = totalAmount * (1 - discountRate);

                Console.WriteLine(string.Format("Original Amount: ${0:N2}", totalAmount));
                Console.WriteLine($"Discount ({discountRate:P0}): -${totalAmount * discountRate:N2}");
                Console.WriteLine("Final Amount: " + discountedAmount.ToString("N2") + "\n");

                paymentProcessor.ProcessPayment(discountedAmount, "USD");

                // Process the order
                order1.ProcessOrder();
                Console.WriteLine($"\nOrder status: {order1.Status}");

                // Demonstrate membership upgrade
                Console.WriteLine($"\nCurrent membership: {customer.MembershipLevel}");
                customer.UpgradeMembership();
                Console.WriteLine($"Upgraded membership: {customer.MembershipLevel}");

                // Demonstrate LINQ usage
                var pendingOrders = customer.GetOrdersByStatus(OrderStatus.Pending);
                var processingOrders = customer.GetOrdersByStatus(OrderStatus.Processing);

                Console.WriteLine($"\nPending orders: {pendingOrders.Count}");
                Console.WriteLine($"Processing orders: {processingOrders.Count}");

                Console.WriteLine("\n=== Demo completed successfully! ===");
            }
            catch (Exception ex)
            {
                // Proper exception handling
                Console.WriteLine($"\nAn error occurred: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
            finally
            {
                // Cleanup or final operations
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
    }
}
