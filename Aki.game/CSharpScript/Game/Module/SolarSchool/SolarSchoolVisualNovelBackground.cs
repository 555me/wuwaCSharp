using CSharpScript.Game.Module.VisualNovel;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelBackground : VisualNovelBackground
{
	private readonly SolarSchoolRootView RootView;

	public SolarSchoolVisualNovelBackground(UUIItem backgroundItem, SolarSchoolRootView rootView)
		: base(backgroundItem)
	{
		RootView = rootView;
	}

	public override UniTask ApplyAsync(int backgroundId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return RootView.SetVisualNovelBackgroundAsync(backgroundId);
	}

	public override void FinishChange()
	{
		RootView.FinishVisualNovelBackground();
	}

	public override void Reset()
	{
		FinishChange();
		base.Reset();
		SetPlaybackRate(1f);
		SetPaused(paused: false);
	}

	public override void Destroy()
	{
		FinishChange();
		base.Destroy();
	}
}
