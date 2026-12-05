namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowActorIndexDataT
{
	public int Index { get; set; }

	public IPosAndRotT Offset { get; set; }

	public bool IsUseFixedPosition { get; set; }

	public byte NullMask { get; set; }

	public IFlowActorIndexDataT()
	{
		Index = 0;
		Offset = null;
		IsUseFixedPosition = false;
		NullMask = 0;
	}
}
