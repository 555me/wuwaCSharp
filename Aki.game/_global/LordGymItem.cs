using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordGymItem : UiPanelBase, IGridProxy<int>
{
	private class EChildType
	{
		public const int LordToggle = 0;

		public const int LevelText = 1;

		public const int IconSprite = 2;

		public const int LockItem = 3;

		public const int FinishItem = 4;
	}

	private int LordId = -1;

	private Action<int>? OnClickBack;

	private readonly Func<int, bool>? LordCanExecuteChange;

	private UUIExtendToggle? LordToggle;

	public IScrollViewDelegate<IGridProxy<int>, int>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public LordGymItem(Action<int> onClickBack, Func<int, bool> lordCanExecuteChange)
	{
		OnClickBack = onClickBack;
		LordCanExecuteChange = lordCanExecuteChange;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickLordBtn)) };
	}

	protected override void OnStart()
	{
		LordToggle = GetExtendToggle(0);
		LordToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		OnClickBack = null;
		LordId = -1;
	}

	public void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		RefreshByLordId(data);
		LordToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		LordToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public void OnDeselected(bool fireEvent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		LordToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	public object GetKey(int data, int gridIndex)
	{
		return LordId;
	}

	public void RefreshByLordId(int lordId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		LordId = lordId;
		GetItem(3).SetUIActive(!LordGymModel.Instance.GetLordGymIsUnLock(LordId) || !LordGymModel.Instance.GetLastGymFinish(LordId));
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(LordId);
		if (lordGymConfig.HasValue)
		{
			LordGym value = lordGymConfig.Value;
			GetItem(4).SetUIActive(!ExchangeRewardModel.Instance.GetRewardIfCanExchange(value.RewardId));
			SetSpriteByPath(value.IconPath, GetSprite(2), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), value.GymTitle);
		}
	}

	private void OnClickLordBtn(EToggleState toggleState)
	{
		if (OnClickBack != null)
		{
			OnClickBack(LordId);
		}
	}

	private bool CanExecuteChange()
	{
		if (LordCanExecuteChange != null)
		{
			return LordCanExecuteChange(LordId);
		}
		return true;
	}
}
