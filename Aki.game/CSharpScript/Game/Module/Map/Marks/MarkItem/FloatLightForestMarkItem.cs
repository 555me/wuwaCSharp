using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class FloatLightForestMarkItem : ConfigMarkItem
{
	public override bool IsStreaming { get; set; }

	public FloatLightForestMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource? trackSource = null)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.FloatLightForestMarkItemView;
	}

	protected override FloatLightForestMarkItemView CreateView()
	{
		return new FloatLightForestMarkItemView(this);
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}
}
