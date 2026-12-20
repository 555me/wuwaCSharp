using System;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class FightCameraDitherSuppressor
{
	private const float RECOVER_EXTRA_TIME = 0.1f;

	private const string DISABLE_REASON = "PlotSequenceBlendOut";

	private FightCameraLogicComponent? LogicComp;

	private TimerHandle? Timer;

	public void Begin(float blendTime)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		if (blendTime <= 0f)
		{
			return;
		}
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null)
		{
			if (LogicComp != null && LogicComp != fightCameraLogicComponent)
			{
				Release();
			}
			TimerHandle? timer = Timer;
			if (timer != null)
			{
				timer.Remove();
			}
			Timer = null;
			LogicComp = fightCameraLogicComponent;
			fightCameraLogicComponent.AddDitherDisableReason("PlotSequenceBlendOut");
			float num = Math.Max((blendTime + 0.1f) * 1000f, 20f);
			Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				Timer = null;
				Release();
			}), num, (Stat)null, "FightCameraDitherSuppressor.Recover", true, 1f);
			if (Timer == null)
			{
				Release();
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DelayMs", num);
			buffer[1] = ("EngineFrame", UKismetSystemLibrary.GetFrameCount());
			instance.Info((ELogModule)115, (ELogAuthor)75, "[DitherSuppress] 混出屏蔽战斗相机角色Dither", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void Release()
	{
		if (Timer != null)
		{
			Timer.Remove();
			Timer = null;
		}
		if (LogicComp != null)
		{
			LogicComp.RemoveDitherDisableReason("PlotSequenceBlendOut");
			Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "[DitherSuppress] 恢复战斗相机角色Dither", new ReadOnlySpan<(string, object)>(("EngineFrame", (object)UKismetSystemLibrary.GetFrameCount())));
			LogicComp = null;
		}
	}
}
