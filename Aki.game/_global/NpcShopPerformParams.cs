using Aki.TDConfigMgr.Action;

public class NpcShopPerformParams
{
	public NpcSystemUiMontageInfo? EnterMontageInfo;

	public NpcSystemUiMontageInfo? StandByMontageInfo;

	public NpcSystemUiMontageInfo? ShopSuccessMontageInfo;

	public NpcSystemUiMontageInfo? SwitchMusicMontageInfo;

	public NpcSystemUiMontageInfo? ExitMontageInfo;

	public NpcSystemUiMontageInfo? DeliverSuccessMontageInfo;

	public NpcSystemUiMontageInfo? CompleteMontageInfo;

	public NpcSystemUiMontageInfo? FirstDollMontageInfo;

	public NpcSystemUiMontageInfo? SubsequentDollMontageInfo;

	public NpcSystemUiMontageInfo? FirstDollPartMontageInfo;

	public NpcSystemUiMontageInfo? SubsequentDollPartMontageInfo;

	public PlayFlow? EnterFlow;

	public PlayFlow? ShopSuccessFlow;

	public PlayFlow? ShopFailedFlow;

	public PlayFlow? UpgradeFlow;

	public PlayFlow? DeliverSuccessFlow;

	public PlayFlow? CompleteFlow;

	public PlayFlow? FirstDollFlow;

	public PlayFlow? SubsequentDollFlow;

	public PlayFlow? FirstDollPartFlow;

	public PlayFlow? SubsequentDollPartFlow;

	public string? UpgradeSequencePath;

	public string FinishDeliverySequence = "";

	public bool ShowNpcWhilePlayingSequence;

	public void TryLoadAllMontage()
	{
		EnterMontageInfo?.TryLoadAsset();
		StandByMontageInfo?.TryLoadAsset();
		ShopSuccessMontageInfo?.TryLoadAsset();
		SwitchMusicMontageInfo?.TryLoadAsset();
		ExitMontageInfo?.TryLoadAsset();
		CompleteMontageInfo?.TryLoadAsset();
		DeliverSuccessMontageInfo?.TryLoadAsset();
	}
}
