using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Roulette.View;

public class RouletteAssemblyTipsVehicleSelectItem : LoopScrollSmallItemGrid<ISelectedData>
{
	private int? CurrentVehicleId;

	protected override void OnAddEvents()
	{
		base.OnAddEvents();
		EventSystem.Instance.Add(EEventName.RouletteRefreshNew, (Action)OnRefreshNew);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.RouletteRefreshNew, (Action)OnRefreshNew);
		base.OnRemoveEvents();
	}

	protected override void OnRefresh(ISelectedData data, bool isSelected, int gridIndex)
	{
		CurrentVehicleId = data.ItemId;
		VehicleIntegrationSmallItemGrid parameters = new VehicleIntegrationSmallItemGrid
		{
			Data = data,
			VehicleId = data.ItemId,
			IsNewVisible = RouletteModel.Instance.IsVehicleNew(data.ItemId)
		};
		Apply(parameters);
	}

	private void OnRefreshNew()
	{
		if (CurrentVehicleId.HasValue)
		{
			SetNewFlagVisible(RouletteModel.Instance.IsVehicleNew(CurrentVehicleId.Value));
			RefreshComponentVisible();
			RefreshComponentHierarchyIndex();
		}
	}
}
