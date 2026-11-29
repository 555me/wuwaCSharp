using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

public class ActivityTab : IActivityTab
{
	public IActivityRewardDataPage TabData { get; set; }

	public Action<int> TabFunction { get; set; }

	public Func<bool, int, bool> TabCanExecuteFunction { get; set; }
}
