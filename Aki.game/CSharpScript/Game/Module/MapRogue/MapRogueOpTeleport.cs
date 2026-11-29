using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpTeleport : MapRogueOp
{
	public override int StepSize { get; set; } = 1;

	public MapRogueOpTeleport()
	{
		ExecuteInMapView = true;
		ExecuteAfterMapViewShow = true;
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
		defaultInterpolatedStringHandler.AppendLiteral("[Teleport] IncId:");
		defaultInterpolatedStringHandler.AppendFormatted(IncId);
		defaultInterpolatedStringHandler.AppendLiteral(" GridId:");
		MapTeleportByLocationOp mapTeleportByLocationOp = Data.MapTeleportByLocationOp;
		defaultInterpolatedStringHandler.AppendFormatted((mapTeleportByLocationOp != null) ? new int?(mapTeleportByLocationOp.GridIndex) : ((int?)null));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		Execute(gameInfo);
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		MapTeleportByLocationOp mapTeleportByLocationOp = Data.MapTeleportByLocationOp;
		if (mapTeleportByLocationOp != null)
		{
			List<int> list = new List<int>();
			list.AddRange((IEnumerable<int>)mapTeleportByLocationOp.Grids);
			UniTaskExtensions.ContinueWith(gameInfo.TeleportFlow(mapTeleportByLocationOp.GridIndex, list), (Action)(() =>
			{
				Execute(gameInfo);
			}));
		}
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}
}
