using System.Reflection;
// объявление некоторых неиспользуемых переменных
// с помощью типов в дополнительных сборках
System.Data.DataSet ds;
HttpClient client;
//#error version
Assembly? assembly = Assembly.GetExecutingAssembly();
if (assembly == null) return;

//Перебор сборок на которые ссылается приложение
foreach (AssemblyName name in assembly.GetReferencedAssemblies())
{
    //Загрузка сборки для чтения данных
    Assembly a = Assembly.Load(name);
    
    //Объявление переменной для подсчета количества методов
    int methodCount = 0;

    //Перебор всех типов в сборке
    foreach (TypeInfo t in a.DefinedTypes)
    {
        //Добавление количества методов
        methodCount += t.GetMethods().Count();
    }

    //Вывод количества типов и их методов
    Console.WriteLine(
        "{0:N0} types with {1:N0} methods in {2} assembly.",
        arg0: a.DefinedTypes.Count(),
        arg1: methodCount, arg2: name.Name);
}
