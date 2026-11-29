using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAudioStateGroupT
{
	public string Group { get; set; }

	public List<string> States { get; set; }

	public IAudioStateGroupT()
	{
		Group = null;
		States = null;
	}
}
