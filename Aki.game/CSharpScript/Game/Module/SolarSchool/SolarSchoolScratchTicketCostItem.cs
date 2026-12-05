using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketCostItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnTipCost = 0;

		public const int TexIcon = 1;

		public const int TxtValue = 2;

		public const int TexCoinIcon = 3;

		public const int TxtNum = 4;
	}

	private int CachedRoundId = -1;

	private (ESolarSchoolRewardType type, int id) Cost1;

	private (ESolarSchoolRewardType type, int id) Cost2;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnTipCostClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		EnsureCache();
		Refresh();
		EventSystem.Instance.Add<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolItemChanged, OnItemChanged);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolFavorChanged, OnFavorChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolItemChanged, OnItemChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolFavorChanged, OnFavorChanged);
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		if (Matches(ESolarSchoolRewardType.PlayerAttr, (int)attr))
		{
			Refresh();
		}
	}

	private void OnItemChanged(int itemId)
	{
		if (Matches(ESolarSchoolRewardType.Item, itemId))
		{
			Refresh();
		}
	}

	private void OnFavorChanged(int roleId)
	{
		if (Matches(ESolarSchoolRewardType.RoleFavor, roleId))
		{
			Refresh();
		}
	}

	private void EnsureCache()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int currentRoundId = SolarSchoolGamePlayModel.Instance.ScratchTicketData.CurrentRoundId;
		if (currentRoundId != CachedRoundId)
		{
			Nullable scratchTicket = SolarSchoolConfig.Instance.GetScratchTicket(currentRoundId);
			if (scratchTicket.HasValue)
			{
				SolarSchoolScratchTicketCo value = scratchTicket.Value;
				Cost1 = ReadCost(value.CostId1);
				value = scratchTicket.Value;
				Cost2 = ReadCost(value.CostId2);
				CachedRoundId = currentRoundId;
			}
		}
	}

	private (ESolarSchoolRewardType type, int id) ReadCost(int costId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable reward = SolarSchoolConfig.Instance.GetReward(costId);
		if (!reward.HasValue)
		{
			return (type: ESolarSchoolRewardType.Item, id: -1);
		}
		SolarSchoolReward value = reward.Value;
		int rewardType = value.RewardType;
		value = reward.Value;
		return (type: (ESolarSchoolRewardType)rewardType, id: value.TargetId);
	}

	private bool Matches(ESolarSchoolRewardType changedType, int changedId)
	{
		if (Cost1.type != changedType || Cost1.id != changedId)
		{
			if (Cost2.type == changedType)
			{
				return Cost2.id == changedId;
			}
			return false;
		}
		return true;
	}

	public void Refresh()
	{
		string text;
		int num;
		(text, num) = GetTextureAndCount(Cost1.type, Cost1.id);
		if (text != null && num > 0)
		{
			SetTextureByPath(text, GetTexture(3));
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.SetText(num.ToString(), true);
			}
			return;
		}
		(text, num) = GetTextureAndCount(Cost2.type, Cost2.id);
		if (text != null)
		{
			SetTextureByPath(text, GetTexture(3));
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				text3.SetText(num.ToString(), true);
			}
		}
	}

	private (string? texturePath, int count) GetTextureAndCount(ESolarSchoolRewardType type, int id)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		switch (type)
		{
		case ESolarSchoolRewardType.PlayerAttr:
		{
			Nullable val = SolarSchoolConfig.Instance.TryGetAttrByType(instance.ActivityId, id);
			if (!val.HasValue)
			{
				return (texturePath: null, count: -1);
			}
			SolarSchoolAttr value2 = val.Value;
			return (texturePath: value2.YellowIconSmall, count: instance.PlayerData.GetAttr((ESolarSchoolSecondAttr)id));
		}
		case ESolarSchoolRewardType.Item:
		{
			Nullable item = SolarSchoolConfig.Instance.GetItem(id);
			if (!item.HasValue)
			{
				return (texturePath: null, count: -1);
			}
			SolarSchoolItem value = item.Value;
			string icon = value.Icon;
			SolarSchoolInventoryData inventoryData = instance.InventoryData;
			value = item.Value;
			return (texturePath: icon, count: inventoryData.GetItemCount(value.Id));
		}
		case ESolarSchoolRewardType.RoleFavor:
			return (texturePath: null, count: -1);
		default:
			return (texturePath: null, count: -1);
		}
	}

	private void OnBtnTipCostClick()
	{
	}
}
