
#region adsoyad
//Console.WriteLine("adinizi qeyd edin");
//string name = Console.ReadLine();
//Console.WriteLine("soyadinizi qeyd edin");
//string surname = Console.ReadLine();
//Console.WriteLine("ad ve soyad:"+name+" "+surname);
//int age= Convert.ToInt32(Console.ReadLine());
////int.parse yazmaq olar
//Console.WriteLine(age);

//Console.WriteLine("faktoryalini tapmag isdediyniz ededi daxil edin");
//int a= int.Parse(Console.ReadLine());
//int faktoryal = 1;
//for(int i = 1; i <= a; i++)
//{
//    faktoryal *= i;
//}
//Console.WriteLine("netice="+""+faktoryal);
#endregion

#region kalkuyator

//Console.WriteLine("a ededi daxil edin");
//int a = int.Parse(Console.ReadLine());
//Console.WriteLine("b ededi daxil edin");
//int b = int.Parse(Console.ReadLine());
//int netice = 0;
//Console.WriteLine("hansi emeliyyati aparmag isdeyirsiz?");
//string emeliyyat = Console.ReadLine();
//if (emeliyyat == "+" || emeliyyat == "toplama")
//{
//    netice = a + b;

//    Console.WriteLine("netice=" + netice);
//}
//else if (emeliyyat == "-" || emeliyyat == "cixma")
//{
//    netice = a - b;
//    Console.WriteLine(netice);
//}
//else if (emeliyyat == "*" || emeliyyat == "vurma")
//{
//    netice = a * b;
//    Console.WriteLine(netice);
//}
//else if(b==0)
//{

//    Console.WriteLine("b 0 ola bilmez");

//}
//else
//{
//    netice = a / b;
//    Console.WriteLine(netice);
//}
#endregion

#region tek cut ededler
//int a = int.Parse(Console.ReadLine());
//Console.WriteLine("cut ededler bunlardir");
//for(int b = 1; b < a; b++)
//{
//    if(b%2==0)
//    {
//        Console.WriteLine(b); ;
//    }
//}
//Console.WriteLine("tek ededler bunlardir");
//for (int b = 1; b < a; b++)
//{
//    if(b%2!=0)
//    {
//        Console.WriteLine(b);
//    }
//}
#endregion

#region sifre
//string success ="12345";
//Console.WriteLine("sifreni daxil edin");
//string password =Console.ReadLine();
//while(password!=success)
//{
//    Console.WriteLine("yanlis sifre tekrar daxil edin");
//    password = Console.ReadLine();
//}
//Console.WriteLine("giris ugurludur");

#endregion

#region ballar

//Console.WriteLine("bali daxil edin");
//int bal=int.Parse(Console.ReadLine());
//if(bal>90&&bal<100)
//{
//    Console.WriteLine("neticeniz eladir");
//}
//else if(bal>80&&bal<90)
//{
//    Console.WriteLine("neticeniz yaxsidir");
//}
//else if(bal>50&&bal<80)
//{
//    Console.WriteLine("neticeniz kafidir");
//}
//else if(bal>0&&bal<49)
//{
//    Console.WriteLine("neticeniz pisdir");
//}
#endregion

#region boyuk eded
//Console.WriteLine("ilk ededi daxil edin ");
//int a = int.Parse(Console.ReadLine());
//Console.WriteLine("ikinci ededi daxil edin ");
//int b = int.Parse(Console.ReadLine());
//Console.WriteLine("ucuncu ededi daxil edin");
//int c = int.Parse(Console.ReadLine());

//if(a>b&&a>c)
//{
//    Console.WriteLine("enboyuk bu ededdir="+a);
//}
//if(b>a&&b>a)
//{
//    Console.WriteLine("enboyuk bu ededdir=" + b);
//}
//if(c>a&&c>b)
//{
//    Console.WriteLine("enboyuk bu ededdir=" + c);
//}
#endregion

#region herflerin alt alta olmasi
//Console.WriteLine("bir soz daxil edin");
//string soz = Console.ReadLine();
//foreach (char herf in soz)
//{
//    Console.WriteLine(herf);
#endregion

#region ters yazilim stringde
//Console.WriteLine("ededi daxil edin");
//string a=Console.ReadLine();
//for(int i=a.Length-1; i>=0;i--)
//{
//    Console.Write(a[i]);
//}
#endregion

