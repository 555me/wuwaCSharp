using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class VisionNewRecommendFetterItem : GridProxyAbstract<VisionFetterRecommendInfo>
{
	private enum EComp
	{
		Toggle,
		ElementLayout,
		UsageText
	}

	private GenericLayout<FetterIconItem, IVisionNewRecommendFetterItemData>? ElementLayout;

	public Action<int>? OnSelectedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUILayoutBase)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnStart()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		extendToggle.bLockStateOnSelect = true;
		ElementLayout = new GenericLayout<FetterIconItem, IVisionNewRecommendFetterItemData>(GetLayoutBase(1), InitElementItem);
	}

	private FetterIconItem InitElementItem()
	{
		return new FetterIconItem();
	}

	public override void Refresh(VisionFetterRecommendInfo data, bool isSelected, int gridIndex)
	{
		ElementLayout.RefreshByData(data.BuildFetterItemDataList());
		RefreshUsage(data.GetUsageText());
	}

	private void RefreshUsage(string txt)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(txt, true);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSelectedCallback?.Invoke(GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelected: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelected: false, fireEvent);
	}

	private void SetToggleState(bool isSelected, bool fireEvent = false)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
		}
	}

	public override object GetKey(VisionFetterRecommendInfo data, int displayIndex)
	{
		return data.GetPlanId();
	}
}
