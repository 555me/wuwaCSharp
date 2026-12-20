using CSharpScript.Game.Module.ComboTimeline.View;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineTeachingTipsIntro : IComboTimelineReplayIntro
{
	private readonly ComboTimelineReplayUiFacade ReplayUi;

	private readonly EComboTimelineTeachingTipsScene Scene;

	private bool IsDisposed;

	public bool IsDone { get; private set; }

	public ComboTimelineTeachingTipsIntro(ComboTimelineReplayUiFacade replayUi, EComboTimelineTeachingTipsScene scene)
	{
		ReplayUi = replayUi;
		Scene = scene;
	}

	public void Begin()
	{
		IsDone = false;
		IsDisposed = false;
		ReplayUi.ShowTeachingTips(Scene, OnFinished);
	}

	public void Dispose()
	{
		IsDisposed = true;
		if (!IsDone)
		{
			ReplayUi.CancelTeachingTips();
		}
	}

	private void OnFinished()
	{
		if (!IsDisposed)
		{
			IsDone = true;
		}
	}
}
