namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFastReturnPosBaseT
{
	public EFastReturnPosType Type { get; set; }

	public IFastReturnPosBaseT()
	{
		Type = EFastReturnPosType.EntityPos;
	}
}
