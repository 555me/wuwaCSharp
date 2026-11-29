using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRewardTabItem : GridProxyAbstract<TrapDefenseRewardTabData>
{
	private class EComponentDefine
	{
		public const int TogSelf = 0;

		public const int TextTitle = 1;

		public const int TextProgress = 2;

		public const int TextureFinished = 3;

		public const int ItemRedDot = 4;
	}

	private TrapDefenseRewardTabData Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		TrapDefenseModel.Instance.ViewModelReward.RegisterOnSelectRewardTypeChange(OnSelectedTypeChange);
		EventSystem.Instance.Add(EEventName.RedDotUpdateTrapDefenseLimitReward, (Action)OnRedDotUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateTrapDefenseLimitReward, (Action)OnRedDotUpdate);
		TrapDefenseModel.Instance.ViewModelReward.UnregisterOnSelectRewardTypeChange(OnSelectedTypeChange);
	}

	public override void Refresh(TrapDefenseRewardTabData data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			Data = data;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.GetTitle());
			GetText(2).SetText(data.GetProgressText(), true);
			((UUIItem)GetTexture(3)).SetUIActive(data.IsFinished());
			GetItem(4).SetUIActive(data.HasRedDot());
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState((EToggleState)1, fireEvent);
		TrapDefenseModel instance = TrapDefenseModel.Instance;
		if (instance.ViewModelReward.CurSelectRewardType != Data.Type)
		{
			instance.ViewModelReward.SetCurSelectRewardType(Data.Type);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState((EToggleState)0, fireEvent);
	}

	private void SetToggleState(EToggleState state, bool fireEvent)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(state, fireEvent, false, false);
		}
	}

	private void OnClick(EToggleState state)
	{
		OnSelected(fireEvent: false);
	}

	private void OnSelectedTypeChange(ETrapDefenseRewardType type)
	{
		if (Data != null && type != Data.Type)
		{
			OnDeselected(fireEvent: false);
		}
	}

	private void OnRedDotUpdate()
	{
		if (Data != null)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(Data.HasRedDot());
			}
		}
	}
}
