using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot;

public class MovingShotManager
{
	private readonly CameraSequencePlayer SequencePlayer = new CameraSequencePlayer();

	private readonly CameraCurvePlayer CurvePlayer = new CameraCurvePlayer();

	private readonly CameraShakePlayer ShakePlayer = new CameraShakePlayer();

	public void Play(IShowTalkCameraMotion param)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		Stop();
		EShowTalkCameraMotionType type = param.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IShowTalkCameraMotionTween val = (IShowTalkCameraMotionTween)(object)((param is IShowTalkCameraMotionTween) ? param : null);
				CurvePlayer.Play(val);
				if (val.CamShake != null)
				{
					ShakePlayer.Play(val.CamShake);
				}
			}
		}
		else
		{
			IShowTalkCameraMotionPreset val2 = (IShowTalkCameraMotionPreset)(object)((param is IShowTalkCameraMotionPreset) ? param : null);
			if (!StringUtils.IsEmpty(val2.Sequence))
			{
				SequencePlayer.Play(val2.Sequence, isRelativeCamera: true);
			}
			if (val2.CamShake != null)
			{
				ShakePlayer.Play(val2.CamShake);
			}
		}
	}

	public void Stop()
	{
		SequencePlayer.Stop();
		CurvePlayer.Stop();
		ShakePlayer.Stop();
	}

	public void OnTick(double delta)
	{
		CurvePlayer.OnTick(delta);
	}
}
