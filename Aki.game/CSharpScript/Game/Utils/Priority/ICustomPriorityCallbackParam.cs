namespace CSharpScript.Game.Utils.Priority;

public interface ICustomPriorityCallbackParam
{
	bool? IsReentrant { get; set; }

	bool IsForce { get; set; }
}
