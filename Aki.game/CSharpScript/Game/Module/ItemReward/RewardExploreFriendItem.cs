using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreFriendItem : GridProxyAbstract<IRewardExploreFriendData>
{
	private class EComponent
	{
		public const int PlayerIconTexture = 0;

		public const int PlayerIndexTexture = 1;

		public const int PlayerNameText = 2;

		public const int PlayerDescText = 3;

		public const int AddButton = 4;

		public const int DoneSprite = 5;

		public const int DoneMaskTexture = 6;
	}

	private IRewardExploreFriendData? DataCache;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickAddButton));
		BtnBindInfo = list2;
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		EventSystem.Instance.Add<int>(EEventName.ApplicationSent, ApplicationSent);
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		EventSystem.Instance.Remove(EEventName.ApplicationSent, (Delegate)new Action<int>(ApplicationSent));
	}

	public override void Refresh(IRewardExploreFriendData data, bool isSelected, int gridIndex)
	{
		DataCache = data;
		bool isMyFriend = data.IsMyFriend;
		((UUIItem)GetSprite(5)).SetUIActive(isMyFriend);
		((UUIItem)GetTexture(6)).SetUIActive(isMyFriend);
		SetButtonUiActive(4, !isMyFriend);
		SetTextureByPath(data.PlayerIconPath, GetTexture(0));
		SetTextureByPath(data.PlayerIndexPath, GetTexture(1));
		GetText(2).SetText(data.PlayerName, true);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "TowerDefence_Rolename", new _003C_003Ez__ReadOnlySingleElementList<object>(data.PlayerLevel));
	}

	private void OnClickAddButton()
	{
		int playerId = DataCache.PlayerId;
		((UUIItem)GetSprite(5)).SetUIActive(true);
		((UUIItem)GetTexture(6)).SetUIActive(true);
		SetButtonUiActive(4, value: false);
		if (!DataCache.IsMyFriend)
		{
			DataCache.OnClickCallback(playerId);
		}
	}

	private void ApplicationSent(int playerId)
	{
		if (playerId == DataCache.PlayerId)
		{
			SetButtonUiActive(4, value: false);
		}
	}
}
