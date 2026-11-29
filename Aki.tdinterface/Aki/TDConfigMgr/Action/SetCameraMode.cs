using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetCameraMode : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetCameraMode? FbInstance;

	protected SetCameraMode_SetValue? PocoInterface;

	public virtual string Mode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mode;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mode;
		}
		set
		{
			GetOrCreatePoco().Mode = value;
		}
	}

	private SetCameraMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetCameraMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetCameraMode_SetValue());
	}

	public static SetCameraMode Create(Aki.TDConfigMgr.Action.Fb.SetCameraMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetCameraMode
		{
			FbInstance = instance
		};
	}

	public static SetCameraMode CreateFromSetValue(SetCameraMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetCameraMode
		{
			PocoInterface = value
		};
	}

	public SetCameraMode_SetValue ToSetValue()
	{
		return new SetCameraMode_SetValue
		{
			Mode = Mode
		};
	}
}
