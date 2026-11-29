namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPosByPosEntityT
{
	public EResetPosType Type { get; set; }

	public int Entity { get; set; }

	public IResetPosByPosEntityT()
	{
		Type = EResetPosType.PosEntity;
		Entity = 0;
	}
}