#region ters ededin int versiyasidir

//int eded=int.Parse(Console.ReadLine());
//int ters = 0;
//while(eded>0)
//{
//    int reqem = eded % 10;
//    ters = ters * 10+reqem;
//    eded /= 10;
//}
//    Console.Writ0e(ters);     

//string about(string name, string surname,int age)
//{
//    string result = name+" " +surname+" "+age;
//    return result;
//}

//Console.WriteLine(about("telman","bayramov",22));
#endregion

#region faktoryal metod

//string faktoryal(int a)
//{
//    int netice = 1;
//    for(int i=1; i<=a; i++)
//    {
//        netice *= i;
//    }
//    return "faktoryal=" + netice;
//}
//Console.WriteLine("ededi daxil edin ve faktoryali tapin");
//Console.WriteLine(faktoryal(int.Parse(Console.ReadLine())));
#endregion

#region ad salamlama metodu

//string welcome(string name)
//{
//    return "salam " + name;
//}
//Console.WriteLine("ad daxil edin");
//Console.WriteLine(welcome(Console.ReadLine()));
#endregion

#region ededin tekliyi cutluyu

//string tekcut(int a)
//{
//    if (a % 2 == 0)
//    {
//        return "eded cutdur";
//    }
//    else
//    {
//        return "eded tekdir";
//    }
//}
//Console.WriteLine("ededi daxil edin");
//Console.WriteLine(tekcut(int.Parse(Console.ReadLine())));
#endregion

#region ededin boyukluyu

//string boyukluk(int a,int b,int c)
//{
//    if(a>b&&a>c)
//    {
//        return "boyuk eded a-dir";
//    }
//    else if(b>a&&b>c)
//    {
//        return "boyuk eded b-dir";
//    }
//    else
//    {
//        return "boyuk eded c-dir";
//    }
//}
//Console.WriteLine("ededleri daxil edin");
//Console.WriteLine("a-ni daxil edin");
//int a = int.Parse(Console.ReadLine());
//int b = int.Parse(Console.ReadLine());
//int c = int.Parse(Console.ReadLine());
//Console.WriteLine(boyukluk(a,b,c));
#endregion

#region tek ve cut ededlerin sayini tapan metod

//string TekCut(int a)
//{
//    string cut = "Cüt ededler: ";
//    string tek = "Tek ededler: ";

//    for (int i = 1; i <= a; i++)
//    {
//        if (i % 2 == 0)
//        {
//            cut += i + " ";
//        }
//        else
//        {
//            tek += i + " ";
//        }
//    }

//    return cut+tek;

//}
//Console.WriteLine(TekCut(int.Parse(Console.ReadLine())));

#endregion

#region palindrom

//string palindrom(string ad)
//{
//    string ters="";
//    for(int i =ad.Length-1;i>=0;i--)
//    {
//        ters += ad[i];
//    }
//    if(ters==ad)
//    {
//        return "palindromdur";
//    }
//    else
//    {
//        return "deyil";
//    }
//}
//Console.WriteLine(palindrom(Console.ReadLine()));

#endregion

#region ardicilliq 
//string ardicilliq(int a,int b,int c)
//{

//   if(a<b&&b<c)
//    {
//        return true;
//    }

//    else
//    {
//        return false;
//    }
//}
//Console.WriteLine("3 eded daxil edin:");

//int a = int.Parse(Console.ReadLine());
//int b = int.Parse(Console.ReadLine());
//int c = int.Parse(Console.ReadLine());

//Console.WriteLine(ardicilliq(a, b, c));
#endregion

#region ededi orta

//double edediorta(// params qoysan pramoy massivin icine asagidan atila biler int[] array)
//{
//    double cem = 0;
//    for (int i = 0; i < array.Length; i++)
//    {
//        cem += array[i];
//    }
//    return (double)cem / array.Length;
//}
//int[] massiv = { 1, 2 };
//double netice = edediorta(massiv);
//Console.WriteLine(netice);

#endregion

#region reversed tersden yazilim 
//string name = Console.ReadLine();

//string reversed = new string(name.Reverse().ToArray());

//Console.WriteLine(reversed); 
#endregion

