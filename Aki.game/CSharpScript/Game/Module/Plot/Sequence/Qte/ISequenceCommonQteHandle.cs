using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public interface ISequenceCommonQteHandle
{
	int SubtitleId { get; set; }

	int OptionIndex { get; set; }

	bool IsProgressQte { get; set; }

	bool IsUpdateWithProgress { get; set; }

	bool NeedPauseSequence { get; set; }

	FFrameTime? SequenceQteStartRange { get; set; }

	FFrameTime? SequenceQteEndRange { get; set; }

	QteSpineInfoProxy? SpineInfo { get; set; }

	void SetEventSpineComponents(List<USpineSkeletonAnimationComponent> components);

	void OnBegin();

	void OnFinish();

	void OnSequenceAnimFinished();

	void OnTick(float delta);

	void ForceStopSequenceQte();
}
