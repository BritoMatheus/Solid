using Solid.OCP.Good;

var discount = new EletronicsDiscount();
discount.Calculate(price: 1000);


var discount2 = new HealthDiscount();
discount2.Calculate(price: 1000);

