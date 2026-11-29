using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelEnterBlackScreenAction : VisualNovelAction
{
	private readonly EVisualNovelBlackScreenType ScreenType;

	private readonly float FadeInTime;

	public VisualNovelEnterBlackScreenAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IVisualNovelPerformanceEnterBlackScreen val = (IVisualNovelPerformanceEnterBlackScreen)performance;
		ScreenType = val.ScreenType.GetValueOrDefault();
		FadeInTime = val.FadeInTime ?? context.BlackScreenDuration;
	}

	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		float duration = VisualNovelPerformanceUtility.ResolveDuration(FadeInTime, Context.PlaybackMode);
		return Context.Effects.EnterBlackScreenAsync(ScreenType, duration);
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Context.Effects.FinishEnterBlackScreen(ScreenType);
	}
}
