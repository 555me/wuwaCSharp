using System.Collections.Generic;

namespace CSharpScript.Core.Framework;

public interface IControllerManagerBase
{
	List<(string, CustomPromise<bool>)> Preload();

	void ChangeMode();
}
