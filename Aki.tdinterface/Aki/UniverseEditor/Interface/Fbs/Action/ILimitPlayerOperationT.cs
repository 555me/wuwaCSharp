namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerOperationT
{
	public TLimitPlayOperationUnion Type { get; set; }

	public ILimitPlayerOperationT()
	{
		Type = null;
	}
}
