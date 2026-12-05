namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public class IPlaceholderRefT
{
	public TPlaceholderType Type { get; set; }

	public string Name { get; set; }

	public string FieldName { get; set; }

	public IPlaceholderRefT()
	{
		Type = TPlaceholderType.BuffIdList;
		Name = null;
		FieldName = null;
	}
}
