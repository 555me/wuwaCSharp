using System;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class CameraRelativeNearClipAction(int id, CameraRelativeNearClipConfig nearClipConfig) : ICameraNearClipAction<CameraRelativeNearClipConfig>
{
	public readonly int Id = id;

	private bool IsPauseState;

	private float CurrentClipDistance;

	private int DefaultPlayAfterTickId = -1;

	public CameraRelativeNearClipConfig NearClipConfig => nearClipConfig;

	public void Start()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("Type", nearClipConfig.NearClipType);
		buffer[2] = ("Distance", nearClipConfig.Distance.ToString("F2"));
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][CameraRelativeNearClipAction]Start", (ReadOnlySpan<(string, object)>)buffer);
		Ticker val = TickSystem.Instance.Add((Action<float>)AfterTick, "CameraRelativeNearClipAction", (ETickingGroup)5, false, 0, false);
		DefaultPlayAfterTickId = val.Id;
	}

	private void AfterTick(float delta)
	{
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && ((EntityComponent)fightCameraLogicComponent).Valid)
		{
			if (fightCameraLogicComponent.FinalCameraDistance < nearClipConfig.Distance)
			{
				UpdateNearClip(10f);
			}
			else
			{
				UpdateNearClip(fightCameraLogicComponent.FinalCameraDistance - nearClipConfig.Distance);
			}
		}
	}

	private void UpdateNearClip(float targetNearClipDistance)
	{
		if (!MathUtils.Instance.IsNearlyEqual((double)CurrentClipDistance, (double)targetNearClipDistance, (double?)1.0))
		{
			CurrentClipDistance = targetNearClipDistance;
			UKuroCameraFunctionLibrary.DelaySetNearClipPlane(CurrentClipDistance);
		}
	}

	public bool IsPause()
	{
		return IsPauseState;
	}

	public void Pause()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("Type", nearClipConfig.NearClipType);
		buffer[2] = ("Distance", nearClipConfig.Distance.ToString("F2"));
		buffer[3] = ("this.CurrentClipDistance", CurrentClipDistance);
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][CameraRelativeNearClipAction]Pause", (ReadOnlySpan<(string, object)>)buffer);
		IsPauseState = true;
		if (DefaultPlayAfterTickId != -1)
		{
			TickSystem.Instance.Pause(DefaultPlayAfterTickId);
		}
	}

	public void Resume()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("Type", nearClipConfig.NearClipType);
		buffer[2] = ("Distance", nearClipConfig.Distance.ToString("F2"));
		buffer[3] = ("this.CurrentClipDistance", CurrentClipDistance);
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][CameraRelativeNearClipAction]Resume", (ReadOnlySpan<(string, object)>)buffer);
		IsPauseState = false;
		if (DefaultPlayAfterTickId != -1)
		{
			TickSystem.Instance.Resume(DefaultPlayAfterTickId);
		}
	}

	public void End()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("Type", nearClipConfig.NearClipType);
		buffer[2] = ("Distance", nearClipConfig.Distance.ToString("F2"));
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][CameraRelativeNearClipAction]End", (ReadOnlySpan<(string, object)>)buffer);
		if (DefaultPlayAfterTickId != -1)
		{
			TickSystem.Instance.Remove(DefaultPlayAfterTickId);
			DefaultPlayAfterTickId = -1;
		}
	}
}
