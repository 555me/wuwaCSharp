using System;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelPlayScreenEffectAction : VisualNovelAction
{
	private readonly IVisualNovelPlayScreenEffectConfigBase EffectConfig;

	private string EffectPath = string.Empty;

	public VisualNovelPlayScreenEffectAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EffectConfig = ((IVisualNovelPerformancePlayScreenEffect)performance).EffectConfig;
	}

	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		IVisualNovelPlayScreenEffectConfigBase effectConfig = EffectConfig;
		IVisualNovelPlayScreenEffectOneShot val = (IVisualNovelPlayScreenEffectOneShot)(object)((effectConfig is IVisualNovelPlayScreenEffectOneShot) ? effectConfig : null);
		if (val == null)
		{
			IVisualNovelPlayScreenEffectPersistent val2 = (IVisualNovelPlayScreenEffectPersistent)(object)((effectConfig is IVisualNovelPlayScreenEffectPersistent) ? effectConfig : null);
			if (val2 == null)
			{
				IVisualNovelPlayScreenEffectCustom val3 = (IVisualNovelPlayScreenEffectCustom)(object)((effectConfig is IVisualNovelPlayScreenEffectCustom) ? effectConfig : null);
				if (val3 != null)
				{
					return Context.View.PlayCustomScreenEffectAsync(val3.CustomType);
				}
				Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说 PlayScreenEffect 缺少有效的 EffectConfig", default(ReadOnlySpan<(string, object)>));
				return UniTask.CompletedTask;
			}
			EffectPath = val2.PersistentEffectPath;
			return Context.View.PlayScreenEffectAsync(EffectPath, persistent: true);
		}
		EffectPath = val.OneShotEffectPath;
		return Context.View.PlayScreenEffectAsync(EffectPath, persistent: false);
	}

	public override bool TryComplete()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExecuting)
		{
			return false;
		}
		IVisualNovelPlayScreenEffectConfigBase effectConfig = EffectConfig;
		IVisualNovelPlayScreenEffectCustom val = (IVisualNovelPlayScreenEffectCustom)(object)((effectConfig is IVisualNovelPlayScreenEffectCustom) ? effectConfig : null);
		if (val != null)
		{
			Context.View.CompleteCustomScreenEffect(val.CustomType);
		}
		else if (!string.IsNullOrEmpty(EffectPath))
		{
			Context.View.CompleteScreenEffect(EffectPath);
		}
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
