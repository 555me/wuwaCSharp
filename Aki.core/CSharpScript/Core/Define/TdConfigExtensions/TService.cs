using System.Collections.Generic;

namespace CSharpScript.Core.Define.TdConfigExtensions;

public interface TService
{
	bool Invoke(string name, List<object> args, out object? result);
}
