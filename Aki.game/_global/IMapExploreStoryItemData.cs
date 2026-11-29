public interface IMapExploreStoryItemData
{
	bool IsOpen { get; set; }

	string? StoryContent { get; set; }

	string? StoryTitle { get; set; }

	string? LockedDesc { get; set; }

	bool? IsNewOpen { get; set; }
}
