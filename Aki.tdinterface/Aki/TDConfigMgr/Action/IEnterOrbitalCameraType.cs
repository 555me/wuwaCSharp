using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnterOrbitalCameraType
{
	protected Aki.TDConfigMgr.Action.Fb.IEnterOrbitalCameraType? FbInstance;

	protected IEnterOrbitalCameraType_SetValue? PocoInterface;

	public virtual EEnterOrbitalCameraType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnterOrbitalCameraType.ControlByMove;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEnterOrbitalCameraType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterOrbitalCameraType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterOrbitalCameraType_SetValue());
	}

	public static IEnterOrbitalCameraType Create(Aki.TDConfigMgr.Action.Fb.IEnterOrbitalCameraType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterOrbitalCameraType
		{
			FbInstance = instance
		};
	}

	public static IEnterOrbitalCameraType CreateFromSetValue(IEnterOrbitalCameraType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterOrbitalCameraType
		{
			PocoInterface = value
		};
	}

	public IEnterOrbitalCameraType_SetValue ToSetValue()
	{
		return new IEnterOrbitalCameraType_SetValue
		{
			Type = Type
		};
	}
}
