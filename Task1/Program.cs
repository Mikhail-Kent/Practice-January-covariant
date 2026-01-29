// Задача 1
object[] objects = new string[10];
objects[0] = "Hello";
objects[1] = 42; // Что произойдет здесь?
Console.WriteLine(objects[1]);

// ответ: При попытке присвоить 42 (тип int) элементу массива строк (string[]) возникнет
//  ошибка несоответсвия типов данных и выбрасывает исключение System.ArrayTypeMismatchException
