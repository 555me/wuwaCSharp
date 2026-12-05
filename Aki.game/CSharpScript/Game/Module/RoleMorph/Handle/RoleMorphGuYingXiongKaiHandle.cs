using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Module.RoleMorph.Handle;

public class RoleMorphGuYingXiongKaiHandle : RoleMorphHandleBase
{
	public override void BeginMorph()
	{
		TrackModel.Instance.SetForceCloseTracked(close: true);
		List<int> list = new List<int>
		{
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.古英雄铠.模式标识.蓄力模式"],
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.古英雄铠.模式标识.隐藏瞄准UI"]
		};
		BattleUiModel.Instance.SetTagIdJoystickStaticVisible(list.ToArray());
		BattleUiModel.Instance.SetTagIdMoveCursorVisible(list.ToArray());
	}

	public override void EndMorph()
	{
		TrackModel.Instance.SetForceCloseTracked(close: false);
	}
}
