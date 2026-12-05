using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

public interface IActivityTab
{
	IActivityRewardDataPage TabData { get; set; }

	Action<int> TabFunction { get; set; }

	Func<bool, int, bool> TabCanExecuteFunction { get; set; }
}
