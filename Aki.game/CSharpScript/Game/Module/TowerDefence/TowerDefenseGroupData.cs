using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseGroupData
{
	public int GroupId;

	public List<int> SubStageIds = new List<int>();

	public Action<int> OnClickSubLevel = (int _) =>
	{
	};

	public Func<int, bool> IsSelectedGetter = (int _) => false;
}
