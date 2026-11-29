using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class ActionSetNpcPosition : ActionParams
{
	public List<EntityPositionData>? EntityData;

	public bool IsCenterPosition = true;
}
