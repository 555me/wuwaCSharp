using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDisableSceneMusic
{
	protected Aki.TDConfigMgr.Quest.Fb.IDisableSceneMusic? FbInstance;

	protected IDisableSceneMusic_SetValue? PocoInterface;

	public virtual float? EndDelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndDelayTime;
			}
			return PocoInterface?.EndDelayTime;
		}
		set
		{
			GetOrCreatePoco().EndDelayTime = value;
		}
	}

	private IDisableSceneMusic_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableSceneMusic 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableSceneMusic_SetValue());
	}

	public static IDisableSceneMusic Create(Aki.TDConfigMgr.Quest.Fb.IDisableSceneMusic? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableSceneMusic
		{
			FbInstance = instance
		};
	}

	public static IDisableSceneMusic CreateFromSetValue(IDisableSceneMusic_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableSceneMusic
		{
			PocoInterface = value
		};
	}

	public IDisableSceneMusic_SetValue ToSetValue()
	{
		return new IDisableSceneMusic_SetValue
		{
			EndDelayTime = EndDelayTime
		};
	}
}
