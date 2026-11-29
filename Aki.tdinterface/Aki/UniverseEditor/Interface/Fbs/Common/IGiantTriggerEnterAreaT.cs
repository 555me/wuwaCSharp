namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantTriggerEnterAreaT
{
	public EGiantTriggerType Type { get; set; }

	public int AreaId { get; set; }

	public IGiantTriggerEnterAreaT()
	{
		Type = EGiantTriggerType.RoleState;
		AreaId = 0;
	}
}