#region var ne teyin edsen onun tipini menimsiyir
//dynamic deyisenin tipini deyismeye imkan verir 




//int[]arrray = {1, -2, 3, -4, -5,12,12,12,-2,2, };
//int menfi = 0;
//int musbet = 0;

//for (int i = 0; i < arrray.Length; i++)
//{
//    if (arrray[i]>0)
//    {
//        musbet++;

//    }    
//    else if(arrray[i]<0)
//    {
//        menfi++;
//    }
//}
//if(musbet>menfi)
//{
//    Console.WriteLine("musbet ededler coxdur");
//}
//else if(musbet<menfi)
//{
//    Console.WriteLine("menfi ededler coxdu ");
//}
//else
//{
//    Console.WriteLine("beraberdirler");
//}

//int a = int.Parse(Console.ReadLine());
//string ters="";
//while(a>0)
//{
//    int reqem = a % 10;
//    ters += reqem;
//    a /= 10;
//}
//Console.WriteLine(ters);

//int[] array = {19,-4,-4};
//int musbetlerincemi = 0;
//int menfilerincemi = 0;
//for(int i=0;i<array.Length;i++)
//{
//    if (array[i]>0)
//    {
//        musbetlerincemi += array[i];
//    }
//    else if (array[i]<0)
//    {
//        menfilerincemi += array[i];
//    }
//}
//Console.WriteLine("musbetlerin cemi="+musbetlerincemi);
//Console.WriteLine("menfilerin cemi="+menfilerincemi);

//int[] array = {1,2,3,4,5,6,7,8,9,-1,-2,-3,-4,-5,-6,-7,-8,-9};
//int musbet=0;
//int menfi = 0;
//for (int i = 0; i < array.Length; i++)
//{
//    if (array[i] > 0)
//    {
//        Console.WriteLine(array[i]);
//        musbet++;
//    }
//    else if (array[i] < 0)
//    {
//        Console.WriteLine(array[i]);
//        menfi++;
//    }
//}
//Console.WriteLine("musbet ededlerin sayi="+musbet);
//Console.WriteLine("menfi ededlerin sayi="+menfi);

//int[]array= { 1, 2, 3, 4,123,177655999,123,451,12312312};
//int max = 0;
//int min = 0;
//for(int i=0;i<array.Length;i++)
//{
//    if (array[i]>max)
//    {
//        max = array[i];
//    }
//    else if(array[i]<min)
//    {
//        min = array[i];
//    }
//}
//Console.WriteLine(max);

//int  CountPositives(int[] array)
//{
//    int positive = 0;
//    for(int i = 0; i <array.Length; i++)
//    {
//        if (array[i]>0)
//        {
//            positive++;
//        }
//    }
//    return positive;
//}
//int CountNegatives(int[]arr)
//{
//    int negative = 0;
//    for(int i=0;i< arr.Length;i++)
//    {
//        if (arr[i]<0)
//        {
//            negative++;
//        }
//    }
//    return negative;
//}
//int[] array = { 1, -2, 3, -4, -5, 12, 12, 12, -2, 2, };
//Console.WriteLine("musbet ededlerin sayi="+CountPositives(array));
//Console.WriteLine("menfi ededlerin sayi="+CountNegatives(array));



//int c = 8329482;
//string ters2 = "";
//while (c > 0)
//{
//    int reqem2 = c % 10;
//    ters2+= reqem2;
//    c /=10;
//}
//Console.WriteLine(ters2);
#endregion

#region ededleri toplayan metod
//int a = int.Parse(Console.ReadLine());
//int cem = 0;
//while (a > 0)
//{
//    cem += a % 10;
//    a /= 10;
//}
//Console.WriteLine(cem);
#endregion

#region login
//string login(string username,string password)
//{
//    if(username=="admin" && password=="12345")
//    {
//        return "giris ugurludur";
//    }
//    else
//    {
//               return "melumatlar yanlisdir";
//    }
//}
//Console.WriteLine("istifadeci adi daxil edin");
//string username = login(Console.ReadLine(),Console.ReadLine());
//Console.WriteLine(username);
#endregion

