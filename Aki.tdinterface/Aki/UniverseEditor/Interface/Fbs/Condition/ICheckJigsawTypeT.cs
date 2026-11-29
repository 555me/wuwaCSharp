namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckJigsawTypeT
{
	public ECheckJigsawInfoType Type { get; set; }

	public ICheckJigsawTypeT()
	{
		Type = ECheckJigsawInfoType.CheckJigsawItemPlaceIndex;
	}
}
