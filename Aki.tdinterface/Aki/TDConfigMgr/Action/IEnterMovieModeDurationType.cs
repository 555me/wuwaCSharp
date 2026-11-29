using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnterMovieModeDurationType
{
	protected Aki.TDConfigMgr.Action.Fb.IEnterMovieModeDurationType? FbInstance;

	protected IEnterMovieModeDurationType_SetValue? PocoInterface;

	public virtual EEnterMovieModeDurationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnterMovieModeDurationType.BorderAnimFinished;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEnterMovieModeDurationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterMovieModeDurationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterMovieModeDurationType_SetValue());
	}

	public static IEnterMovieModeDurationType Create(Aki.TDConfigMgr.Action.Fb.IEnterMovieModeDurationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterMovieModeDurationType
		{
			FbInstance = instance
		};
	}

	public static IEnterMovieModeDurationType CreateFromSetValue(IEnterMovieModeDurationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterMovieModeDurationType
		{
			PocoInterface = value
		};
	}

	public IEnterMovieModeDurationType_SetValue ToSetValue()
	{
		return new IEnterMovieModeDurationType_SetValue
		{
			Type = Type
		};
	}
}
