public class QuestReviewNodeParam : IQuestReviewNodeParam
{
	public QuestReviewNodeData? Data { get; set; }

	public bool IsLastSlotEmpty { get; set; }

	public bool IsDestroy { get; set; }

	public bool IsLastSlot { get; set; }

	public string LineColorHex { get; set; }

	public string StarIcon { get; set; }

	public string RoundIcon { get; set; }

	public int LineId { get; set; }

	public bool ShouldHide { get; set; }

	public int SlotIndex { get; set; }

	public QuestReviewNodeParam()
	{
		LineColorHex = string.Empty;
		StarIcon = string.Empty;
		RoundIcon = string.Empty;
	}
}
