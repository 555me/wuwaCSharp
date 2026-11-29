using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrBuildFinishTipView : UiViewBase
{
	public VillageInfrBuildFinishTipView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickMask)) };
	}

	private void OnClickMask()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		IVillageInfrBuildFinishTipParam villageInfrBuildFinishTipParam = OpenParam as IVillageInfrBuildFinishTipParam;
		if (villageInfrBuildFinishTipParam.SelectType == EVillageInfrSelectType.Tree)
		{
			Nullable infrTreeBuild = VillageInfrConfig.Instance.GetInfrTreeBuild(villageInfrBuildFinishTipParam.SelectId);
			GetText(0).ShowTextNew("VillageInfr_TreeTips_Finish1");
			UUIText? text = GetText(1);
			InfrV2TreeBuild value = infrTreeBuild.Value;
			text.ShowTextNew(value.Name);
			GetText(2).ShowTextNew("VillageInfr_TreeTips_Finish2");
			return;
		}
		int selectId = villageInfrBuildFinishTipParam.SelectId;
		Nullable infrLevel = VillageInfrConfig.Instance.GetInfrLevel(selectId);
		GetText(0).ShowTextNew("VillageInfr_VillageTips_Upgrade");
		UUIText? text2 = GetText(1);
		InfrV2Level value2 = infrLevel.Value;
		text2.ShowTextNew(value2.Name);
		if (selectId >= VillageInfrConfig.Instance.GetInfrMaxLevel())
		{
			GetText(2).ShowTextNew("VillageInfr_VillageTips_Highest");
			UUIText? text3 = GetText(2);
			Nullable val = ((UUIItem)GetText(2)).changeColor;
			((UUIItem)text3).SetChangeColor(true, ref val);
		}
		else
		{
			GetText(2).ShowTextNew("VillageInfr_VillageTips_Continue");
		}
	}
}
