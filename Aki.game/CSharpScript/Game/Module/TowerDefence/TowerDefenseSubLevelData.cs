using System;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseSubLevelData
{
	public int StageId;

	public Action<int> OnClickCb = (int _) =>
	{
	};

	public Func<int, bool> IsSelectedGetter = (int _) => false;
}
