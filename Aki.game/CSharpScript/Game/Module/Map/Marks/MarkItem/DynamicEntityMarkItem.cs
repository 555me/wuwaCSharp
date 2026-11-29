using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class DynamicEntityMarkItem : DynamicConfigMarkItem
{
	public DynamicEntityMarkItem(int markId, DynamicMapMark markConfig, UUIItem parent, TTrackTarget trackTarget, EMapType mapType, float markScale)
		: base(markId, markConfig, parent, mapType, markScale)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TrackTarget = trackTarget;
	}

	protected override void OnInitialize()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (MarkConfig.HasValue)
		{
			DynamicMapMark value = MarkConfig.Value;
			if (value.Scale != 0f)
			{
				value = MarkConfig.Value;
				SetConfigScale(value.Scale);
			}
		}
		InitShowCondition();
		UpdateVisibleRelativeState();
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.DynamicEntityMarkItemView;
	}

	protected override DynamicEntityMarkItemView CreateView()
	{
		return new DynamicEntityMarkItemView(this);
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
