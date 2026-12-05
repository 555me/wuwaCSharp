namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveSlotData
{
	public int SlotIndex;

	public RogueArchiveInfoData? ArchiveInfoData;

	public RoguelikeAchieveSlotData(int slotIndex, RogueArchiveInfoData? archiveInfoData)
	{
		SlotIndex = slotIndex;
		ArchiveInfoData = archiveInfoData;
	}
}
