using System;
using Aki.Config;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class InfrRoadMarkItem : ConfigMarkItem
{
	public InfrRoadMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override InfrRoadMarkItemView CreateView()
	{
		return new InfrRoadMarkItemView(this);
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.InfrRoadMarkItemView;
	}

	protected override bool IsGamePlayFinishRaw()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		Nullable roadConfigByMarkId = InfrastructureConfig.Instance.GetRoadConfigByMarkId(MarkId);
		InfrastructureModel instance = InfrastructureModel.Instance;
		InfrRoadBuild value = roadConfigByMarkId.Value;
		InfrastructureDefine.IInfrRoadData? roadDataByRoadId = instance.GetRoadDataByRoadId(value.Id);
		if (roadDataByRoadId == null)
		{
			return false;
		}
		return (int)roadDataByRoadId.Status == 2;
	}
}
