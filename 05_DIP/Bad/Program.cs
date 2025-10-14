namespace Solid._05_DIP.Bad;


var emailService = new EmailService();
var userService = new UserService(emailService);