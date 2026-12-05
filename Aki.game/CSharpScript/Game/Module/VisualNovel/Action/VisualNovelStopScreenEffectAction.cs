using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelStopScreenEffectAction : VisualNovelAction
{
	private readonly string EffectPath;

	public VisualNovelStopScreenEffectAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		IVisualNovelPerformanceStopScreenEffect val = (IVisualNovelPerformanceStopScreenEffect)performance;
		IVisualNovelStopScreenEffectPersistent effectConfig = val.EffectConfig;
		EffectPath = ((effectConfig != null) ? effectConfig.PersistentEffectPath : null) ?? string.Empty;
	}

	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return Context.View.StopScreenEffectAsync(EffectPath);
	}

	public override bool TryComplete()
	{
		if (!IsExecuting)
		{
			return false;
		}
		Context.View.CompleteScreenEffect(EffectPath);
		return true;
	}

	internal override void Release()
	{
		if (IsExecuting)
		{
			TryComplete();
		}
	}
}
