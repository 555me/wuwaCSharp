using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSettlementView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private GenericLayout<RhythmShipSettlementItem, (int, int)>? RhythmItemLayout;

	private ERhythmShipPlanetType PlanetType = ERhythmShipPlanetType.Normal;

	private int PlanetId;

	private int LevelId;

	private int SubLevelId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIGridLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(12, new Action(OnClickRestartBtn)),
			(13, new Action(OnClickGoOnGameBtn))
		};
	}

	protected override void OnStart()
	{
		RhythmItemLayout = new GenericLayout<RhythmShipSettlementItem, (int, int)>((UUILayoutBase)(object)GetGridLayout(7), () => new RhythmShipSettlementItem());
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected I4, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected I4, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Invalid comparison between Unknown and I4
		IRhythmShipSettlementViewData rhythmShipSettlementViewData = OpenParam as IRhythmShipSettlementViewData;
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(rhythmShipSettlementViewData.SubLevelId);
		if (!rhythmShipSubLevelById.HasValue)
		{
			return;
		}
		SubLevelId = rhythmShipSettlementViewData.SubLevelId;
		RhythmShipConfig instance = RhythmShipConfig.Instance;
		RhythmSubLevel value = rhythmShipSubLevelById.Value;
		Nullable rhythmShipLevelById = instance.GetRhythmShipLevelById(value.LevelId);
		if (!rhythmShipLevelById.HasValue)
		{
			return;
		}
		value = rhythmShipSubLevelById.Value;
		LevelId = value.LevelId;
		RhythmShipLevel value2 = rhythmShipLevelById.Value;
		PlanetId = value2.Planet;
		RhythmShipConfig instance2 = RhythmShipConfig.Instance;
		value2 = rhythmShipLevelById.Value;
		RhythmShipPlanet value3 = instance2.GetRhythmShipPlanetById(value2.Planet).Value;
		PlanetType = (ERhythmShipPlanetType)value3.Type;
		value2 = rhythmShipLevelById.Value;
		SetTextureByPath(value2.DesTexture, GetTexture(0));
		RhythmShipRank rank = rhythmShipSettlementViewData.Payload.Rank;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(RhythmShipDefine.rhythmShipLevelRatingBgTexture[(int)rank]);
		SetTextureByPath(resourcePath, GetTexture(4));
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(RhythmShipDefine.rhythmShipLevelRatingSettlementTexture[(int)rank]);
		SetTextureByPath(resourcePath2, GetTexture(5));
		GetItem(6).SetUIActive((int)rank >= 3);
		GetText(1).SetText(rhythmShipSettlementViewData.Payload.Score.ToString(), true);
		GetText(9).SetText(rhythmShipSettlementViewData.Payload.Completion / 100 + "%", true);
		GetText(10).SetText(rhythmShipSettlementViewData.Payload.MaxCombo.ToString(), true);
		Dictionary<int, RhythmSubLevelPb>? subLevelInfoMapBySubLevelId = RhythmShipModel.Instance.GetSubLevelInfoMapBySubLevelId(rhythmShipSettlementViewData.SubLevelId);
		RhythmSubLevelPb value4 = null;
		subLevelInfoMapBySubLevelId?.TryGetValue(rhythmShipSettlementViewData.SubLevelId, out value4);
		int? num = ((value4 != null) ? new int?(value4.BestScore) : ((int?)null));
		if (num.HasValue && num.Value != 0)
		{
			GetText(11).SetText(num.Value.ToString(), true);
		}
		else
		{
			GetText(11).SetText("----", true);
		}
		GetItem(2).SetUIActive(rhythmShipSettlementViewData.Payload.Score >= num.GetValueOrDefault());
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<ERhythmShipSettlementType, int> item in rhythmShipSettlementViewData.SettlementItemMap)
		{
			list.Add(((int)item.Key, item.Value));
		}
		RhythmItemLayout?.RefreshByData(list);
	}

	private void OnClickRestartBtn()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
	}

	private void OnClickGoOnGameBtn()
	{
		RhythmShipChoseLevelViewData param = new RhythmShipChoseLevelViewData
		{
			OpenShowType = PlanetType,
			PlanetId = PlanetId,
			LevelId = LevelId,
			SubLevelId = SubLevelId
		};
		UiManager.Instance.OpenView(EUiViewName.RhythmShipChoseLevelView, param);
		CloseMe();
	}
}
