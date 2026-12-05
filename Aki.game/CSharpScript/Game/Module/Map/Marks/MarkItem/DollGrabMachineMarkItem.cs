using System;
using Aki.Config;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class DollGrabMachineMarkItem : ConfigMarkItem
{
	public DollGrabMachineMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.DollGrabMachineMarkItemView;
	}

	protected override CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView CreateView()
	{
		return new DollGrabMachineMarkItemView(this);
	}

	public int GetEntityId()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable markConfig = MarkConfig;
		if (!markConfig.HasValue)
		{
			return 0;
		}
		MapMark valueOrDefault = markConfig.GetValueOrDefault();
		return valueOrDefault.EntityConfigId;
	}

	public override bool IsMarkDisabled()
	{
		return MapModel.Instance.IsMarkHideByServer(MapId, GetEntityId());
	}

	protected override bool IsGamePlayFinishRaw()
	{
		if (!IsMarkDisabled())
		{
			return DollGrabModel.Instance.IsDollGrabMachineDeliveryComplete(MapId, GetEntityId());
		}
		return false;
	}
}
