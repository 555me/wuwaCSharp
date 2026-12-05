namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITetrisPlayModeMainLineT
{
	public ETetrisPlayMode Type { get; set; }

	public int EntityId { get; set; }

	public string EntityState { get; set; }

	public int FieldHeight { get; set; }

	public byte NullMask { get; set; }

	public ITetrisPlayModeMainLineT()
	{
		Type = ETetrisPlayMode.Normal;
		EntityId = 0;
		EntityState = null;
		FieldHeight = 0;
		NullMask = 0;
	}
}
