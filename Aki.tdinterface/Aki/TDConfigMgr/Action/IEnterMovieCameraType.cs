using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnterMovieCameraType
{
	protected Aki.TDConfigMgr.Action.Fb.IEnterMovieCameraType? FbInstance;

	protected IEnterMovieCameraType_SetValue? PocoInterface;

	public virtual EMovieCameraType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMovieCameraType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEnterMovieCameraType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterMovieCameraType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterMovieCameraType_SetValue());
	}

	public static IEnterMovieCameraType Create(Aki.TDConfigMgr.Action.Fb.IEnterMovieCameraType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterMovieCameraType
		{
			FbInstance = instance
		};
	}

	public static IEnterMovieCameraType CreateFromSetValue(IEnterMovieCameraType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterMovieCameraType
		{
			PocoInterface = value
		};
	}

	public IEnterMovieCameraType_SetValue ToSetValue()
	{
		return new IEnterMovieCameraType_SetValue
		{
			Type = Type
		};
	}
}
