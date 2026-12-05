namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPosTypeT
{
	public EResetPosType Type { get; set; }

	public IResetPosTypeT()
	{
		Type = EResetPosType.PosEntity;
	}
}
