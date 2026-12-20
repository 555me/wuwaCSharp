using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterNpcItem : UiPanelBase
{
	private enum EComponents
	{
		TogSelf,
		TexIcon,
		ArtDoneTextNum,
		PnlDone,
		PnlRecomended,
		PnlInCd,
		PnlDefault,
		ArtDefaultTextNum
	}

	private int MonsterId;

	private Action<int>? OnSelect;

	private UUIExtendToggle? Toggle => GetExtendToggle(0);

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickTogSelf));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle.bLockStateOnSelect = false;
		EventSystem.Instance.Add(EEventName.RedNameMonsterCycleRefresh, (Delegate)new Action<int[]>(OnCycleStateChange));
	}

	protected override void OnDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RedNameMonsterCycleRefresh, (Delegate)new Action<int[]>(OnCycleStateChange));
	}

	public void DataInit(int monsterId, bool isRecommended, Action<int> onSelect)
	{
		MonsterId = monsterId;
		OnSelect = onSelect;
		RefreshView(isRecommended);
	}

	private void RefreshView(bool isRecommended)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(MonsterId);
		if (redNameMonsterConfig.HasValue)
		{
			RedNameMonster value = redNameMonsterConfig.Value;
			int monsterAreaOrder = RedNameMonsterUtil.GetMonsterAreaOrder(value.AreaId, MonsterId);
			UUIArtText? artText = GetArtText(2);
			if (artText != null)
			{
				artText.SetText(monsterAreaOrder.ToString());
			}
			UUIArtText? artText2 = GetArtText(7);
			if (artText2 != null)
			{
				artText2.SetText(monsterAreaOrder.ToString());
			}
			value = redNameMonsterConfig.Value;
			string iconPath = value.IconPath;
			if (!string.IsNullOrEmpty(iconPath))
			{
				TrySetTextureByPath(iconPath, GetTexture(1));
			}
			RefreshState(isRecommended);
		}
	}

	private void RefreshState(bool isRecommended)
	{
		ERedNameMonsterViewState monsterViewState = RedNameMonsterUtil.GetMonsterViewState(MonsterId);
		bool flag = (monsterViewState & ERedNameMonsterViewState.Checked) != 0;
		bool uIActive = (monsterViewState & ERedNameMonsterViewState.InCd) != 0;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(isRecommended);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIArtText? artText = GetArtText(2);
		if (artText != null)
		{
			((UUIItem)artText).SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(!flag);
		}
		UUIArtText? artText2 = GetArtText(7);
		if (artText2 != null)
		{
			((UUIItem)artText2).SetUIActive(!flag);
		}
	}

	public int GetMonsterId()
	{
		return MonsterId;
	}

	public void SetChecked(bool isChecked)
	{
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.SetToggleStateForce((EToggleState)(isChecked ? 1 : 0), false, false, false);
		}
	}

	private void OnClickTogSelf(EToggleState state)
	{
		SetChecked(isChecked: true);
		OnSelect?.Invoke(MonsterId);
	}

	private void OnCycleStateChange(int[] monsterIds)
	{
		if (MonsterId > 0 && RedNameMonsterUtil.ShouldRefreshMonster(monsterIds, MonsterId))
		{
			RefreshState(RedNameMonsterUtil.GetRecommendedMonsterId() == MonsterId);
		}
	}
}
