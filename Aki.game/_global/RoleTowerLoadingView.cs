using CSharpScript.Game.Ui;

public class RoleTowerLoadingView : UiViewBase
{
	private bool IsFinishing;

	public RoleTowerLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			RoleTowerModel.Instance.OpenActivityMainView(playIntro: true, (bool success, int num) =>
			{
				if (!success)
				{
					if (!IsFinishing)
					{
						IsFinishing = true;
						CloseMe();
					}
				}
				else
				{
					PlaySyncAndClose();
				}
			}, PlaySyncAndClose);
		});
	}

	private void PlaySyncAndClose()
	{
		if (!IsFinishing)
		{
			IsFinishing = true;
			PlaySequence("Sync", () =>
			{
				CloseMe();
			});
		}
	}
}
