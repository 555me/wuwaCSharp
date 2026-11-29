using System;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;

public class RedDotBattleViewShopButton : RedDotBase
{
	protected override bool OnCheck(int uId = 0)
	{
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.FirstOpenShop, defaultValue: true);
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnFirstOpenShopChanged, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnFirstOpenShopChanged, (Action)EventCheck);
	}
}
