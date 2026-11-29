using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class FloatingSubtitle2dCloseGuard
{
	private UMovieSceneSequencePlayer? Player;

	private double LastMarkSeconds;

	public void Start(SimpleLevelSequenceActor sequenceActor, ULevelSequence sequence, PlayLevelSequence config)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		Stop();
		if (!IsSubtitleSequence(config.LevelSequencePath) || string.IsNullOrEmpty(config.Mark))
		{
			return;
		}
		Nullable playMode = config.PlayMode;
		if ((playMode.HasValue ? TPlayModeExtensions.ToEnumString(playMode.GetValueOrDefault()) : null) == EPlayLevelSequenceTypeExtensions.ToEnumString((EPlayLevelSequenceType)2))
		{
			return;
		}
		UMovieScene movieScene = sequence.GetMovieScene();
		UMovieSceneSequencePlayer player = sequenceActor.GetPlayer();
		if (movieScene == null || player == null || !((UnrealObject)player).IsValid())
		{
			return;
		}
		TArray<FMovieSceneMarkedFrame> markedFrames = movieScene.MarkedFrames;
		int? num = null;
		int num2 = int.MinValue;
		for (int i = 0; i < markedFrames.Num(); i++)
		{
			FMovieSceneMarkedFrame val = markedFrames.Get(i);
			num2 = Math.Max(num2, val.FrameNumber.Value);
			if (val.Label == config.Mark && !num.HasValue)
			{
				num = val.FrameNumber.Value;
			}
		}
		if (num.HasValue && num.Value == num2)
		{
			FFrameRate tickResolution = movieScene.TickResolution;
			LastMarkSeconds = (double)num2 * (double)tickResolution.Denominator / (double)tickResolution.Numerator;
			Player = player;
			player.OnPause.Add((Action)OnPause);
		}
	}

	public void Stop()
	{
		UMovieSceneSequencePlayer? player = Player;
		if (player != null && ((UnrealObject)player).IsValid())
		{
			Player.OnPause.Remove((Action)OnPause);
		}
		Player = null;
	}

	private void OnPause()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		UMovieSceneSequencePlayer player = Player;
		if (player == null || !((UnrealObject)player).IsValid())
		{
			return;
		}
		FQualifiedFrameTime currentTime = player.GetCurrentTime();
		if (Math.Abs(((double)currentTime.Time.FrameNumber.Value + (double)currentTime.Time.SubFrame) * (double)currentTime.Rate.Denominator / (double)currentTime.Rate.Numerator - LastMarkSeconds) > 1E-06)
		{
			return;
		}
		Stop();
		UiViewBase view = UiManager.Instance.GetViewByName(EUiViewName.PlotArtWord2dView);
		if (view == null || view.ClosePromise != null)
		{
			return;
		}
		int viewId = view.GetViewId();
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (UiManager.Instance.GetView(viewId) == view && view.ClosePromise == null)
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[FloatingSubtitle2dCloseGuard]到达最后Mark，保底关闭残留字幕", new ReadOnlySpan<(string, object)>(("viewId", (object)viewId)));
				UiManager.Instance.CloseViewById(viewId);
			}
		}), (Stat)null, (string)null);
	}

	private bool IsSubtitleSequence(string path)
	{
		switch (path)
		{
		case "/Game/Aki/Sequence/Level/3_7/Huoxia/DiTianJian/3_7_2Dzimu_1.3_7_2Dzimu_1":
		case "/Game/Aki/Sequence/Level/3_7/Huoxia/DiTianJian/3_7_2Dzimu_2.3_7_2Dzimu_2":
		case "/Game/Aki/Sequence/Level/3_7/Huoxia/DiTianJian/3_7_2Dzimu_3.3_7_2Dzimu_3":
		case "/Game/Aki/Sequence/Level/3_7/Huoxia/DiTianJian/3_7_2Dzimu_2_kill.3_7_2Dzimu_2_kill":
		case "/Game/Aki/Sequence/Level/3_7/Huoxia/DiTianJian/3_7_2Dzimu_kill.3_7_2Dzimu_kill":
			return true;
		default:
			return false;
		}
	}
}
