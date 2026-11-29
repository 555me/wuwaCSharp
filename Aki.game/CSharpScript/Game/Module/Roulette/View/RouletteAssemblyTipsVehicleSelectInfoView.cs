using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View;

public class RouletteAssemblyTipsVehicleSelectInfoView : UiViewBase
{
	private class EInfoViewDefine
	{
		public const int BtnCloseMask = 0;

		public const int SprIcon = 1;

		public const int TxtTitle = 2;

		public const int PnlMutiLayout = 3;

		public const int PnlAreaTag = 4;

		public const int SvDesc = 5;

		public const int TxtDesc = 6;
	}

	private RouletteAssemblyTipsVehicleSelectItem? VehicleSelectItem;

	private GenericLayout<RouletteAssemblyTipsVehicleUsableAreaItem, string>? UsableAreaLayout;

	private int? CurrentVehicleId;

	public RouletteAssemblyTipsVehicleSelectInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIMultiTemplateLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickCloseBtn)) };
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UsableAreaLayout = new GenericLayout<RouletteAssemblyTipsVehicleUsableAreaItem, string>((UUILayoutBase)(object)GetMultiTemplateLayout(3), () => new RouletteAssemblyTipsVehicleUsableAreaItem());
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		if (UsableAreaLayout != null)
		{
			UsableAreaLayout.ClearChildren();
			UsableAreaLayout = null;
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		VehicleSelectItem = OpenParam as RouletteAssemblyTipsVehicleSelectItem;
		int num = RouletteModel.Instance.OwnedVehicleIds[VehicleSelectItem.GridIndex];
		CurrentVehicleId = num;
		ExploreTools value = ConfigExploreToolsByPhantomSkillId.GetConfig(num, true).Value;
		SetSpriteByPath(value.Icon, GetSprite(1), setSize: false);
		GetText(2).ShowTextNew(value.Name);
		GetText(6).ShowTextNew(value.CurrentSkillInfo);
		List<string> vehicleUsableArea = RouletteModel.Instance.GetVehicleUsableArea(num);
		UsableAreaLayout?.RefreshByData(vehicleUsableArea);
	}

	protected override void OnAfterShow()
	{
		if (CurrentVehicleId.HasValue)
		{
			RouletteModel.Instance.RemoveVehicleNew(CurrentVehicleId.Value);
		}
	}

	private void OnClickCloseBtn()
	{
		DoCloseMe();
	}

	protected void DoCloseMe()
	{
		CloseMe();
	}
}
