using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelLeaveBlackScreenAction : VisualNovelAction
{
	private readonly float FadeOutTime;

	public VisualNovelLeaveBlackScreenAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		IVisualNovelPerformanceLeaveBlackScreen val = (IVisualNovelPerformanceLeaveBlackScreen)performance;
		FadeOutTime = val.FadeOutTime ?? context.BlackScreenDuration;
	}

	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		float duration = VisualNovelPerformanceUtility.ResolveDuration(FadeOutTime, Context.PlaybackMode);
		return Context.Effects.LeaveBlackScreenAsync(duration);
	}

	public override bool TryComplete()
	{
		if (!IsExecuting)
		{
			return false;
		}
		FinishPerformance();
		return true;
	}

	internal override void Release()
	{
		if (IsExecuting)
		{
			FinishPerformance();
		}
	}

	private void FinishPerformance()
	{
		Context.Effects.FinishLeaveBlackScreen();
	}
}
