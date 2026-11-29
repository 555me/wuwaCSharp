namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IDataModifyStateT
{
	public string Uid { get; set; }

	public EDataChangeType UpdateType { get; set; }

	public IDataModifyStateT()
	{
		Uid = null;
		UpdateType = EDataChangeType.None;
	}
}
