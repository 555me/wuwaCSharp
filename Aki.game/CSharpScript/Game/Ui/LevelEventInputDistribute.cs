using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Ui;

public class LevelEventInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (LevelEventLockInputState.Instance.IsLockInput())
		{
			if (InputManager.Instance.IsAltPress && Info.Instance.IsInKeyBoard() && LevelEventLockInputState.Instance.IsInputTagHasUiInputRoot)
			{
				Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新关卡事件输入Tag时，处于键鼠设备并且通过Alt显示鼠标，设置输入分发Tag为 UiInputRootTag", default(ReadOnlySpan<(string, object)>));
				SetInputDistributeTag("UiInputRoot");
			}
			else
			{
				Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新关卡事件输入Tag时", new ReadOnlySpan<(string, object)>(("输入TAG", (object)LevelEventLockInputState.Instance.InputTagNames)));
				SetInputDistributeTags(LevelEventLockInputState.Instance.InputTagNames);
			}
			return true;
		}
		return false;
	}
}
