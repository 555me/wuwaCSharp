namespace CSharpScript.Game.Utils.Priority;

public class CustomPriorityCallbackParam : ICustomPriorityCallbackParam
{
	public bool? IsReentrant { get; set; }

	public required bool IsForce { get; set; }
}
