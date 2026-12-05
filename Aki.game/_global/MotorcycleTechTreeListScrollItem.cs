using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleTechTreeListScrollItem : GridProxyAbstract<IMotorTechOverviewData>
{
	private class EMotorTreeOverviewItemComponent
	{
		public const int BgItem = 0;

		public const int TexIcon = 1;

		public const int TxtAttr = 2;

		public const int TxtDesc = 3;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	public override void Refresh(IMotorTechOverviewData data, bool isSelected, int gridIndex)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(data.TechId);
		if (motorTechConfig.HasValue)
		{
			MotorTech value = motorTechConfig.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
			value = motorTechConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "MotorBike_CurrentTechTree_TechLevelInfo", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.Level, localTextNew }));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = motorTechConfig.Value;
			instance.SetLocalTextNew(text, value.DescSimple);
		}
		UUIItem item = GetItem(0);
		bool flag = gridIndex % 2 != 0;
		Nullable val = item.changeColor;
		item.SetChangeColor(flag, ref val);
	}
}
