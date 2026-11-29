public class MediumItemGridFrameEffectComponent : MediumItemGridVisibleComponent
{
	private LevelSequencePlayer? LevelSequencePlayer;

	protected override string GetResourceId()
	{
		return "UiItem_ItemAFetterVfx";
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		LevelSequencePlayer.PlayLevelSequenceByName("Loop");
	}
}
