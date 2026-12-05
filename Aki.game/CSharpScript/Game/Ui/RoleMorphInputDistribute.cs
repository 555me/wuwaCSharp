using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Ui;

public class RoleMorphInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		BattleUiRoleData? curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null && curRoleData.OnlyBattleInput)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]尝试刷新战斗输入时，处于OnlyBattleInput，只允许战斗输入", default(ReadOnlySpan<(string, object)>));
			int num = 2;
			List<string> list = new List<string>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<string> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = "FightInputRoot";
			num2++;
			span[num2] = "UiInputRoot";
			SetInputDistributeTags(list);
			return true;
		}
		return false;
	}
}
