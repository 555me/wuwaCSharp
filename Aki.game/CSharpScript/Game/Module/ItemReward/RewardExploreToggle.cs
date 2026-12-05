using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreToggle : UiPanelBase
{
	private class EChildType
	{
		public const int TitleText = 0;

		public const int StateToggle = 1;
	}

	private UUIExtendToggle? StateToggle;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		StateToggle = GetExtendToggle(1);
	}

	protected override void OnBeforeDestroy()
	{
		StateToggle = null;
	}

	public void Refresh(IRewardExploreToggle toggleData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		StateToggle.SetToggleState((EToggleState)(toggleData.DefaultOn ? 1 : 0), false, false, false);
		if (toggleData.OnToggleClick != null)
		{
			StateToggle.OnStateChange.Add(toggleData.OnToggleClick);
		}
		if (!StringUtils.IsEmpty(toggleData.DescriptionTextId))
		{
			SetTitleText(toggleData.DescriptionTextId);
		}
	}

	private void SetTitleText(string titleTextId)
	{
		if (!StringUtils.IsEmpty(titleTextId))
		{
			UUIText text = GetText(0);
			LguiUtil.Instance.SetLocalTextNew(text, titleTextId);
		}
	}

	public Nullable GetToggleState()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? stateToggle = StateToggle;
		if (stateToggle == null)
		{
			return null;
		}
		return stateToggle.GetToggleState();
	}
}
