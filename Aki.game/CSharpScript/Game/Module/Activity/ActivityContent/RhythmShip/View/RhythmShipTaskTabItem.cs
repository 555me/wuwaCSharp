using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RhythmShipTaskTabItem : GridProxyAbstract<int>
{
	public int TabId;

	public Action<int, UUIExtendToggle>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(0, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (TabId > 0)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RhythmShipTaskTab, GetItem(2), TabId);
		}
		TabId = data;
		Nullable rhythmShipTaskTabById = RhythmShipConfig.Instance.GetRhythmShipTaskTabById(TabId);
		if (rhythmShipTaskTabById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RhythmTaskTab value = rhythmShipTaskTabById.Value;
			instance.SetLocalTextNew(text, value.TabName);
			RedDotController.Instance.BindRedDot(ERedDotName.RhythmShipTaskTab, GetItem(2), null, TabId);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		OnClickToggleCallBack?.Invoke(TabId, GetExtendToggle(0));
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RhythmShipTaskTab, GetItem(2), TabId);
	}
}
