using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlotAudioConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPlotAudioConfig? FbInstance;

	protected IPlotAudioConfig_SetValue? PocoInterface;

	private IPlotVoiceFadeOutOnInterrupt _VoiceFadeOutOnInterruptCache;

	private bool _VoiceFadeOutOnInterruptInited;

	public virtual IPlotVoiceFadeOutOnInterrupt? VoiceFadeOutOnInterrupt
	{
		get
		{
			if (_VoiceFadeOutOnInterruptInited)
			{
				return _VoiceFadeOutOnInterruptCache;
			}
			_VoiceFadeOutOnInterruptInited = true;
			if (FbInstance != null)
			{
				_VoiceFadeOutOnInterruptCache = IPlotVoiceFadeOutOnInterrupt.Create(FbInstance.VoiceFadeOutOnInterrupt);
			}
			else
			{
				_VoiceFadeOutOnInterruptCache = PocoInterface?.VoiceFadeOutOnInterrupt;
			}
			return _VoiceFadeOutOnInterruptCache;
		}
		set
		{
			GetOrCreatePoco().VoiceFadeOutOnInterrupt = value;
			_VoiceFadeOutOnInterruptInited = false;
		}
	}

	private IPlotAudioConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlotAudioConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlotAudioConfig_SetValue());
	}

	public static IPlotAudioConfig Create(Aki.TDConfigMgr.Action.Fb.IPlotAudioConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlotAudioConfig
		{
			FbInstance = instance
		};
	}

	public static IPlotAudioConfig CreateFromSetValue(IPlotAudioConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlotAudioConfig
		{
			PocoInterface = value
		};
	}

	public IPlotAudioConfig_SetValue ToSetValue()
	{
		return new IPlotAudioConfig_SetValue
		{
			VoiceFadeOutOnInterrupt = VoiceFadeOutOnInterrupt
		};
	}
}
