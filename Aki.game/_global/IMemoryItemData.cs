public interface IMemoryItemData
{
	EMemoryContentId Type { get; set; }

	EMemoryClassify Classify { get; set; }

	string Title { get; set; }

	bool HasData { get; set; }

	bool IsDelegate { get; set; }

	int Sort { get; set; }

	string? Content { get; set; }

	string? SubContent { get; set; }

	string? IconPath { get; set; }
}
