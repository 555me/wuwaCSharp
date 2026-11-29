using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IIntervalSplineSpawnAudioConfigBase
{
	protected Aki.TDConfigMgr.Component.Fb.IIntervalSplineSpawnAudioConfigBase? FbInstance;

	protected IIntervalSplineSpawnAudioConfigBase_SetValue? PocoInterface;

	public virtual EIntervalSplineSpawnAudioConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IIntervalSplineSpawnAudioConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IIntervalSplineSpawnAudioConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IIntervalSplineSpawnAudioConfigBase_SetValue());
	}

	public static IIntervalSplineSpawnAudioConfigBase Create(Aki.TDConfigMgr.Component.Fb.IIntervalSplineSpawnAudioConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IIntervalSplineSpawnAudioConfigBase
		{
			FbInstance = instance
		};
	}

	public static IIntervalSplineSpawnAudioConfigBase CreateFromSetValue(IIntervalSplineSpawnAudioConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IIntervalSplineSpawnAudioConfigBase
		{
			PocoInterface = value
		};
	}

	public IIntervalSplineSpawnAudioConfigBase_SetValue ToSetValue()
	{
		return new IIntervalSplineSpawnAudioConfigBase_SetValue
		{
			Type = Type
		};
	}
}
