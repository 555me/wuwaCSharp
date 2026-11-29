using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace CSharpScript.Game.Ui;

public class ExploreInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomExploreView))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]PhantomExploreView轮盘界面打开,Input输入检测，刷新战斗输入时设置输入分发Tag为 MoveInputTag", default(ReadOnlySpan<(string, object)>));
			int num = 2;
			List<string> list = new List<string>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<string> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = "FightInputRoot.FightInput.AxisInput.MoveInput";
			num2++;
			span[num2] = "UiInputRoot";
			SetInputDistributeTags(list);
			return true;
		}
		return false;
	}
}