#region 3e 5e bolunme
//int a = int.Parse(Console.ReadLine());
//if(a%3==0 && a%5==0)
//{
//    Console.WriteLine("eded 3 ve 5-ye bolunur");
//}
//else if(a%3==0)
//{
//    Console.WriteLine("eded 3-e bolunur");
//}
//else if(a%5==0)
//{
//    Console.WriteLine("eded 5-e bolunur");
//}
//else
//{
//    Console.WriteLine(a);
//}
#endregion

#region 2ededlerin reqemleri ceminin muqayisesi
//int a = int.Parse(Console.ReadLine());
//int b = int.Parse(Console.ReadLine());
//int cema = 0;
//int cemb = 0;
//while (a > 0)
//{
//    cema += a % 10;
//    a /= 10;
//}
//while (b > 0)
//{
//    cemb += b % 10;
//    b /= 10;
//}
//if (cema > cemb)
//{
//    Console.WriteLine("a boyukdur");
//}
//else if (cema < cemb)
//{
//    Console.WriteLine("b boyukdur");
//}

//metodlada bu cur 
//string muqayise(int a,int b)
//{
//    int cema = 0;
//    int cemb = 0;
//    while(a>0&&b>0)
//    {
//        cema = cema + a % 10;
//        a /= 10;
//        cemb = cemb + b % 10;
//        b = b / 10;
//    }
//    if(cema>cemb)

//    {
//        return "a boyukdur" ;
//    }
//    else
//    {
//        return "b boyukdur";
//    }
//}
//int a = int.Parse(Console.ReadLine());
//int b = int.Parse(Console.ReadLine());
//Console.WriteLine(muqayise(a,b));
#endregion

#region cut ededlerin cemi

//int sum(int first,int last)
//{
//    int cem = 0;
//    for(int i=first;i<last; i++)
//    {
//        if(i%2==0)
//        {
//            cem = cem + i;
//        }
//    }
//    return cem;
//}
//Console.WriteLine("1ci ededi daxil edin");
//int a = int.Parse(Console.ReadLine());
//Console.WriteLine("2ci ededi daxil edin");
//int b = int.Parse(Console.ReadLine());
//Console.WriteLine(sum(a,b));
#endregion

#region ucbucaq terefleri metod
//string ucbucaq(int a,int b,int c)
//{
//    if(a==b&&b==c)
//    {
//        return "beraberterefli";
//    }
//    else if(a==b||b==c||c==a)
//    {
//        return "beraberyanli";
//    }
//    else
//    {
//        return "muxtelifterefli";
//    }
//}
//Console.WriteLine("1ci terefi daxil edin");
//int teref1=int.Parse(Console.ReadLine());
//Console.WriteLine("2ci terefi daxil edin");
//int teref2=int.Parse(Console.ReadLine());
//Console.WriteLine("3cu terefi daxil edin");
//int teref3=int.Parse(Console.ReadLine());
//Console.WriteLine(ucbucaq(teref1,teref2,teref3));
#endregion

#region ededlerin boyuku kiciki metodu
//int[] array = { 2, 3, 4, 5, 6 };
//int max =0;
//int min = array[0];
//for(int i =0;i<array.Length;i++)
//{
//    if(array[i] > max)
//    {
//        max=array[i]; 
//    }
//    else if (array[i]>min)
//    {
//        min=array[i]; 
//    }
//}
//Console.WriteLine(max);
//Console.WriteLine(min);
#endregion

#region class overload
//public class MainClass
//{
//    public static void Main(string[] args)
//    {
//        Console.Write("adinizi daxil edin: ");
//        string name = Console.ReadLine();
//        Console.Write("soyadinizi daxil edin: ");
//        string surname = Console.ReadLine();
//        Console.Write("yasinizi daxil edin: ");
//        int age = int.Parse(Console.ReadLine());

//        Method(name, surname);

//        Method(name, surname, age);
//    }

//    static void Method(string name, string surname)
//    {
//        Console.WriteLine("Ad Soyad: " + name + " " + surname);
//    }
//    static void Method(string name, string surname, int age)
//    {
//        Console.WriteLine("Ad Soyad və Yaş: " + name + " " + surname + " " + age);
//    }
//}
#endregion

#region array artan sira

//int[] array = { 1, 3, 2, 5, 6, 4, 0, 9 };

//Console.WriteLine("qarisiq array");
//foreach (int i in array)
//{
//    Console.Write(i + " ");
//}
//Console.WriteLine();

