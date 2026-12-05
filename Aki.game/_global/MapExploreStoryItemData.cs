public class MapExploreStoryItemData : IMapExploreStoryItemData
{
	public bool IsOpen { get; set; }

	public string? StoryContent { get; set; }

	public string? StoryTitle { get; set; }

	public string? LockedDesc { get; set; }

	public bool? IsNewOpen { get; set; }
}
