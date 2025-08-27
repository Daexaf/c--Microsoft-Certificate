//Module Add Logic

// Console.WriteLine("a" == "a");
// Console.WriteLine("a" == "A");
// Console.WriteLine(1 == 2);

// string myValue = "a";
// Console.WriteLine(myValue == "a");

// string value1 = " a";
// string value2 = "A ";

// Console.WriteLine(value1.Trim().ToLower() == value2.Trim().ToLower());

// Console.WriteLine("a" != "a");
// Console.WriteLine("a" != "A");
// Console.WriteLine(1 != 2);

// string myValue = "a";
// Console.WriteLine(myValue != "a");

// Console.WriteLine(1 > 2);
// Console.WriteLine(1 < 2);
// Console.WriteLine(1 >= 1);
// Console.WriteLine(1 <= 1);

// string pangram = "The quick brown fox jumps over the lazy dog.";
// Console.WriteLine(pangram.Contains("fox"));
// Console.WriteLine(pangram.Contains("cow"));

// These two lines of code will create the same output

// Console.WriteLine(pangram.Contains("fox") == false);
// Console.WriteLine(!pangram.Contains("fox"));

// Console.WriteLine(!pangram.Contains("fox"));
// Console.WriteLine(!pangram.Contains("cow"));

// int a = 7;
// int b = 6;
// Console.WriteLine(a != b); // output: True
// string s1 = "Hello";
// string s2 = "Hello";
// Console.WriteLine(s1 != s2); // output: False

// int saleAmount = 1001;
// int discount = saleAmount > 1000 ? 100 : 50;
// Console.WriteLine($"Discount: {discount}");

// Console.WriteLine($"Discount {(saleAmount > 1000 ? 100 : 50)}");

// Random coin = new Random();
// int flip = coin.Next(0, 2);
// Console.WriteLine((flip == 0) ? "heads" : "tails");
// Console.WriteLine((coin.Next(0,2) == 0) ? "heads" : "tails");

// string permission = "Janitor";
// int level = 100;

// if(permission.Contains("Admin")){
//     if(level > 55){
//         Console.WriteLine("Welcome, Super Admin User.");
//     }else if(level <= 55){
//         Console.WriteLine("Welcome, Admin User.");
//     }
// }else if(permission.Contains("Manager")){
//     if(level >= 20 ){
//         Console.WriteLine("Contact an Admin for Access.");
//     }else if(level < 20){
//         Console.WriteLine("You do not have sufficient privileges.");
//     }
// }else{
//     Console.WriteLine("You do not have sufficient privileges.");
// }

// for(int i = 0; i < 10; i++){
//     Console.WriteLine(i);
//     if(i == 6) break;
// }

// string[] names = {"Alex", "Eddie", "David", "Michael"};
// for(int i = names.Length -1; i>=0; i--){
//     Console.WriteLine(names[i]);
// }

// for(int i = 1; i <= 100; i++){
//     if(i%3 == 0 && i%5 == 0){
//         Console.WriteLine(i + " - Fizz Buzz");
//     }
//     else if(i%3 == 0){
//         Console.WriteLine(i + " - Fizz");
//     }
//     else if(i%5 == 0){
//         Console.WriteLine(i + " - Buzz");
//     }
//     else{
//         Console.WriteLine(i);
//     }
// }

// Random random = new Random();
// int current = 0;

// do{
//     current = random.Next(1, 11);
//     Console.WriteLine(current);
// }while( current != 7);

// Random random = new Random();
// int current = random.Next(1, 11);

// while (current >= 3){
//     Console.WriteLine(current);
//     current = random.Next(1, 11);
// }
// Console.WriteLine($"Last number: {current}");

// Random random = new Random();
// int HeroHealth = 10;
// int MonsterHealth = 10;
// do{
//     int heroAttack = random.Next(1,10);
//     MonsterHealth -= heroAttack;
//     Console.WriteLine("Monster was damaged and lost " + heroAttack + " health and now has " + MonsterHealth + " Health");

//     if(MonsterHealth <= 0){
//         break;
//     }

//     int monsterAttack = random.Next(1,10);
//     HeroHealth -= monsterAttack;
//     Console.WriteLine("Hero was damaged and lost " + monsterAttack + " health and now has " + HeroHealth + " Health");

//     if(HeroHealth <= 0){
//         break;
//     }
    
// }
// while(HeroHealth >0 && MonsterHealth >0);
//     if(HeroHealth > 0 && MonsterHealth == 0){
//         Console.WriteLine("Hero Wins!");
//     }else if(HeroHealth == 0 && MonsterHealth > 0){
//         Console.WriteLine("Monster Wins!");
//     }else{
//         Console.WriteLine("Both Dies");
//     }