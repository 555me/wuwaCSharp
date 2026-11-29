using System;
using CSharpScript.Game.Common.Event;

public class VisionLevelUpSettingRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RefreshVisionLevelUpSettingRedPoint, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RefreshVisionLevelUpSettingRedPoint, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PhantomBattleModel.Instance.CheckVisionLevelUpSettingRedDot();
	}
}
