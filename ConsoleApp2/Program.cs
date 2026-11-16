//1.E - mail ünvanının yoxlanılması
//İstifadəçidən e-mail ünvanı daxil etməsini istəyin. Ünvanın @ simvolunu ehtiva
//etdiyini və .com ilə bitdiyini yoxlayın.

#region Task1
using System.Reflection.Emit;

{
void CheckEmail()
{
Console.WriteLine("Emailinizi daxil edin : ");
string email = Console.ReadLine();
if (email.Contains('@') && email.EndsWith(".com"))
{
Console.WriteLine("Daxil edilen email dogrudur!");
}
else
{
Console.WriteLine("Daxil edilen email yanlisdir");
}

}

CheckEmail();
}

#endregion
Console.WriteLine("-------------------------------------------------------------");
//2.Cümlədə müəyyən sözün dəyişdirilməsi
//İstifadəçidən cümlə və dəyişdiriləcək söz daxil etməsini istəyin. Həmin sözün bütün
//uyğun hissələrini başqa sözlə əvəz edin.

#region Task2
{
void GiveSentenceAndCheckIt()
{
Console.WriteLine("Cumleni daxil edin : ");
string sentence = Console.ReadLine();
Console.WriteLine("Deyisdirilecek sozu daxil edin : ");
string oldValue = Console.ReadLine();
Console.WriteLine("Hansi sozle deyisdirilecek : ");
string newValue = Console.ReadLine();
if (sentence.Contains(oldValue, StringComparison.OrdinalIgnoreCase))
{
string newSentence = sentence.Replace(oldValue, newValue, StringComparison.OrdinalIgnoreCase);
Console.WriteLine(newSentence);
}
else
{
Console.WriteLine("Bele bir soz yoxdu cumlede");
}
}
GiveSentenceAndCheckIt();
}
#endregion
Console.WriteLine("-------------------------------------------------------------");
//3.İstifadəçi adının yaradılması
//İstifadəçidən ad və soyad daxil etməsini istəyin. Adın ilk 3 hərfini və soyadın ilk 3
//hərfini birləşdirərək kiçik hərflərlə username yaradın. Hər iki hissənin ən azı 3
//simvoldan ibarət olduğunu yoxlayın.
#region Task3
{
void CreateUserName()
{
Console.WriteLine("Adinizi daxil edin : ");
string name = Console.ReadLine();
Console.WriteLine("Soyadinizi daxil edin : ");
string surName = Console.ReadLine();

if (name.Length >= 3 && surName.Length >= 3)
{
string userName = name.Substring(0, 3).ToLower() + surName.Substring(0, 3).ToLower();
Console.WriteLine($"Yeni UserName : {userName}");
}
else Console.WriteLine("Ad ve soyad lazim olandan qisadir.");
}
CreateUserName();
}
#endregion
Console.WriteLine("-------------------------------------------------------------");
//4.Massivdə təkrarlanan ədədləri müəyyən edin
//Tam ədədlərdən ibarət massiv verilir. Massivdə birdən çox rast gəlinən ədədləri
//tapın. Hər təkrarlanan ədəd nəticədə yalnız bir dəfə göstərilməlidir.
// Massiv: { 3, 7, 3, 9, 7, 5, 3 }
#region Task4
{
int[] arr = { 3, 7, 3, 9, 7, 5, 3 };
void RebuildArray(int[] arr)
{
int[] newArr = new int[arr.Length];
int count = 0;
for (int i = 0; i < arr.Length; i++)
{
for (int j = i + 1; j < arr.Length; j++)
{
if (arr[i] == arr[j])
{
if (!Array.Exists(newArr, x => x == arr[i]))
{
newArr[count] = arr[i];
count++;
}

break;
}
}
}
for (int i = 0; i < count; i++)
{
Console.WriteLine(newArr[i]);
}
}
RebuildArray(arr);
}

