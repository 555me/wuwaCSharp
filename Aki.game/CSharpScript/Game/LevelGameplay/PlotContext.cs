using System;

namespace CSharpScript.Game.LevelGamePlay;

public class PlotContext : GeneralContext
{
	public long FlowIncId;

	public PlotContext()
	{
		Type = EGeneralContextType.Plot;
	}

	public override void Reset()
	{
		FlowIncId = 0L;
	}

	public static PlotContext Create(long flowIncId, Nullable subType = null)
	{
		PlotContext obj = GeneralContext.GetObj(EGeneralContextType.Plot, subType, () => new PlotContext()) as PlotContext;
		obj.FlowIncId = flowIncId;
		return obj;
	}
}
