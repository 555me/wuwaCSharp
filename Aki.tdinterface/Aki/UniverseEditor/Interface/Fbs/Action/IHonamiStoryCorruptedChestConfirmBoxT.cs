namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStoryCorruptedChestConfirmBoxT
{
	public EInteractionConfirmBoxType Type { get; set; }

	public int Id { get; set; }

	public IHonamiStoryCorruptedChestConfirmBoxT()
	{
		Type = EInteractionConfirmBoxType.Common;
		Id = 0;
	}
}