//for (int i = 0; i < array.Length; i++)
//{
//    for (int j = i + 1; j < array.Length; j++)
//    {
//        if (array[i] > array[j])
//        {
//            int temp = array[i];
//            array[i] = array[j];
//            array[j] = temp;
//        }
//    }
//}

//Console.WriteLine("Artan sira ile duzulmus array")
//foreach (int num in array)
//{
//    Console.Write(num + " ");
//}
#endregion

#region artan sira ile
//int[] array = { 1, 3, 2, 5, 6, 4, 0, 9 };
//foreach(int i in array)
//{
//    Console.Write(i + " ");
//}
//for(int i=0;i<array.Length;i++)
//{
//    for(int j=0;j<array.Length;j++)
//    {
//        if (array[i] > array[j])
//        {
//            int temp = array[j];
//            array[i]=array[j];
//            array[j]=temp;
//        }
//    }
//}
//Console.WriteLine("artan sira ile duzulus");
//foreach(int num in array)
//{
//    Console.Write(num + " ");
//}
#endregion

//public class TestClass
//{
//    static void Method(string a,string b)
//    {
//        Console.WriteLine(a+" "+b);
//    }
//    static void Method(string a, string b,int c)
//    {
//        Console.WriteLine(a+" "+b+" "+c);
//    }
//    static void Main(string[] args)
//    {
//        Console.WriteLine("adinizi daxil edin");
//        string name= Console.ReadLine();
//        Console.WriteLine("soyadinizi daxil edin");
//        string surname= Console.ReadLine();
//        Console.WriteLine("yasinizi daxil edin");
//        int yas=int.Parse(Console.ReadLine());

//        Method(name, surname);
//        Method(name, surname, yas);
//    }
//}

//int[] array = { 1, 2, 4, 3, 7, 6, 9, 8 };
//foreach(int i in array)
//{
//    Console.Write(" "+i);
//}
//for(int i=0;i<array.Length;i++)
//{
//    for(int j=0;j<array.Length;j++)
//    {
//        if (array[i]<array[j])
//        {
//            int temp = array[i];
//            array[i]= array[j];
//            array[j]= temp;
//        }
//    }
//}
//Console.WriteLine();
//Console.WriteLine("artan sira");
//foreach(int i in array)
//{

//    Console.Write(" "+i);
//}

#region array artan sira ile
//int[]array= { 2, 3, 1, 6, 5, 2, 3, 8, 9 };
//foreach(int i in array)
//{
//    Console.WriteLine(i);
//}
//for(int i=0;i<array.Length;i++)
//{
//    for(int j=0;j<array.Length;j++)
//    {
//        if (array[i] < array[j])
//        {
//            int temp= array[i];
//            array[i]= array[j];
//            array[j]= temp;
//        }    
//    }
//}
//Console.WriteLine("artan sira");
//foreach(int ters in array)
//{
//    Console.WriteLine(ters);
//}
#endregion

#region  temperatur ternary

//int temperatur = int.Parse(Console.ReadLine());
//Console.WriteLine((temperatur<=30)?"soyuqdur":"isdidir");
#endregion

#region overload
//public class TestClass
//{

//    int sum = 0;
//    static int SumNumbers(int a, int b)
//    {
//        return a + b;
//    }
//    static double SumNumbers(double a, double b)
//    {
//        return a + b;
//    }
//    static int SumNumbers(int[] array)
//    {
//        int sum = 0;
//        for (int i = 0; i < array.Length; i++)
//        {
//            sum = sum + array[i];
//        }
//        return sum;
//    }
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("Int versiyasi: " + SumNumbers(5, 10));

//        Console.WriteLine("Double versiyasi: " + SumNumbers(5.5, 10.2));

//        int[] numbers = { 1, 2, 3, 4, 5 };
//        Console.WriteLine("Massiv versiyasi: " + SumNumbers(numbers));
//    }
//}
#endregion

#region 50e qeder olan 3 5 e bolunen ededlerin cemi 
//int sum = 0;
//for (int i = 0; i <= 50; i++)
//{
//    if (i % 3 == 0 && i % 5 == 0)
//    {
//        sum += i;
//    }
//}
//Console.WriteLine(sum);
#endregion

#region verilmis ededlerin reqemlerin sayini tapma

