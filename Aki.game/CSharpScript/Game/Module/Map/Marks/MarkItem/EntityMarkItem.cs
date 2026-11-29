using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class EntityMarkItem : ConfigMarkItem
{
	public override int MapId
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (MarkType != EMarkType.SoundBox)
			{
				MapMark value = MarkConfig.Value;
				return value.MapId;
			}
			return MapModel.Instance.CurrentMapConfigId;
		}
	}

	public EntityMarkItem(int markId, MapMark markConfig, UUIItem parent, TTrackTarget trackTarget, EMapType mapType, float markScale)
		: base(markId, markConfig, parent, mapType, markScale, ETrackSource.MapMark)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TrackTarget = trackTarget;
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.EntityMarkItemView;
	}

	protected override CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView CreateView()
	{
		return new EntityMarkItemView(this);
	}

	protected override void InitPosition()
	{
		if (TrackTarget == null)
		{
			SetTrackData(MapModel.Instance.GetConfigMarkTrackTarget(MarkId));
		}
		UpdateVisibleRelativeState();
	}

	public override bool CheckCanShowView()
	{
		if (!(TrackTarget is TTrackTarget_Int))
		{
			return base.CheckCanShowView();
		}
		if (!CreatureModel.Instance.CheckEntityVisible((TTrackTarget_Int)TrackTarget))
		{
			return false;
		}
		return base.CheckCanShowView();
	}
}
