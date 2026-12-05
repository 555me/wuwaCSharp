using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleTechTreeDetailView : UiViewBase
{
	private class EMotorTechTreeDetailComponent
	{
		public const int CaptionItem = 0;

		public const int TexIcon = 1;

		public const int TxtAttr = 2;

		public const int Layout = 3;
	}

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<MotorcycleTechTreeListScrollItem, IMotorTechOverviewData>? Layout;

	public MotorcycleTechTreeDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout))
		};
	}

	protected override void OnStart()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseBtnClick);
		Layout = new GenericLayout<MotorcycleTechTreeListScrollItem, IMotorTechOverviewData>((UUILayoutBase)(object)GetVerticalLayout(3), InitListItem);
		int? num = OpenParam as int?;
		if (!num.HasValue)
		{
			return;
		}
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(num.Value);
		if (!motorTechTreeConfig.HasValue)
		{
			return;
		}
		MotorTechTree value = motorTechTreeConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		value = motorTechTreeConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		List<IMotorTechOverviewData> list = new List<IMotorTechOverviewData>();
		foreach (MotorTech motorTechConfig3 in MotorConfig.Instance.GetMotorTechConfigList(num.Value))
		{
			MotorTech current = motorTechConfig3;
			MotorTechTreeNode techNodeById = MotorcycleDevelopModel.Instance.GetTechNodeById(current.Id);
			if (techNodeById != null && techNodeById.Status == EMotorTechTreeNodeStatus.Activated)
			{
				MotorTechOverviewData item = new MotorTechOverviewData
				{
					TechId = current.Id,
					Level = techNodeById.NodeLevel
				};
				list.Add(item);
			}
		}
		list.Sort((IMotorTechOverviewData a, IMotorTechOverviewData b) =>
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(a.TechId);
			Nullable motorTechConfig2 = MotorConfig.Instance.GetMotorTechConfig(b.TechId);
			MotorTech value2 = motorTechConfig.Value;
			int detailOrder = value2.DetailOrder;
			value2 = motorTechConfig2.Value;
			return detailOrder - value2.DetailOrder;
		});
		Layout.RefreshByData(list);
	}

	private MotorcycleTechTreeListScrollItem InitListItem()
	{
		return new MotorcycleTechTreeListScrollItem();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
