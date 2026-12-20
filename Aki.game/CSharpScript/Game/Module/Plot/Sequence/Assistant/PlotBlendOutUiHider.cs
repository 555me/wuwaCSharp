using System;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class PlotBlendOutUiHider
{
	private const float RECOVER_EXTRA_TIME = 0.1f;

	private const string HIDE_REASON = "PlotSequenceBlendOut";

	private readonly ELayerType[] HideLayers = new ELayerType[5]
	{
		ELayerType.HUD,
		ELayerType.Normal,
		ELayerType.BattleFloat,
		ELayerType.Float,
		ELayerType.Pop
	};

	private TimerHandle? Timer;

	private bool IsHiding;

	public void Begin(float blendTime, UCineCameraComponent seqCamComp)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		if (blendTime <= 0f || !((UCameraComponent)seqCamComp).bConstrainAspectRatio)
		{
			return;
		}
		if (IsMovieModeOccupyingUiLayers())
		{
			MovieModeController instance = MovieModeController.Instance;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("InMovieMode", instance.IsInMovieMode());
			buffer[1] = ("HasAspectView", instance.GetAspectOffset() != null);
			buffer[2] = ("EngineFrame", UKismetSystemLibrary.GetFrameCount());
			instance2.Info((ELogModule)115, (ELogAuthor)75, "[BlendOutUiHide] 电影模式占用UI层级, 跳过混出隐藏UI", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!CameraUtility.CharacterMovementBaseIsMoving())
		{
			Release();
			ELayerType[] hideLayers = HideLayers;
			foreach (ELayerType type in hideLayers)
			{
				UiLayer.Instance.AddLayerHideReason(type, "PlotSequenceBlendOut");
			}
			IsHiding = true;
			float num = Math.Max((blendTime * CharacterModel.Instance.SelfCenteredTimeDilation + 0.1f) * 1000f, 20f);
			Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				Timer = null;
				Release();
			}), num, (Stat)null, "PlotBlendOutUiHider.Recover", true, 1f);
			if (Timer == null)
			{
				Release();
				return;
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("DelayMs", num);
			buffer2[1] = ("SeqAspectRatio", ((UCameraComponent)seqCamComp).AspectRatio);
			buffer2[2] = ("EngineFrame", UKismetSystemLibrary.GetFrameCount());
			instance3.Info((ELogModule)115, (ELogAuthor)75, "[BlendOutUiHide] 混出隐藏UI内容层", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void Release()
	{
		if (Timer != null)
		{
			Timer.Remove();
			Timer = null;
		}
		if (IsHiding)
		{
			IsHiding = false;
			ELayerType[] hideLayers = HideLayers;
			foreach (ELayerType type in hideLayers)
			{
				UiLayer.Instance.RemoveLayerHideReason(type, "PlotSequenceBlendOut");
			}
			Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "[BlendOutUiHide] 恢复UI内容层", new ReadOnlySpan<(string, object)>(("EngineFrame", (object)UKismetSystemLibrary.GetFrameCount())));
		}
	}

	private static bool IsMovieModeOccupyingUiLayers()
	{
		MovieModeController instance = MovieModeController.Instance;
		if (!instance.IsInMovieMode())
		{
			return instance.GetAspectOffset() != null;
		}
		return true;
	}
}
