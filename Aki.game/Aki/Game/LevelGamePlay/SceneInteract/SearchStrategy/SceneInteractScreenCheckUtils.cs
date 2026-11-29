using CSharpScript.Game.Camera;

namespace Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

public class SceneInteractScreenCheckUtils
{
	[StaticVariableRuleIgnore]
	private static readonly Vector TmpLocation = Vector.Create();

	public static bool IsLocationInScreen(Vector? location)
	{
		if (location == null)
		{
			return false;
		}
		FightCameraLogicComponent fightCameraLogicComponent = GetFightCameraLogicComponent();
		if (fightCameraLogicComponent == null)
		{
			return false;
		}
		TmpLocation.DeepCopy(location);
		CameraAdjustController cameraAdjustController = fightCameraLogicComponent.CameraAdjustController;
		return fightCameraLogicComponent.CheckPositionInScreen(TmpLocation, cameraAdjustController.CheckInScreenMinX, cameraAdjustController.CheckInScreenMaxX, cameraAdjustController.CheckInScreenMinY, cameraAdjustController.CheckInScreenMaxY);
	}

	private static FightCameraLogicComponent? GetFightCameraLogicComponent()
	{
		FightCamera? fightCamera = CameraController.Instance.MainModel.FightCamera;
		if (fightCamera == null)
		{
			return null;
		}
		return ((Entity)fightCamera).GetComponent<FightCameraLogicComponent>();
	}
}
