namespace Solid._05_DIP.Good;


var emailService = new EmailService();
var userService = new UserService(emailService);