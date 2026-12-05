namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IHardBattleModeSettingT
{
	public bool CanOpenHardBattleMode { get; set; }

	public byte NullMask { get; set; }

	public IHardBattleModeSettingT()
	{
		CanOpenHardBattleMode = false;
		NullMask = 0;
	}
}
