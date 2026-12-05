namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEntityRefSearchPropT
{
	public string SearchText { get; set; }

	public int ResultCount { get; set; }

	public int ResultIndex { get; set; }

	public byte NullMask { get; set; }

	public IEntityRefSearchPropT()
	{
		SearchText = null;
		ResultCount = 0;
		ResultIndex = 0;
		NullMask = 0;
	}
}
