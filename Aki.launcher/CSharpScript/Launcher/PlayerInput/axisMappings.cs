namespace CSharpScript.Launcher.PlayerInput;

public static class axisMappings
{
	public const string 手柄右摇杆垂直方向 = "手柄右摇杆垂直方向";

	public const string 手柄左摇杆垂直方向 = "手柄左摇杆垂直方向";

	public static bool HasField(string fieldName)
	{
		return typeof(axisMappings).GetField(fieldName) != null;
	}
}
