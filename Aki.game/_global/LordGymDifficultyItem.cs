using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class LordGymDifficultyItem : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int LordToggle = 0;

		public const int LevelText = 1;

		public const int LockItem = 2;

		public const int FinishItem = 3;

		public const int RedDotItem = 4;
	}

	private int LordId = -1;

	public Action<int>? OnToggleClick;

	public Func<int, bool>? CanExecuteChangeCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		if (OnToggleClick != null)
		{
			BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(CallBack)) };
		}
		void CallBack(EToggleState state)
		{
			OnToggleClick?.Invoke(GridIndex);
		}
	}

	protected override void OnStart()
	{
		if (CanExecuteChangeCallBack != null)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.CanExecuteChange.Bind((Func<bool>)(() => CanExecuteChangeCallBack?.Invoke(GridIndex) ?? true));
			}
		}
		GetItem(4).SetUIActive(false);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		LordId = data;
		bool uIActive = !LordGymModel.Instance.GetLordGymIsUnLock(LordId) || !LordGymModel.Instance.GetLastGymFinish(LordId);
		GetItem(2).SetUIActive(uIActive);
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(LordId);
		if (lordGymConfig.HasValue)
		{
			LordGym value = lordGymConfig.Value;
			bool lordGymIsFinish = LordGymModel.Instance.GetLordGymIsFinish(LordId);
			GetItem(3).SetUIActive(lordGymIsFinish);
			SetLevelText(value);
			EToggleState val = (EToggleState)(isSelected ? 1 : 0);
			GetExtendToggle(0).SetToggleState(val, false, false, false);
		}
	}

	protected virtual void SetLevelText(LordGym config)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), config.GymTitle);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}
}
