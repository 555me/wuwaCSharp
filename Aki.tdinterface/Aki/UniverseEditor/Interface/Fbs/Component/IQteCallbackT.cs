using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IQteCallbackT
{
	public List<IActionInfoT> Actions { get; set; }

	public string SendSelfEvent { get; set; }

	public IQteCallbackT()
	{
		Actions = null;
		SendSelfEvent = null;
	}
}
