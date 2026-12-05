namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowDecorationComponentT
{
	public bool Disabled { get; set; }

	public IFollowDecorationChairConfigT DecorationConfig { get; set; }

	public byte NullMask { get; set; }

	public IFollowDecorationComponentT()
	{
		Disabled = false;
		DecorationConfig = null;
		NullMask = 0;
	}
}
