using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITrafficAudioControl : IAudioControlType
{
	protected new Aki.TDConfigMgr.Component.Fb.ITrafficAudioControl? FbInstance;

	protected new ITrafficAudioControl_SetValue? PocoInterface;

	public override EAudioControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAudioControlType.Gramophone;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string EngineAudio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EngineAudio;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EngineAudio;
		}
		set
		{
			GetOrCreatePoco().EngineAudio = value;
		}
	}

	public virtual string BrakingAudio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BrakingAudio;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BrakingAudio;
		}
		set
		{
			GetOrCreatePoco().BrakingAudio = value;
		}
	}

	public virtual string BrakingShortAudio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BrakingShortAudio;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BrakingShortAudio;
		}
		set
		{
			GetOrCreatePoco().BrakingShortAudio = value;
		}
	}

	public virtual string HornAudio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HornAudio;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.HornAudio;
		}
		set
		{
			GetOrCreatePoco().HornAudio = value;
		}
	}

	private ITrafficAudioControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrafficAudioControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrafficAudioControl_SetValue());
	}

	public static ITrafficAudioControl Create(Aki.TDConfigMgr.Component.Fb.ITrafficAudioControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrafficAudioControl
		{
			FbInstance = instance
		};
	}

	public static ITrafficAudioControl CreateFromSetValue(ITrafficAudioControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrafficAudioControl
		{
			PocoInterface = value
		};
	}

	public new ITrafficAudioControl_SetValue ToSetValue()
	{
		return new ITrafficAudioControl_SetValue
		{
			Type = Type,
			EngineAudio = EngineAudio,
			BrakingAudio = BrakingAudio,
			BrakingShortAudio = BrakingShortAudio,
			HornAudio = HornAudio
		};
	}
}