#endregion
Console.WriteLine("-------------------------------------------------------------");
//5.Massivdə mənfi ədədləri sıfırlayın
//Tam ədədlərdən ibarət massiv verilir. Massivdəki bütün mənfi ədədləri 0 ilə əvəz edin
//və yenilənmiş massivi ekrana çıxarın.
// Massiv: { 5, -3, 8, -1, 12, -7 }
#region Task5
{
int[] array = { 5, -3, 8, -1, 12, -7 };
void ChangedArray(int[] arr)
{
for (int i = 0; i < arr.Length; i++)
{
if (arr[i] < 0)
{
arr[i] = 0;
}
}
Array.ForEach(arr, x =>
{
Console.WriteLine(x);
});
}
ChangedArray(array);
}
#endregion
Console.WriteLine("-------------------------------------------------------------");
//6.Mətnin palindrom olub-olmadığını yoxlayın
//İstifadəçidən bir mətn daxil etməsini istəyin. Mətnin soldan sağa və sağdan sola eyni
//oxunub-oxunmadığını müəyyən edin. Böyük və kiçik hərfləri nəzərə almayın.
// Nümunə: &quot; Level & quot;
#region Task6
{
void Palindrom()
{
Console.WriteLine("Sozu daxil edin : ");
string str = Console.ReadLine();
string reverse = new string(str.Reverse().ToArray());
if (reverse == str)
{
Console.WriteLine("Bu soz Palindromdur.");
}
else Console.WriteLine("Bu soz Palindrom deyil.");

}
Palindrom();
}
#endregion
Console.WriteLine("-------------------------------------------------------------");
//7.İki massivin eyni olub-olmadığını yoxlayın
//İki tam ədəd massivi verilir. Massivlərin element sayını və elementlərin ardıcıllığını
//müqayisə edin.
// Massiv 1: { 2, 4, 6, 8 }
// Massiv 2: { 2, 4, 6, 8 }
#region Task7
{
int[] a = { 1, 2, 3, 4, 5 };
int[] b = { 1, 2, 3, 4, 5 };
void EqualsArray(int[] a, int[] b)
{
bool check = true;
if (a.Length == b.Length)
{
for (int i = 0; i < a.Length; i++)
{
if (a[i] == b[i])
{
check = true;
}
else
{
check = false;
}
}
}
if (check) Console.WriteLine("Arraylar eynidir");
else Console.WriteLine("Arraylar ferqlidir");
}
EqualsArray(a, b);


}
#endregion
Console.WriteLine("-------------------------------------------------------------");
//8.Massivdəki müsbət və mənfi ədədləri ayırın
//Tam ədədlərdən ibarət massiv verilir. Müsbət ədədləri bir massivə, mənfi ədədləri
//başqa massivə yerləşdirin. Sıfır heç birinə daxil edilməməlidir.

// Massiv: { -4, 8, -2, 15, 0, -7, 3 }
#region Task8
{
int[] arr = { -4, 8, -2, 15, 0, -7, 3 };
void SplitTwoArrays(int[] arr)
{

int[] arr1 = Array.FindAll(arr, x => x < 0);
int[] arr2 = Array.FindAll(arr, x => x > 0);
Array.ForEach(arr1, x => Console.WriteLine(x));
Console.WriteLine("------");
Array.ForEach(arr2, x => Console.WriteLine(x));
}
SplitTwoArrays(arr);
}
#endregion
Console.WriteLine("-------------------------------------------------------------");
//9.Massivdə bütün elementlərin şərtə uyğunluğunu yoxlayın
//Tam ədədlərdən ibarət massiv verilir. Bütün elementlərin müsbət olub-olmadığını
//yoxlayın. Əlavə olaraq massivdə ən azı bir cüt ədədin olub-olmadığını müəyyən edin.

// Massiv: { 3, 7, 12, 5, 9 }

#region Task9
{
    int[] arr = { 3, 7, 12, 5, 9 };
            bool check = false;
        void CheckArray(int[] arr)
        {
        bool allPositive = Array.TrueForAll(arr, x => x > 0);
        Array.ForEach(arr, x =>
            {
                if (x%2==0)
                {
                    check = true;
                }
            });
            if (check && allPositive) Console.WriteLine("Array verilen sertlerin odeyir");
        
            else Console.WriteLine("Array verilen sertleri odemir");
        }
        CheckArray(arr);
    }
    #endregion

