namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientExecEntityPrefabOptionT
{
	public EClientExecEntityPrefabOption Type { get; set; }

	public IClientExecEntityPrefabOptionT()
	{
		Type = EClientExecEntityPrefabOption.ModifyPrefabParams;
	}
}
