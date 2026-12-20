internal sealed class DiceGameCollectUnlockComponent : MediumItemGridComponent
{
	private LevelSequencePlayer? SequencePlayer;

	private bool IsPlaying;

	protected override string GetResourceId()
	{
		return "UiItem_ItemADiceUnlock";
	}

	protected override void OnActivate()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceCloseEvent((string _) =>
		{
			IsPlaying = false;
			SetActive(visibility: false);
		});
	}

	protected override void OnRefresh(object? @params = null)
	{
		SetActive(@params is bool && (bool)@params && IsPlaying);
	}

	internal void Play()
	{
		IsPlaying = true;
		SetActive(visibility: true);
		SequencePlayer?.PlayLevelSequenceByName("Unlock", blockClick: true);
	}
}
