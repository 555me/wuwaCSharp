using System;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;

public class RedDotGiantCommission : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnGiantCommissionRead, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnGiantCommissionRead, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return !LocalStorage.GetPlayer(ELocalStoragePlayerKey.GiantCommissionRedDotClicked, defaultValue: false);
	}
}
