using System;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class CameraAbsoluteNearClipAction(int id, CameraAbsoluteNearClipConfig nearClipConfig) : ICameraNearClipAction<CameraAbsoluteNearClipConfig>
{
	public readonly int Id = id;

	private bool IsPauseState;

	public CameraAbsoluteNearClipConfig NearClipConfig => nearClipConfig;

	public void Start()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("Type", nearClipConfig.NearClipType);
		buffer[2] = ("Distance", nearClipConfig.Distance.ToString("F2"));
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][CameraAbsoluteNearClipAction]Start", (ReadOnlySpan<(string, object)>)buffer);
		UKuroCameraFunctionLibrary.DelaySetNearClipPlane(nearClipConfig.Distance);
	}

	public bool IsPause()
	{
		return IsPauseState;
	}

	public void Pause()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("Type", nearClipConfig.NearClipType);
		buffer[2] = ("Distance", nearClipConfig.Distance.ToString("F2"));
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][CameraAbsoluteNearClipAction]Pause", (ReadOnlySpan<(string, object)>)buffer);
		IsPauseState = true;
	}

	public void Resume()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("Type", nearClipConfig.NearClipType);
		buffer[2] = ("Distance", nearClipConfig.Distance.ToString("F2"));
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][CameraAbsoluteNearClipAction]Resume", (ReadOnlySpan<(string, object)>)buffer);
		IsPauseState = false;
		UKuroCameraFunctionLibrary.DelaySetNearClipPlane(nearClipConfig.Distance);
	}

	public void End()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("Type", nearClipConfig.NearClipType);
		buffer[2] = ("Distance", nearClipConfig.Distance.ToString("F2"));
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][CameraAbsoluteNearClipAction]End", (ReadOnlySpan<(string, object)>)buffer);
	}
}
