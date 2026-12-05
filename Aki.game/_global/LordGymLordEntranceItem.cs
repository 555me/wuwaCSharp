using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class LordGymLordEntranceItem : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int NameText = 0;

		public const int StarLayout = 1;

		public const int LordTexture = 2;

		public const int ItemToggle = 3;
	}

	private int LordEntranceId;

	public Action<int>? OnToggleClick;

	public Func<int, bool>? CanExecuteChangeCallBack;

	private GenericLayout<LordGymLordStarItem, bool>? StarLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIExtendToggle))
		};
		if (OnToggleClick != null)
		{
			BtnBindInfo = new List<(int, Delegate)> { (3, new Action<EToggleState>(CallBack)) };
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
			UUIExtendToggle? extendToggle = GetExtendToggle(3);
			if (extendToggle != null)
			{
				extendToggle.CanExecuteChange.Bind((Func<bool>)(() => CanExecuteChangeCallBack?.Invoke(GridIndex) ?? true));
			}
		}
		StarLayout = new GenericLayout<LordGymLordStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateStarItem);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		LordEntranceId = data;
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(LordEntranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return;
		}
		LordGymEntrance value = lordGymEntranceConfig.Value;
		int[] array = value.LordGymList();
		if (array.Length == 0)
		{
			return;
		}
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(array[0]);
		if (!lordGymConfig.HasValue)
		{
			return;
		}
		LordGym value2 = lordGymConfig.Value;
		if (value2.MonsterListLength == 0)
		{
			return;
		}
		Nullable config = ConfigMonsterInfoById.GetConfig(value2.MonsterList(0), true);
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			MonsterInfo value3 = config.Value;
			instance.SetLocalTextNew(text, value3.Name);
			value3 = config.Value;
			SetTextureByPath(value3.BigIcon, GetTexture(2));
			List<bool> list = new List<bool>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(LordGymModel.Instance.GetLordGymIsFinish(array[i]));
			}
			StarLayout?.RefreshByData(list);
			EToggleState val = (EToggleState)(isSelected ? 1 : 0);
			UUIExtendToggle? extendToggle = GetExtendToggle(3);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(val, false, false, false);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private LordGymLordStarItem CreateStarItem()
	{
		return new LordGymLordStarItem();
	}

	public int GetLordEntranceId()
	{
		return LordEntranceId;
	}
}