//int number = int.Parse(Console.ReadLine());
//int count = 0;
//while(number > 0)
//{
//    number = number / 10;
//    count++;
//}
//Console.WriteLine(count);
#endregion

#region ededlerin reqemler ceminin tek cut olmasi

using Lesson1;
using Lesson1.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Security.AccessControl;
using System.Security.Principal;
using Tuple = Lesson1.Models.Tuple;

//int a = int.Parse(Console.ReadLine());
//int sum = 0;

//for (int i = 0; i <= a; i++)
//{
//    int temp = i;
//    while (temp > 0)
//    {
//        sum += temp % 10; 
//        temp /= 10;     
//    }
//}
//if(sum%2==0)
//{
//    Console.WriteLine("ededlerin cemi cutdur");
//}
//else
//{
//    Console.WriteLine("ededlerin cemi tekdir");
//}

#endregion



#region empty

//string EmptyString(string s)
//{
//    if(s==null)
//    {
//        return "true";
//    }
//    else if(s.Length>=1)
//    {
//        return "true";
//    }
//    else
//    {
//       return "false";
//    }
//}
//Console.WriteLine("metn daxil edin");
//string s = Console.ReadLine();
//Console.WriteLine(EmptyString(s));

//static bool StartsWith(string text, string prefix)
//{
//    if (text == null || prefix == null) return false;
//    if(prefix.Length>text.Length) return false;
//    for(int i = 0; i < prefix.Length; i++)
//    {
//        if(text[i] != prefix[i]) return false;
//    }
//    return true;
//}
//static bool EndWith(string text, string sufix)
//{
//    if(text == null || sufix == null) return false;
//    if (sufix.Length > text.Length) return false;
//    int starttext=text.Length-sufix.Length;
//    for(int i = 0;i < sufix.Length;i++)
//    {
//        if (text[starttext+i]!=sufix[i]) return false;
//    }
//    return true;
//}
//Console.WriteLine("sozu daxil edin");
//string soz = Console.ReadLine();
//string prefix= Console.ReadLine();
//Console.WriteLine(EndWith(soz,prefix));
//Console.WriteLine("endwith yoxlayin");
#endregion

#region length
//int LengthMethod(string s)
//{
//    int count = 0;
//    foreach(char c in s)
//    {
//        count++;
//    }
//    return count;
//}
//Console.WriteLine("sozu daxil edin");
//string s = Console.ReadLine();
//Console.WriteLine(LengthMethod(s));
#endregion

#region IndexOf
//string soz = "Salam";
//int indeks = soz.IndexOf('m');
//Console.WriteLine(indeks);

//int IndexOfMethod(string s,char c)
//{
//    for(int i=0;i<s.Length;i++)
//    {
//        if(s[i]==c)
//        {
//            return  i;
//        }
//    }
//    return -1;
//}
//string s= Console.ReadLine();
//char c= char.Parse(Console.ReadLine());
//Console.WriteLine(IndexOfMethod(s,c));

#endregion

#region LastIndexOf

#endregion

#region Replace

//string ReplaceMethod(string s,char oldchar,char newchar)
//{
//       string result = "";
//    foreach(char c in s)
//    {
//        if(c==oldchar)
//        {
//            result += newchar;
//        }
//        else
//        {
//            result += c;
//        }
//    }
//    return result;
//}
//Console.WriteLine("her hansi metn daxil edin");
//string s= Console.ReadLine();
//Console.WriteLine("neyi deyismek istediyinizi teyin edin");
//char oldchar= char.Parse(Console.ReadLine());
//Console.WriteLine("ne ile deyismek isteyirsiniz");
//char newchar= char.Parse(Console.ReadLine());
//Console.WriteLine(ReplaceMethod(s,oldchar,newchar));
#endregion

#region Remove

//string soz = "Salam dunya";
//string yeni = soz.Remove(6); 
//Console.WriteLine(yeni);

//string RemoveMethod(string s,int startindex)
//{
//    string soz = "";
//    for(int i=0;i<s.Length;i++)
//    {
//        if(i<startindex)
//        {
//            soz += s[i];
//        }
//    }
//    return soz;
//}
//Console.WriteLine("metn daxil edin");
//string s= Console.ReadLine();
//Console.WriteLine("hansi uzunlugdan sonrakilar silinsin");
//int startindex= int.Parse(Console.ReadLine());
//Console.WriteLine(RemoveMethod(s,startindex));
#endregion

