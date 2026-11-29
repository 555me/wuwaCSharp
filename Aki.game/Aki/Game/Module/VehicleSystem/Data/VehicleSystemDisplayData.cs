using Aki.Config;

namespace Aki.Game.Module.VehicleSystem.Data;

public class VehicleSystemDisplayData
{
	public required int FunctionId { get; init; }

	public required string TitleTextId { get; init; }

	public required int AccessPath { get; init; }

	public required string IconPath { get; init; }

	public required string CardBasePath { get; init; }

	public required string CardGhostPath { get; init; }

	public required string BackgroundWireframePath { get; init; }

	public static int Comparison(VehicleSystemDisplayData x, VehicleSystemDisplayData y)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		VehicleEntry value = VehicleSystemConfig.Instance.GetVehicleEntryConfig(x.FunctionId).Value;
		int displayPriority = value.DisplayPriority;
		value = VehicleSystemConfig.Instance.GetVehicleEntryConfig(y.FunctionId).Value;
		int displayPriority2 = value.DisplayPriority;
		if (displayPriority != displayPriority2)
		{
			return displayPriority - displayPriority2;
		}
		return x.FunctionId - y.FunctionId;
	}
}
