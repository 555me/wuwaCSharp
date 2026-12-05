namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEavesdropGamePlayConfigT
{
	public ESpecialGamePlayConfigType Type { get; set; }

	public int EavesdropEntityId { get; set; }

	public int HintRangeEntityId { get; set; }

	public int ListenableRangeEntityId { get; set; }

	public int TooCloseRangeEntityId { get; set; }

	public int HintTag { get; set; }

	public int ListenableTag { get; set; }

	public int TooCloseTag { get; set; }

	public int ListenedTag { get; set; }

	public int EavesdroppingTag { get; set; }

	public bool BlockInteractOnListen { get; set; }

	public byte NullMask { get; set; }

	public IEavesdropGamePlayConfigT()
	{
		Type = ESpecialGamePlayConfigType.Stalking;
		EavesdropEntityId = 0;
		HintRangeEntityId = 0;
		ListenableRangeEntityId = 0;
		TooCloseRangeEntityId = 0;
		HintTag = 0;
		ListenableTag = 0;
		TooCloseTag = 0;
		ListenedTag = 0;
		EavesdroppingTag = 0;
		BlockInteractOnListen = false;
		NullMask = 0;
	}
}
