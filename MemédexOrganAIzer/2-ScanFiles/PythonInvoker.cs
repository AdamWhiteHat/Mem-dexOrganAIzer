using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Python.Runtime;
using static System.Formats.Asn1.AsnWriter;

namespace MemédexOrganAIzer._2_ScanFiles
{
	public static class PythonInvoker
	{
		public static T? InvokeInstanceMethod<T>(FileInfo scriptFile, string className, string methodName, params string[] arguments)
		{
			if (!PythonEngine.IsInitialized)// Since using asp.net, we may need to re-initialize
			{
				PythonEngine.Initialize();
			}

			T? result = default(T);
			using (Py.GILState gil = Py.GIL())
			{
				using (PyModule scope = Py.CreateScope())
				{
					string scriptText = File.ReadAllText(scriptFile.FullName); // Get the python file as raw text
					PyObject scriptCompiled = PythonEngine.Compile(scriptText, scriptFile.FullName); // Compile the code/file
					scope.Execute(scriptCompiled); // Execute the compiled python so we can start calling it.
					PyObject exampleClass = scope.Get(className); // Lets get an instance of the class in python
					PyObject pythongReturn = exampleClass.InvokeMethod(methodName); // Call the sayHello function on the exampleclass object
					T? returned = (T)pythongReturn.AsManagedObject(typeof(T)); // convert the returned string to managed string object
					if (returned != null)
					{
						result = returned;
					}
				}
			}

			return result;
		}
	}
}
