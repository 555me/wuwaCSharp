using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotAvgMoveComponentPlayContext : IPlotAvgMoveComponentPlayContext
{
	public IPlotAvgCharacterMove? AvgCharacter { get; set; }

	public float StartPosition { get; set; }

	public float EndPosition { get; set; }

	public LTweenEase Ease
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float Duration { get; set; }
}
