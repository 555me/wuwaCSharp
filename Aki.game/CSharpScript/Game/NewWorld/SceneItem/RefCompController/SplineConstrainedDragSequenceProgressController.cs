using System;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.RefCompController;

public class SplineConstrainedDragSequenceProgressController : ISequenceProgressController
{
	private float CachedStartSeconds;

	private float CachedTotalSeconds;

	private bool HasAcquiredForbidEvalDisable;

	private SimpleLevelSequenceActor? SimpleSequenceActor;

	public void SetSequenceProgress(float progress)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		if (SimpleSequenceActor != null)
		{
			UMovieSceneSequencePlayer player = SimpleSequenceActor.GetPlayer();
			if (player != null && ((UnrealObject)player).IsValid() && !(CachedTotalSeconds <= 0f))
			{
				float num = Math.Max(0f, Math.Min(1f, progress));
				float time = CachedStartSeconds + num * CachedTotalSeconds;
				FMovieSceneSequencePlaybackParams playbackPosition = new FMovieSceneSequencePlaybackParams
				{
					Time = time,
					PositionType = (EMovieScenePositionType)1,
					UpdateMethod = (EUpdatePositionMethod)1
				};
				player.SetPlaybackPosition(playbackPosition);
			}
		}
	}

	public void Destroy()
	{
		if (SimpleSequenceActor != null)
		{
			SimpleSequenceActor.Clear();
		}
		SimpleSequenceActor = null;
		if (HasAcquiredForbidEvalDisable)
		{
			SplineConstrainedDragModel.Instance.ReleaseForbidEvalDisable();
			HasAcquiredForbidEvalDisable = false;
		}
	}

	public void OnSequenceLoaded(ULevelSequence? data, string path)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (data == null || !((UnrealObject)data).IsValid())
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)73, "[SplineConstrainedDragSequenceProgressController] Sequence 加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			return;
		}
		if (SimpleSequenceActor == null)
		{
			SimpleSequenceActor = new SimpleLevelSequenceActor(data);
		}
		else
		{
			SimpleSequenceActor.SetSequenceData(data);
		}
		SimpleSequenceActor.UpdateSettings(true);
		SimpleSequenceActor.SetOriginTransform();
		UMovieSceneSequencePlayer player = SimpleSequenceActor.GetPlayer();
		if (player != null && ((UnrealObject)player).IsValid())
		{
			FQualifiedFrameTime startTime = player.GetStartTime();
			FQualifiedFrameTime endTime = player.GetEndTime();
			CachedStartSeconds = ((float)startTime.Time.FrameNumber.Value + startTime.Time.SubFrame) * (float)startTime.Rate.Denominator / (float)startTime.Rate.Numerator;
			float num = ((float)endTime.Time.FrameNumber.Value + endTime.Time.SubFrame) * (float)endTime.Rate.Denominator / (float)endTime.Rate.Numerator;
			CachedTotalSeconds = num - CachedStartSeconds;
			if (!HasAcquiredForbidEvalDisable)
			{
				SplineConstrainedDragModel.Instance.AcquireForbidEvalDisable();
				HasAcquiredForbidEvalDisable = true;
			}
			player.Play();
			player.SetPlayRate(0f);
		}
	}
}
