using System;

public class EntryItemData : IEntryItemData
{
	public string Text { get; set; } = "";

	public string[] Args { get; set; } = Array.Empty<string>();

	public string Color { get; set; } = "";
}
