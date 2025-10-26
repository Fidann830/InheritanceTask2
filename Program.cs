using InheritanceTask2.Folder;

Dog dog1 = new Dog("Male");
dog1.Name = "Max";
dog1.Age = 4;
dog1.Sound = "Hav-hav";

Dog dog2 = new Dog("Male");
dog2.Name = "Rex";
dog2.Age = 1;
dog2.Sound = "Hav-hav";

Cat cat1 = new Cat("Black");
cat1.Name = "Jenny";
cat1.Age = 5;
cat1.Sound = "Miau-miau";

Cat cat2 = new Cat("Orange");
cat2.Name = "Otto";
cat2.Age = 2;
cat2.Sound = "Miau-miau";

Bird bird1 = new Bird("1,5-2m");
bird1.Name = "Ostrich";
bird1.Age = 3;
bird1.Sound = "Buum-buum";

Bird bird2 = new Bird("15-20sm");
bird2.Name = "Sparrow";
bird2.Age = 2;
bird2.Sound = "Cik-cik";

Animal[] animals = {dog1,dog2,cat1,cat2,bird1,bird2 };

foreach (var animal in animals)
{
    Animal.GetInfo(animal);
    Console.WriteLine();
    
}



