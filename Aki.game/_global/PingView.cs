using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PingView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		NetStateSprite,
		ReconnectItem,
		PingText
	}

	private const int GOODPING = 100;

	private const int MIDDLEPING = 200;

	private const int LOOPPING = 500;

	private const string BADCOLOR = "FF1F1EFF";

	private const string MIDDLECOLOR = "FFD12FFF";

	private const string GOODCOLOR = "30D82DFF";

	private string LastSpritePath = string.Empty;

	private bool LastTimeReconnectState;

	private int LastTimeShowPing = -9999;

	private int PingUnChangeValue;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
		LastTimeReconnectState = false;
		PingUnChangeValue = CommonConfig.Instance.GetPingUnChangeValue().Value;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnCheckGamePing, OnRefreshPing);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCheckGamePing, (Delegate)new Action<int>(OnRefreshPing));
	}

	private void OnRefreshPing(int pingTime)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(pingTime - LastTimeShowPing) >= PingUnChangeValue)
		{
			LastTimeShowPing = pingTime;
			bool flag = pingTime > 500;
			if (flag != LastTimeReconnectState)
			{
				((UUIItem)GetSprite(0)).SetUIActive(!flag);
				GetItem(1).SetUIActive(flag);
				RefreshReconnectAnimation(flag);
				LastTimeReconnectState = flag;
			}
			(string, string) spriteAndColorByPing = GetSpriteAndColorByPing(pingTime);
			if (LastSpritePath != spriteAndColorByPing.Item1)
			{
				SetSpriteByPath(spriteAndColorByPing.Item1, GetSprite(0), setSize: false);
				(LastSpritePath, _) = spriteAndColorByPing;
				((UUIItem)GetText(2)).SetColor(FColor.FromHex(spriteAndColorByPing.Item2));
			}
			LguiUtil.Instance.SetLocalText(GetText(2), "PingStr", new _003C_003Ez__ReadOnlySingleElementList<object>(pingTime.ToString()));
		}
	}

	protected override void OnAfterShow()
	{
		OnRefreshPing(GamePingModel.Instance.CurrentPing);
	}

	protected override void OnBeforeDestroy()
	{
	}

	private void RefreshReconnectAnimation(bool reconnectState)
	{
		if (reconnectState)
		{
			UiViewSequence.PlaySequencePurely("Loop");
		}
		else
		{
			UiViewSequence.StopSequenceByKey("Loop");
		}
	}

	private (string?, string) GetSpriteAndColorByPing(int pingTime)
	{
		if (pingTime <= 100)
		{
			return (GetGoodPingSprite(), "30D82DFF");
		}
		if (pingTime > 100 && pingTime <= 200)
		{
			return (GetMiddlePingSprite(), "FFD12FFF");
		}
		return (GetBadPingSprite(), "FF1F1EFF");
	}

	private string? GetGoodPingSprite()
	{
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			return CommonConfig.Instance.GetNetGoodSprite();
		}
		if (UKuroLauncherLibrary.GetNetworkConnectionType() == 4)
		{
			return CommonConfig.Instance.GetNetGoodSpriteMobile();
		}
		return CommonConfig.Instance.GetNetGoodSprite();
	}

	private string? GetMiddlePingSprite()
	{
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			return CommonConfig.Instance.GetNetMiddleSprite();
		}
		if (UKuroLauncherLibrary.GetNetworkConnectionType() == 4)
		{
			return CommonConfig.Instance.GetNetMiddleSpriteMobile();
		}
		return CommonConfig.Instance.GetNetMiddleSprite();
	}

	private string? GetBadPingSprite()
	{
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			return CommonConfig.Instance.GetNetBadSprite();
		}
		if (UKuroLauncherLibrary.GetNetworkConnectionType() == 4)
		{
			return CommonConfig.Instance.GetNetBadSpriteMobile();
		}
		return CommonConfig.Instance.GetNetBadSprite();
	}
}
