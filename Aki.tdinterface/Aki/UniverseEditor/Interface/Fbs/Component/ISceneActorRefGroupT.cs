using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneActorRefGroupT
{
	public string EntityState { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public ISceneActorRefGroupT()
	{
		EntityState = null;
		Actions = null;
	}
}
