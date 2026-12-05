using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelSwitchAudioStateAction : VisualNovelAction
{
	private readonly IAudioState? AudioState;

	public VisualNovelSwitchAudioStateAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		IVisualNovelPerformanceSwitchAudioState val = (IVisualNovelPerformanceSwitchAudioState)performance;
		AudioState = val.AudioState;
	}

	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Context.Audio.SwitchState(AudioState);
		return UniTask.CompletedTask;
	}
}
