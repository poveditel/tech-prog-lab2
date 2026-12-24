using Lab2;

var kesha = new Parrot("Kesha", 2);
var zavala = new Turtle("Zavala", 4);
kesha.HappyBirthday();

var jack = new Person("Jack", kesha);
var john = new Person("John");

jack.GetPetInfo();
john.GetPetInfo();

john.SetPet(zavala);
john.GetPetInfo();