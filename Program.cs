using System;
int[] recordBooks = { 1042, 1058, 1071, 1093, 1105 };
int target = 1000;
bool found = false;

foreach (int number in recordBooks)
{
 if (number == target)
 {
 found = true;
 break;
 }
}

Console.WriteLine(found ? "Студент найден" : "Студент не найден");


int variant = 17;
bool isPrime = true;

if (variant <= 1)
{
 Console.WriteLine("Число не простое и не составное");
}
else
{
 for (int divisor = 2; divisor < variant; divisor++)
 {
 if (variant % divisor == 0)
 {
 isPrime = false;
 break;
 }
 }

 Console.WriteLine(isPrime ? "Номер варианта простой" : "Номер варианта составной");
}


int[] pointsPerLab = { 8, -1, 10, 9, -1, 7 };
int sum = 0;
int done = 0;

foreach (int points in pointsPerLab)
{
 if (points < 0)
 {
 continue;
 }

 sum += points;
 done++;
}

Console.WriteLine($"Сумма баллов за сданные работы: {sum}");
Console.WriteLine($"Сдано работ: {done}");


int[] groupIds = { 101, 104, 107, 104, 110 };
bool hasDuplicates = false;

for (int i = 0; i < groupIds.Length && !hasDuplicates; i++)
{
 for (int j = i + 1; j < groupIds.Length; j++)
 {
 if (groupIds[i] == groupIds[j])
 {
 hasDuplicates = true;
 Console.WriteLine($"Совпали номера: {groupIds[i]} и {groupIds[j]}");
 break;
 }
 }
}

Console.WriteLine(hasDuplicates ? "Есть повторяющиеся номера" : "Все номера уникальны");


int days = 5;
int lessonsPerDay = 6;
bool found2 = false;

for (int day = 1; day <= days && !found2; day++)
{
 for (int lesson = 1; lesson <= lessonsPerDay; lesson++)
 {
 bool isFree = (day == 3 && lesson == 4);

 if (isFree)
 {
 Console.WriteLine($"Свободный слот: день {day}, урок {lesson}");
 found2 = true;
 break;
 }
 }
}

if (!found2)
{
 Console.WriteLine("Свободных слотов нет");
}


// Самостоятельная задача А

int[] numbersA = { 7, 15, 3, 22, 9 };
int targetA = 22;
int indexA = -1;
bool foundA = false;

for (int i = 0; i < numbersA.Length; i++)
{
 if (numbersA[i] == targetA)
 {
 foundA = true;
 indexA = i;
 break;
 }
}

if (foundA)
{
 Console.WriteLine($"Индекс числа {targetA}: {indexA}");
}
else
{
 Console.WriteLine("Числа нет в массиве");
}


// Самостоятельная задача Г

int[] numbersG = { 5, 2, 8, 2, 9 };
bool duplicatesG = false;

for (int i = 0; i < numbersG.Length; i++)
{
 for (int j = i + 1; j < numbersG.Length; j++)
 {
 if (numbersG[i] == numbersG[j])
 {
 duplicatesG = true;
 break;
 }
 }
}

Console.WriteLine(duplicatesG ? "Есть повторяющиеся элементы" : "Повторяющихся элементов нет");


// Индивидуальный вариант 1

int[] numbersV1 = { 4, 9, -3, 7, -8 };
int indexNeg = -1;
bool foundNeg = false;

for (int i = 0; i < numbersV1.Length; i++)
{
 if (numbersV1[i] < 0)
 {
 foundNeg = true;
 indexNeg = i;
 break;
 }
}

if (foundNeg)
{
 Console.WriteLine($"Индекс первого отрицательного числа: {indexNeg}");
}
else
{
 Console.WriteLine("Не найдено");
}


// Индивидуальный вариант 2

Console.WriteLine("Вводите числа, для завершения введите 0:");
int a = int.Parse(Console.ReadLine() ?? "");

while (a != 0)
{
 bool prime = true;

 if (a < 2)
 {
 Console.WriteLine($"{a} не простое и не составное");
 }
 else
 {
 for (int d = 2; d < a; d++)
 {
 if (a % d == 0)
 {
 prime = false;
 break;
 }
 }

 if (prime)
 {
 Console.WriteLine($"{a} простое");
 }
 else
 {
 Console.WriteLine($"{a} составное");
 }
 }

 a = int.Parse(Console.ReadLine() ?? "");
}