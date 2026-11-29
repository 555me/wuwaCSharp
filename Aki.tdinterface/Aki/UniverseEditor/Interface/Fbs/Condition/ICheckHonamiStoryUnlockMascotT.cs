namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryUnlockMascotT
{
	public ECondition Type { get; set; }

	public int MascotId { get; set; }

	public bool IsUnlocked { get; set; }

	public ICheckHonamiStoryUnlockMascotT()
	{
		Type = ECondition.CompareVar;
		MascotId = 0;
		IsUnlocked = false;
	}
}
