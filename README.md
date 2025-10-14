# SOLID Principles in C#

This project demonstrates the SOLID principles using C# code examples. SOLID is an acronym for five design principles intended to make software designs more understandable, flexible, and maintainable.

## Principles Overview

1. **Single Responsibility Principle (SRP)**
   - A class should have only one reason to change.
   - Example: `InvoicePrinter` handles printing invoices, while `InvoiceSaver` handles saving invoices.

2. **Open/Closed Principle (OCP)**
   - Software entities should be open for extension, but closed for modification.
   - Example: Payment processing classes implement a `IPaymentProcessor` interface, allowing new payment methods without modifying existing code.

3. **Liskov Substitution Principle (LSP)**
   - Subtypes must be substitutable for their base types.
   - Example: `Rectangle` and `Square` both inherit from `Shape` and can be used interchangeably where `Shape` is expected.

4. **Interface Segregation Principle (ISP)**
   - Clients should not be forced to depend on interfaces they do not use.
   - Example: Separate interfaces for `IPrintable` and `ISavable` instead of a large `IDocument` interface.

5. **Dependency Inversion Principle (DIP)**
   - High-level modules should not depend on low-level modules; both should depend on abstractions.
   - Example: `OrderService` depends on an `IEmailSender` interface, not a concrete email sender class.

## Project Structure

- `SRP/` - Single Responsibility Principle example
- `OCP/` - Open/Closed Principle example
- `LSP/` - Liskov Substitution Principle example
- `ISP/` - Interface Segregation Principle example
- `DIP/` - Dependency Inversion Principle example

## How to Run

1. Open the solution in Visual Studio.
2. Build the solution.
3. Run the examples in each folder to see the SOLID principles in action.

## References

- [SOLID Principles Wikipedia](https://en.wikipedia.org/wiki/SOLID)
- [SOLID Principles in C# - Microsoft Docs](https://learn.microsoft.com/en-us/dotnet/standard/modern-web-apps-azure-architecture/architectural-principles#solid-principles)

---