#region Substring

//string SubstringMethod(string s, int startindex)
//{
//    string soz = "";
//    for (int i = s.Length - 1; i >= 0; i--)
//    {
//        if (i >= startindex)
//        {
//            soz = s[i] + soz;
//        }
//    }
//    return soz;
//}
//Console.WriteLine("metn daxil edin");
//string s = Console.ReadLine();
//Console.WriteLine("hansi indexden baslasin");
//int startindex = int.Parse(Console.ReadLine());
//Console.WriteLine(SubstringMethod(s, startindex));
//#endregion

#endregion

#region random
//Random random = new Random();
//int reqem = random.Next(1, 15);
//Console.WriteLine("reqem daxil edin");
//int a= int.Parse(Console.ReadLine());
//Console.WriteLine("SANSLI REQEM BU IDI");
//Console.WriteLine(reqem);
//for (int i = 4; i >= 0; i--)
//{
//    if (a == reqem)
//    {
//        Console.WriteLine("TEBRIKLER!! DUZ TAPDINIZ");
//        break;
//    }
//    else
//    {
//        Console.WriteLine("QAZANA BILMEDIZ" + " " + i + " " + "CEHDINIZ QALDI");
//        Console.WriteLine("YENIDEN REQEM DAXIL EDIN");
//        a = int.Parse(Console.ReadLine());
//    }
//    if (i == 0)
//    {
//        Console.WriteLine("CEHDINIZ BITDI QAZANA BILMEDIZ");
//    }
//}


//public class Class
//{
//    public int[] TwoSum(int[] nums, int target)
//    {
//        for (int i = 0; i < nums.Length; i++)
//        {
//            for (int j = i + 1; j < nums.Length; j++)
//            {
//                if (nums[i] + nums[j] == target)
//                {
//                    return new int[] { i, j };
//                }
//            }
//        }
//        return new int[0];
//    }
//}
//public class Program
//{
//    public static void Main()
//    {
//        int[] arr = { 3, 6, 8, 7, 5, 5, 5 };
//        int target = 15;

//        Class s = new Class();
//        int[] result = s.TwoSum(arr, target);

//        if (result.Length > 0)
//            Console.WriteLine($"[{result[0]}, {result[1]}]");
//        else
//            Console.WriteLine("tapilmadi");
//    }
//}
#endregion


#region class calculator
//Console.WriteLine("birinci ededi daxil edin");
//int a = int.Parse(Console.ReadLine());
//Console.WriteLine("ikinci ededi daxil edin");
//int b = int.Parse(Console.ReadLine());
//Calculator calc = new Calculator(a, b);
//Console.WriteLine("hansi metoddan istifade etmek isteyirsiz");
//string metod = Console.ReadLine() ;
//if (metod == "topla")
//{
//    Console.WriteLine("netice=" + calc.Topla(a, b));
//}
//else if(metod=="cixma")
//{
//    Console.WriteLine("netice=" + calc.Cixma(a,b));
//}
//else if(metod=="vurma")
//{
//    Console.WriteLine("netice="+calc.Vurma(a,b));
//}
//else if(metod=="bolme")
//{
//    Console.WriteLine("netice=" + calc.Bolme(a, b));
//}
//else
//{
//    Console.WriteLine("bele metod helelik yoxdur");
//}
#endregion

#region class maas
//Console.WriteLine("ad soyad daxil edin");
//string a = Console.ReadLine();
//Console.WriteLine("pozisyanizi daxil edin");
//string b = Console.ReadLine();
//Console.WriteLine("maasinizi daxil edin");
//int maas = int.Parse(Console.ReadLine());
//Employee emp = new Employee(a, b, maas);
//emp.IncreaseSalary();
//Console.WriteLine(a + " " + "sizin maasiniz =" + emp.Salary);
#endregion

#region class bank
//BankAccount bankAccount = new BankAccount("telmanbayramov", "123123", 5000);
//bankAccount.Login();
//Console.Write("Cekmek istediyiniz meblegi daxil edin: ");
//int amount = int.Parse(Console.ReadLine());
//bankAccount.ReBalance(amount);
#endregion


#region yolka iki  forla

