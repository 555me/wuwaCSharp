using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleMainContentItem : GridProxyAbstract<ChronicleContentData>
{
	private enum EItemChildType
	{
		BtnOption,
		Icon,
		Name,
		Number
	}

	private ChronicleContentData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(ChronicleContentData data, bool isSelected, int gridIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		WanderingTrailsContent contentConfig = data.ContentConfig;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), contentConfig.Name);
		UUISprite sprite = GetSprite(1);
		SetSpriteByPath(contentConfig.Icon, sprite, setSize: false);
		RefreshProgress(data);
	}

	public override object GetKey(ChronicleContentData data, int displayIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		int zoneId = data.ZoneId;
		WanderingTrailsContent contentConfig = data.ContentConfig;
		return (zoneId, contentConfig.Id);
	}

	private void OnClick()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			ChronicleController instance = ChronicleController.Instance;
			int zoneId = Data.ZoneId;
			WanderingTrailsContent contentConfig = Data.ContentConfig;
			instance.ReportContentClick(zoneId, contentConfig.Id);
			switch (Data.ContentType)
			{
			case EChronicleContentType.Branch:
				ChronicleController.Instance.OpenBranchView(Data.ZoneId);
				break;
			case EChronicleContentType.Exploration:
				ChronicleController.Instance.OpenExploreView(Data.ZoneId);
				break;
			case EChronicleContentType.Enemy:
				ChronicleController.Instance.OpenBossChallengeView(Data.ZoneId);
				break;
			case EChronicleContentType.FunFact:
				ChronicleController.Instance.OpenFunFactView(Data.ZoneId);
				break;
			case EChronicleContentType.RegionalGameplay:
				break;
			}
		}
	}

	private void RefreshProgress(ChronicleContentData data)
	{
		UUIText text = GetText(3);
		ChronicleModel instance = ChronicleModel.Instance;
		if (data.ContentType == EChronicleContentType.Exploration)
		{
			int? explorationPercent = instance.GetExplorationPercent(data.ZoneId);
			((UUIItem)text).SetUIActive(explorationPercent.HasValue);
			if (explorationPercent.HasValue)
			{
				text.SetText($"<color=#e1d09d>{explorationPercent.Value}%</color>", true);
			}
			return;
		}
		int? num = instance.GetContentCompletedCount(data.ZoneId, data.ContentType);
		if (data.ContentType == EChronicleContentType.Enemy && GameModeModel.Instance.IsMulti)
		{
			num = null;
		}
		int? num2 = data.ContentType switch
		{
			EChronicleContentType.Branch => instance.GetVisibleBranchGroupCount(data.ZoneId), 
			EChronicleContentType.FunFact => instance.GetVisibleFunFactCount(data.ZoneId), 
			_ => data.TotalCount, 
		};
		((UUIItem)text).SetUIActive(num.HasValue && num2.HasValue);
		if (num.HasValue && num2.HasValue)
		{
			text.SetText($"<color=#e1d09d>{num.Value}</color><color=#a7a7a7>/{num2.Value}</color>", true);
		}
	}
}
