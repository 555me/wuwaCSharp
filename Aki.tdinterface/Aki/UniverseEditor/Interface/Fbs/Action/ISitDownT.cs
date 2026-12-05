namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISitDownT
{
	public ELeisureInteract Type { get; set; }

	public bool OnlyAllowForwardStandUp { get; set; }

	public byte NullMask { get; set; }

	public ISitDownT()
	{
		Type = ELeisureInteract.CustomSkill;
		OnlyAllowForwardStandUp = false;
		NullMask = 0;
	}
}
