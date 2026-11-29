public interface IQuestReviewNodeParam
{
	QuestReviewNodeData? Data { get; set; }

	bool IsLastSlotEmpty { get; set; }

	bool IsDestroy { get; set; }

	bool IsLastSlot { get; set; }

	string LineColorHex { get; set; }

	string StarIcon { get; set; }

	string RoundIcon { get; set; }

	int LineId { get; set; }

	bool ShouldHide { get; set; }

	int SlotIndex { get; set; }
}
