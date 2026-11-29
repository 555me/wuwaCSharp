using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIgnoresCollisionCfgT
{
	public List<int> IgnoreEntitys { get; set; }

	public List<IActorRefT> IgnoreActors { get; set; }

	public IIgnoresCollisionCfgT()
	{
		IgnoreEntitys = null;
		IgnoreActors = null;
	}
}
