using System;
using System.Reflection;

class Program
{
    public static int MenuList(MethodInfo[] methods)
    {
        Console.WriteLine("********** Menu **********");
        Console.WriteLine("0. Quit");

        for (int i = 0; i < methods.Length; i++)
        {
            Console.WriteLine(i + 1 + ". " + methods[i].Name);
        }
        Console.WriteLine("Enter your choice: ");
        return Convert.ToInt32(Console.ReadLine());
    }
    static void Main(string[] args)
    {
        string MathsLibDllPath = "E:\\K-DAC\\my-git\\MS.NET\\Assignment04\\Assignment04\\MathsLib\\bin\\Debug\\MathsLib.dll"; 

        Assembly assembly = Assembly.LoadFrom(MathsLibDllPath);

        Type MathsLibType = assembly.GetTypes()[0];
        Console.WriteLine("Class : " + MathsLibType.FullName);

        object obj = assembly.CreateInstance(MathsLibType.FullName);

        MethodInfo[] methods = MathsLibType.GetMethods(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly
        );

        int choice;
        while ((choice = MenuList(methods)) != 0)
        {
            if (choice > methods.Length)
            {
                Console.WriteLine("Invalid choice");
                continue;
            }
            MethodInfo method = methods[choice - 1];

            Console.WriteLine("Selected Option : " + method.Name);

            ParameterInfo[] parameters = method.GetParameters();

            object[] parameterValues = new object[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                ParameterInfo parameter = parameters[i];
                Console.WriteLine("Enter data of type " + parameter.ParameterType.Name + " for " + parameter.Name);
                parameterValues[i] = Convert.ChangeType(Console.ReadLine(), parameter.ParameterType);
            }

            object data = MathsLibType.InvokeMember(method.Name,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.InvokeMethod,
                null,
                obj,
                parameterValues);

            object result = Convert.ChangeType(data, method.ReturnType);

            Console.WriteLine("Output : " + result);
        }
        Console.WriteLine("Exiting...");

    }
}