//Console.WriteLine("ededi daxil edin");
//int a = int.Parse(Console.ReadLine());
//for (int i = 0; i <= a; i++)
//{
//    for (int j = 0; j <= i; j++)
//    {
//        Console.Write(j);
//    }
//    Console.WriteLine();
//}
#endregion

#region yolka tek  forla
//Console.WriteLine("ededi daxil edin");
//int a = int.Parse(Console.ReadLine());
//string b ="";
//for (int i = 0; i <= a; i++)
//{
//    b += i;
//    Console.WriteLine(b);
//}
#endregion

#region yolka metodla cut for

//class Class
//{
//    public static string Yolka(int a)
//    {
//        string result = "";
//        for (int i = 0; i <= a; i++)
//        {
//            for (int j = 0; j <= i; j++)
//            {
//                result += j;
//            }
//            result += '\n';
//        }
//        return result;
//    }
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("Ededi daxil edin:");
//        int a = int.Parse(Console.ReadLine());
//        Console.WriteLine(Yolka(a));
//    }
//}
#endregion

#region class varislik dog cat-animal

//Console.WriteLine("adi daxil edin");
//string dogname = Console.ReadLine();
//Console.WriteLine("yasi daxil edin");
//int dogage = int.Parse(Console.ReadLine());
//Console.WriteLine("adi daxil edin");
//string catname = Console.ReadLine();
//Console.WriteLine("yasi daxil edin");
//int catage = int.Parse(Console.ReadLine());
//Dog dog = new Dog(dogname, dogage);
//Cat cat = new Cat(catname, catage);
//dog.MakeSound();
//cat.MakeSound();
#endregion

#region herflerin tekrari   


//Console.Write("Sozu daxil edin: ");
//string soz = Console.ReadLine();

//Dictionary<char, int> say = new Dictionary<char, int>();

//foreach (char herf in soz)
//{
//    if (say.ContainsKey(herf))
//        say[herf]++;
//    else
//        say[herf] = 1;
//}

//Console.WriteLine("\nHerflerin tekrarlari:");
//foreach (var item in say)
//{
//    Console.WriteLine($"{item.Key} - {item.Value} defe");
//}
#endregion

#region 

#endregion

//Atm atm = new Atm();
//atm.Start();


//Password password = new Password();
//password.CheckPassword();

//BankAccount account = new BankAccount();
//account.Login();

//account.AddMoney(50);
//account.WithdrawMoney(20);


//Random random = new Random();
//int a = random.Next(1, 10);
//Console.WriteLine("sansli reqem=" + a);
//Console.WriteLine("reqem daxil edin");
//int sans = 5;
//while (sans > 0)
//{
//    int b = int.Parse(Console.ReadLine());
//    if (b > a)
//    {
//        Console.WriteLine("boyuk eded yazdiz");
//    }
//    else if (b == a)
//    {
//        Console.WriteLine("tebrikler qazandiz");
//        break;
//    }
//    else
//    {
//        sans--;
//        Console.WriteLine("kicik eded yazdiz");
//    }

//}

//Library library = new Library();

//Book b1= new Book(1,1,1,"susqun qadin","dedektiv");
//Book b2= new Book(1,1,1,"cinayet ve ceza","romantika");
//Book b3= new Book(1,1,1,"beyaz geceler","dram");
//library.AddBook(b1);
//library.AddBook(b2);
//library.AddBook(b3);
//Console.WriteLine("butun kitablar");
//library.ShowAllBooks();
//Console.WriteLine();

//Tuple tuple = new Lesson1.Models.Tuple();
////Console.WriteLine(tuple.FindMax(1, 2, 3, 4, 5));
//int[] numbers = { 1, 2, 3, 4, 51,32,13,12,5,14, };
//var result = tuple.Arr(numbers);



//Console.WriteLine($"Min: {result.min}, Max: {result.max}");
Car car1 = new Car();
car1.NewCar("bmw", "qara", 123);

Car car2 = new Car();
car2.NewCar("mersedes", "ağ", 456);

//car1.ShowInfo();
//car2.ShowInfo();

Galery galery = new Galery();
galery.NewCar("bmw", "qara", 123);
galery.NewCar("mersedes", "ağ", 456);
car1.ShowInfo();
galery.GetAllCars();
