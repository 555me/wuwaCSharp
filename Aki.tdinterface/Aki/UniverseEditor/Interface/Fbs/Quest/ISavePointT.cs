namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISavePointT
{
	public ESaveConfig Type { get; set; }

	public bool RelinkRollback { get; set; }

	public IPositionRollbackConfigT PosRollbackCfg { get; set; }

	public byte NullMask { get; set; }

	public ISavePointT()
	{
		Type = ESaveConfig.SaveNew;
		RelinkRollback = false;
		PosRollbackCfg = null;
		NullMask = 0;
	}
}
