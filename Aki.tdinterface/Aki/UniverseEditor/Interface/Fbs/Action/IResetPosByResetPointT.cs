namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPosByResetPointT
{
	public EResetPosType Type { get; set; }

	public IResetPosByResetPointT()
	{
		Type = EResetPosType.PosEntity;
	}
}
