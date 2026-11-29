using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelBackgroundAction : VisualNovelAction
{
	private readonly IVisualNovelBackgroundBase BackgroundConfig;

	private VisualNovelBackground? Background;

	public VisualNovelBackgroundAction(VisualNovelContext context, IVisualNovelBackgroundBase backgroundConfig)
		: base(context)
	{
		BackgroundConfig = backgroundConfig;
	}

	protected override UniTask ExecuteCoreAsync()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Background = Context.Scene.GetBackground();
		if (Background == null)
		{
			return UniTask.CompletedTask;
		}
		SetPlotMode? plotMode = Context.Script.GetPlotMode();
		int? num;
		if (plotMode == null)
		{
			num = null;
		}
		else
		{
			IVisualNovelConfig visualNovelConfig = plotMode.VisualNovelConfig;
			num = ((visualNovelConfig != null) ? visualNovelConfig.InitialBackgroundId : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		IVisualNovelBackgroundBase backgroundConfig = BackgroundConfig;
		IVisualNovelBackgroundLoad val = (IVisualNovelBackgroundLoad)(object)((backgroundConfig is IVisualNovelBackgroundLoad) ? backgroundConfig : null);
		if (val == null)
		{
			if (backgroundConfig is IVisualNovelBackgroundClean)
			{
				return Background.ApplyAsync(valueOrDefault);
			}
			return UniTask.CompletedTask;
		}
		return Background.ApplyAsync(val.BackgroundId);
	}

	public override bool TryComplete()
	{
		if (!IsExecuting)
		{
			return false;
		}
		Background?.FinishChange();
		return true;
	}

	internal override void Release()
	{
		if (IsExecuting)
		{
			Background?.FinishChange();
		}
	}
}
