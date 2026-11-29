using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowTalkCameraMotion
{
	protected Aki.TDConfigMgr.Action.Fb.IShowTalkCameraMotion? FbInstance;

	protected IShowTalkCameraMotion_SetValue? PocoInterface;

	public virtual EShowTalkCameraMotionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowTalkCameraMotionType.Preset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IShowTalkCameraMotion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowTalkCameraMotion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowTalkCameraMotion_SetValue());
	}

	public static IShowTalkCameraMotion Create(Aki.TDConfigMgr.Action.Fb.IShowTalkCameraMotion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowTalkCameraMotion
		{
			FbInstance = instance
		};
	}

	public static IShowTalkCameraMotion CreateFromSetValue(IShowTalkCameraMotion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowTalkCameraMotion
		{
			PocoInterface = value
		};
	}

	public IShowTalkCameraMotion_SetValue ToSetValue()
	{
		return new IShowTalkCameraMotion_SetValue
		{
			Type = Type
		};
	}
}
