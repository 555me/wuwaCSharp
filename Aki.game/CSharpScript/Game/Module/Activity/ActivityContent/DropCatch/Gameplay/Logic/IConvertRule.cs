using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class IConvertRule
{
	public HashSet<int> SourceItemIds = new HashSet<int>();

	public int TargetItemId;

	public double Duration;
}
