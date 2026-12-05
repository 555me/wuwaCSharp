public class MemoryItemData : IMemoryItemData
{
	public EMemoryContentId Type { get; set; }

	public EMemoryClassify Classify { get; set; }

	public string Title { get; set; } = "";

	public bool HasData { get; set; }

	public bool IsDelegate { get; set; }

	public int Sort { get; set; }

	public string? Content { get; set; }

	public string? SubContent { get; set; }

	public string? IconPath { get; set; }
}
