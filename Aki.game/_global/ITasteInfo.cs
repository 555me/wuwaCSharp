public interface ITasteInfo
{
	EDrinksFlavorType Type { get; set; }

	string Key { get; set; }

	string[] Value { get; set; }
}
