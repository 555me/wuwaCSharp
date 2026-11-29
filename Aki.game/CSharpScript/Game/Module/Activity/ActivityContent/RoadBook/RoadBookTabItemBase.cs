using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookTabItemBase : UiPanelBase
{
	protected RoadBookAreaData? Data;

	protected int Index;

	public Action<RoadBookAreaData, int>? SelectedCallBack;

	protected ActivityRoadBookData ActivityBaseData;

	public RoadBookTabItemBase(ActivityRoadBookData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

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
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleSelectOn)) };
	}

	private void OnToggleSelectOn(EToggleState toggleState)
	{
		if (Data != null)
		{
			SelectedCallBack?.Invoke(Data, Index);
		}
	}

	public void SetToggleState(bool bOn, bool bFireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bOn ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, bFireEvent, false, false);
	}

	public virtual void RefreshByData(RoadBookAreaData data, int index)
	{
		Data = data;
		Index = index;
	}
}
