namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraph3dComponentT
{
	public bool Disabled { get; set; }

	public IGraph3dNormalT GraphConfig { get; set; }

	public byte NullMask { get; set; }

	public IGraph3dComponentT()
	{
		Disabled = false;
		GraphConfig = null;
		NullMask = 0;
	}
}
