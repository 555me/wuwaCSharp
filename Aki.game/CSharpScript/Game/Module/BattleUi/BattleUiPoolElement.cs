using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiPoolElement
{
	public List<AActor>? ActorList;

	public bool ExistMulti = true;

	public AActor? Actor;

	public void Clear()
	{
		if (ActorList != null)
		{
			foreach (AActor actor in ActorList)
			{
				ActorSystem.Instance.Put("BattleUiPool.Clear", actor, (TClearFunction)null);
			}
			ActorList.Clear();
		}
		Actor = null;
	}
}
