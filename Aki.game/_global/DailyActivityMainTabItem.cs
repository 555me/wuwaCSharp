using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DailyActivityMainTabItem : GridProxyAbstract<DailyActivityDefine.IDailyActivityMainTabData>
{
	private enum EComponent
	{
		Toggle,
		IconSprite,
		NameText,
		FinishItem,
		RedDot
	}

	private DailyActivityDefine.EDailyActivityMainTab TabType = DailyActivityDefine.EDailyActivityMainTab.Daily;

	private ERedDotName? BoundRedDotName;

	public Action<DailyActivityDefine.EDailyActivityMainTab>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(DailyActivityDefine.IDailyActivityMainTabData data, bool isSelected, int gridIndex)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		TabType = data.TabType;
		Nullable activityTabByType = WeeklyChallengeConfig.Instance.GetActivityTabByType((int)data.TabType);
		if (activityTabByType.HasValue)
		{
			UUIText? text = GetText(2);
			ActivityTab value = activityTabByType.Value;
			text.ShowTextNew(value.Tag);
		}
		SetToggleState(isSelected);
		GetItem(3).SetUIActive(data.IsFinished);
		RebindRedDot(data.TabType);
	}

	private void RebindRedDot(DailyActivityDefine.EDailyActivityMainTab tab)
	{
		ERedDotName eRedDotName = ((tab == DailyActivityDefine.EDailyActivityMainTab.Daily) ? ERedDotName.AdventureDailyActivityTabDaily : ERedDotName.AdventureDailyActivityTabWeekly);
		if (BoundRedDotName != eRedDotName)
		{
			UnbindRedDot();
			RedDotController.Instance.BindRedDot(eRedDotName, GetItem(4));
			BoundRedDotName = eRedDotName;
		}
	}

	private void UnbindRedDot()
	{
		if (BoundRedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(BoundRedDotName.Value);
			BoundRedDotName = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnbindRedDot();
	}

	public override object GetKey(DailyActivityDefine.IDailyActivityMainTabData data, int displayIndex)
	{
		return data.TabType;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isChecked: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isChecked: false);
	}

	private void SetToggleState(bool isChecked)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isChecked ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnToggleCallBack?.Invoke(TabType);
		}
	}
}
