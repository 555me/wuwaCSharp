namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonConfirmBoxT
{
	public EInteractionConfirmBoxType Type { get; set; }

	public int Id { get; set; }

	public ICommonConfirmBoxT()
	{
		Type = EInteractionConfirmBoxType.Common;
		Id = 0;
	}
}
