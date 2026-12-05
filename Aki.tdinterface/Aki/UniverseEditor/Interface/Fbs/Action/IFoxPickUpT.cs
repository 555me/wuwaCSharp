namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFoxPickUpT
{
	public ELeisureInteract Type { get; set; }

	public int DataTableIndex { get; set; }

	public bool MouthOpen { get; set; }

	public byte NullMask { get; set; }

	public IFoxPickUpT()
	{
		Type = ELeisureInteract.CustomSkill;
		DataTableIndex = 0;
		MouthOpen = false;
		NullMask = 0;
	}
}
