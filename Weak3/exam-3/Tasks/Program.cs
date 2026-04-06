// Task1

// Дар лист мо метавонем листе ки андозаашро за ранее намедонем истифода барем ва Дар
// Дисл боз методхои тайёр ба мисли добавить кардан удалить кардан ва гайрахоро дорад ва дар Массив бошад 
// дарозиашро ки например чанд корбар хаст донем ва дар мобайни кор мо корбар дохил карда наметавонем.
// Хубии лист дар он аст ки Дист динамический мебошад дарозиаш автоматики иваз мешавад.


// Task2

// Инхеритенс ин ях шохаи ОПП буда барои наследования хизмат мерасонад ва
// дар классхои дигар мо ба воситаи keyword base ба класси модар переменохоамонро 
// равон мекунем ва барои мо барои такрор нанавиштани код хизмат мекунад.
// Яъне дар инчо DRY амали мегардад.
// Например дар класи очаги ба мисли animal месозем ва дар он мо ба классхои духтари агар ному хосият ва феълхои якхело дошта бошанд
// дар классхои духтари ба воситаи (:) наследовать мекунем.


// Task3

// Полимарфизм ин як шохаи ОПП буда как наследования истифида бурда мешавад вале каме тарзи кор книш
// дигарай вакте ки мо например дар клааси очагиаш метод сохтем например animal
// метод voice месозем дар хайвон овоз даркор нест чунки
// хар хайвон хар хел овоз мебарорад барои хами keyword virtual ро 
// истифода бурда дар классхои духтари методамонро ба воситаи override алиш мекунем.

// Task4

// Абстрактний класс ин классе мебошад ки дар он мо вакте ки класс модариашро abstract
// гузоштем мо бояд хатман бояд дар классхои духтарии он override кунем чунки класси асоси яъне модариаш Тана надоранд
// ва дар классхои духтариашон мо бояд танахояшонро созем чунки кодамон хато медихад ва вакте ки мо дар класси духтариаш overide нагузоштем
// C# мачбур мекунад ки онро override кунем.Абстрактный класс бе базовой класс истифода бурда намешавад
// Абстрактный класс аз дигар клаассхо бо:
// астрактный класс шида метавонад дигар классхо ин хусусиятро надоранд
// ва методхои абстраки дорад ки чунин хосиятро низ хам надоранд.



// List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1, 1};
// Console.WriteLine($"Maxsimum raqam: {list.Max()}");
        
// List<int> dublicat = list.Distinct().ToList(); 
// Console.WriteLine(string.Join(",", dublicat));

// list.Sort();
// Console.WriteLine(string.Join(",", list));

// List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
// var povozrastaniu = list.OrderBy( x => x);
// Console.WriteLine(string.Join(",", povozrastaniu));

// for (int i = 0; i < list.Count; i++)
// {
//     if (list[i] < 0)
//     {
//         list[i] = 0;
//     }
// }
// Console.WriteLine("Ba 0 ivaz kardem" + string.Join(", ", list));



// using Tasks;

// Student student = new Student("Shahrom", "Dushanbe", "C#", 2007, 1500.0);
// student.GetName();
// student.GetAddress();
// student.GetProgram();
// student.GetYear();
// student.GetFee();

// Console.WriteLine();
// Console.WriteLine("----------------------------");
// Console.WriteLine();

// Staff staff = new Staff("Shahrom", "American", "SoftClub", 1500.0);
// staff.GetName();
// staff.GetAddress();
// staff.Getschool();
// staff.GetPay();




// using Tasks;

// Cat cat = new Cat("Elizabeta");
// cat.Greets();

// Console.WriteLine();
// Console.WriteLine("-----------------");
// Console.WriteLine();

// Dog dog = new Dog("DOG-1");
// dog.Greets();
// dog.Greets(dog);


// Console.WriteLine();
// Console.WriteLine("-----------------");
// Console.WriteLine();

// BigDog bigDog = new BigDog("DOG-2");
// bigDog.Greets();
// bigDog.Greets(dog);
// bigDog.Greets(bigDog); 
