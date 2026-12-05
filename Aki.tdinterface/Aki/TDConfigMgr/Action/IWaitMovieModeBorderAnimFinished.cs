using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWaitMovieModeBorderAnimFinished : IEnterMovieModeDurationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IWaitMovieModeBorderAnimFinished? FbInstance;

	protected new IWaitMovieModeBorderAnimFinished_SetValue? PocoInterface;

	public override EEnterMovieModeDurationType Type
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

	private IWaitMovieModeBorderAnimFinished_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWaitMovieModeBorderAnimFinished 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWaitMovieModeBorderAnimFinished_SetValue());
	}

	public static IWaitMovieModeBorderAnimFinished Create(Aki.TDConfigMgr.Action.Fb.IWaitMovieModeBorderAnimFinished? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWaitMovieModeBorderAnimFinished
		{
			FbInstance = instance
		};
	}

	public static IWaitMovieModeBorderAnimFinished CreateFromSetValue(IWaitMovieModeBorderAnimFinished_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWaitMovieModeBorderAnimFinished
		{
			PocoInterface = value
		};
	}

	public new IWaitMovieModeBorderAnimFinished_SetValue ToSetValue()
	{
		return new IWaitMovieModeBorderAnimFinished_SetValue
		{
			Type = Type
		};
	}
}
