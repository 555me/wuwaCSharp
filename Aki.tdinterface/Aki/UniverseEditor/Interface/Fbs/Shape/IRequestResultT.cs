namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IRequestResultT
{
	public bool IsSuccess { get; set; }

	public string Reason { get; set; }

	public IRequestResultT()
	{
		IsSuccess = false;
		Reason = null;
	}
}
