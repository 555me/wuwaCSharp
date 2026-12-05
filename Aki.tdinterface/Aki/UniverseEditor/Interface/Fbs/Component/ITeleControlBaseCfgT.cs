namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITeleControlBaseCfgT
{
	public string CommonConfig { get; set; }

	public bool CanRotate { get; set; }

	public bool InitialGravity { get; set; }

	public byte NullMask { get; set; }

	public ITeleControlBaseCfgT()
	{
		CommonConfig = null;
		CanRotate = false;
		InitialGravity = false;
		NullMask = 0;
	}
}
