using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSetTitle : SyncGridProxyAbstract<RhythmShipSetData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickBtn)) };
	}

	public override void Refresh(RhythmShipSetData data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Text);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(data.Type == ERhythmShipSetDataType.TitleWithBtn);
	}

	private void OnClickBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipSetTipsView);
	}
}
