using System;
using System.Collections.Generic;
using UnrealEngine;

public class SurvivorsTabMainTabItem : CommonTabItemBase
{
	private ETabState CachedState;

	private int CachedUnlockWave = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(ToggleClick)) };
	}

	protected override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
	}

	public void RefreshTabState(ETabState state)
	{
		CachedState = state;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(state == ETabState.Lock);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(state == ETabState.Normal);
		}
		UUIItem? item3 = GetItem(0);
		if (item3 != null)
		{
			item3.SetUIActive(state == ETabState.None);
		}
	}

	public void RefreshLevel(int level)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "SurvivorsCombat_Lv", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
	}

	public void RefreshUnlockWave(int unlockWave)
	{
		CachedUnlockWave = unlockWave;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "SurvivorsWeaponAttribute_WaveUnlockButton", new _003C_003Ez__ReadOnlySingleElementList<object>(unlockWave));
	}

	public void SetTextById(string textId)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.ShowTextNew(textId);
		}
	}

	public void RefreshInfo(string iconPath, int level)
	{
		RefreshLevel(level);
		SetTextureByPath(iconPath, GetTexture(2));
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			switch (CachedState)
			{
			case ETabState.Normal:
				SelectedCallBack?.Invoke(GridIndex);
				break;
			case ETabState.None:
				SetForceSwitch((EToggleState)0);
				ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsCombat_WeaponNoUsed");
				break;
			case ETabState.Lock:
				SetForceSwitch((EToggleState)0);
				ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsWeaponAttribute_WaveUnlockTips", CachedUnlockWave);
				break;
			}
		}
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState(state, bFire, false, false);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(1);
	}
}
