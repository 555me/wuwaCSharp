using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGramophoneAudioControl : IAudioControlType
{
	protected new Aki.TDConfigMgr.Component.Fb.IGramophoneAudioControl? FbInstance;

	protected new IGramophoneAudioControl_SetValue? PocoInterface;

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

	private IGramophoneAudioControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGramophoneAudioControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGramophoneAudioControl_SetValue());
	}

	public static IGramophoneAudioControl Create(Aki.TDConfigMgr.Component.Fb.IGramophoneAudioControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGramophoneAudioControl
		{
			FbInstance = instance
		};
	}

	public static IGramophoneAudioControl CreateFromSetValue(IGramophoneAudioControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGramophoneAudioControl
		{
			PocoInterface = value
		};
	}

	public new IGramophoneAudioControl_SetValue ToSetValue()
	{
		return new IGramophoneAudioControl_SetValue
		{
			Type = Type
		};
	}
}
