using Aki.Game.Module.VehicleSystem;

namespace CSharpScript.Game.Ui;

public class VehicleSwitchViewInfoDynamicData : ViewInfoDynamicData, IViewInfoDynamicSceneData
{
	private bool IsResolving;

	string? IViewInfoDynamicSceneData.GetSceneId()
	{
		if (IsResolving)
		{
			return null;
		}
		IsResolving = true;
		try
		{
			foreach (UiViewBase item in UiModel.Instance.NormalStack)
			{
				if (VehicleSystemController.Instance.IsVehicleFunctionView(item))
				{
					return item.ViewInfo.SceneId;
				}
			}
			return null;
		}
		finally
		{
			IsResolving = false;
		}
	}
}
