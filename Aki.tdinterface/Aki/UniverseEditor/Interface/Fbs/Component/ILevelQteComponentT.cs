namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelQteComponentT
{
	public bool Disabled { get; set; }

	public ISingleBtnQteT QteConfig { get; set; }

	public byte NullMask { get; set; }

	public ILevelQteComponentT()
	{
		Disabled = false;
		QteConfig = null;
		NullMask = 0;
	}
}
