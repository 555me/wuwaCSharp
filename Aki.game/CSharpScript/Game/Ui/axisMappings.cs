namespace CSharpScript.Game.Ui;

public class axisMappings
{
	public const string LookUp = "LookUp";

	public const string LookUpRate = "LookUpRate";

	public const string MoveForward = "MoveForward";

	public const string MoveRight = "MoveRight";

	public const string Turn = "Turn";

	public const string Zoom = "Zoom";

	public const string WheelAxis = "WheelAxis";

	public const string UiIncrease = "UiIncrease";

	public const string UiReduce = "UiReduce";

	public const string UiIncrease2 = "UiIncrease2";

	public const string UiReduce2 = "UiReduce2";

	public const string UiIncrease3 = "UiIncrease3";

	public const string UiReduce3 = "UiReduce3";

	public const string UiMoveForward = "UiMoveForward";

	public const string UiMoveRight = "UiMoveRight";

	public const string NavigationTopDown = "NavigationTopDown";

	public const string NavigationLeftRight = "NavigationLeftRight";

	public const string UiScroll1 = "UiScroll1";

	public const string UiScroll2 = "UiScroll2";

	public const string UiLookUp = "UiLookUp";

	public const string UiTurn = "UiTurn";

	public const string UiLookInOut = "UiLookInOut";

	public const string UiCamRotate = "UiCamRotate";

	public const string UiCamRotate2 = "UiCamRotate2";

	public const string UiWheelAxis = "UiWheelAxis";

	public const string Ui左摇杆 = "Ui左摇杆";

	public const string Ui右摇杆 = "Ui右摇杆";

	public const string NextGroup = "NextGroup";

	public const string PrevGroup = "PrevGroup";

	public const string NextGroup2 = "NextGroup2";

	public const string MapIncrease = "MapIncrease";

	public const string MapReduce = "MapReduce";

	public const string MapIncrease2 = "MapIncrease2";

	public const string MapReduce2 = "MapReduce2";

	public const string MapMoveForward = "MapMoveForward";

	public const string MapMoveRight = "MapMoveRight";

	public const string MapMoveForward2 = "MapMoveForward2";

	public const string MapMoveRight2 = "MapMoveRight2";

	public const string MouseMove = "MouseMove";

	public const string RoleLookUp = "RoleLookUp";

	public const string RoleTurn = "RoleTurn";

	public const string RoleIncrease = "RoleIncrease";

	public const string RoleReduce = "RoleReduce";

	public const string TrapDefenseMoveForward = "TrapDefenseMoveForward";

	public const string TrapDefenseMoveRight = "TrapDefenseMoveRight";

	public const string TrapDefenseZoom = "TrapDefenseZoom";

	public const string MotorMoveForward = "MotorMoveForward";

	public const string MotorMoveRight = "MotorMoveRight";

	public const string MotorSoarMoveForward = "MotorSoarMoveForward";

	public const string PhotoMoveForward = "PhotoMoveForward";

	public const string PhotoMoveRight = "PhotoMoveRight";

	public const string PhotoMoveUp = "PhotoMoveUp";

	public const string PhotoPitch = "PhotoPitch";

	public const string PhotoYaw = "PhotoYaw";

	public const string PhotoRoll = "PhotoRoll";

	public const string PhotoFov = "PhotoFov";

	public const string CameraFocusHor = "CameraFocusHor";

	public const string CameraFocusVer = "CameraFocusVer";

	public static bool HasField(string fieldName)
	{
		return typeof(axisMappings).GetField(fieldName) != null;
	}
}
