public class ArtemisChatItemData : IArtemisChatItemData
{
	public string Content { get; set; } = "";

	public string PicturePath { get; set; } = "";

	public bool IsLock { get; set; }

	public bool IsShowEffect { get; set; }
}
