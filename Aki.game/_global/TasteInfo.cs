using System;

public class TasteInfo : ITasteInfo
{
	public EDrinksFlavorType Type { get; set; }

	public string Key { get; set; } = "";

	public string[] Value { get; set; } = Array.Empty<string>();
}
