namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActionInfoT
{
	public EAction Name { get; set; }

	public bool Async { get; set; }

	public IActionParams_UnionT Params { get; set; }

	public int ActionId { get; set; }

	public bool Disabled { get; set; }

	public string ActionGuid { get; set; }

	public float Timeout { get; set; }

	public byte NullMask { get; set; }

	public IActionInfoT()
	{
		Name = EAction.Undefined;
		Async = false;
		Params = null;
		ActionId = 0;
		Disabled = false;
		ActionGuid = null;
		Timeout = 0f;
		NullMask = 0;
	}
}
