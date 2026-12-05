namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTargetEntityT
{
	public ECheckEntity Type { get; set; }

	public TTargetEntityUnion TargetEntity { get; set; }

	public ICheckTargetEntityT()
	{
		Type = ECheckEntity.OnlinePlayer;
		TargetEntity = null;
	}
}
