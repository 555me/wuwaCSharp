using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotAudioDelegate
{
	public FOnAkPostEventCallback? AudioDelegate;

	public bool AudioDelegateEnable;

	public Action<float>? Callback;

	public void Init(Action<float> callback)
	{
		Callback = callback;
	}

	public void Clear()
	{
		Disable();
		Callback = null;
	}

	public void Enable()
	{
		if (!AudioDelegateEnable)
		{
			AudioDelegate = DelegateUtils.ToManualReleaseDelegate<FOnAkPostEventCallback>((Delegate)new Action<EAkCallbackType, UAkCallbackInfo>(AudioEventCallBack));
			AudioDelegateEnable = true;
		}
	}

	public void Disable()
	{
		if (AudioDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EAkCallbackType, UAkCallbackInfo>(AudioEventCallBack));
			AudioDelegate = null;
		}
		AudioDelegateEnable = false;
	}

	private void AudioEventCallBack(EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (!AudioDelegateEnable)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)17, "回调没移除成功", default(ReadOnlySpan<(string, object)>));
		}
		else if ((int)callbackType == 3)
		{
			UAkDurationCallbackInfo val = (UAkDurationCallbackInfo)(object)((callbackInfo is UAkDurationCallbackInfo) ? callbackInfo : null);
			Callback(val.Duration);
		}
	}
}
