using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INewSplineMoveType
{
	protected Aki.TDConfigMgr.Action.Fb.INewSplineMoveType? FbInstance;

	protected INewSplineMoveType_SetValue? PocoInterface;

	public virtual ENewSplineMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENewSplineMoveType.FrontAxleTracking;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INewSplineMoveType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INewSplineMoveType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INewSplineMoveType_SetValue());
	}

	public static INewSplineMoveType Create(Aki.TDConfigMgr.Action.Fb.INewSplineMoveType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INewSplineMoveType
		{
			FbInstance = instance
		};
	}

	public static INewSplineMoveType CreateFromSetValue(INewSplineMoveType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INewSplineMoveType
		{
			PocoInterface = value
		};
	}

	public INewSplineMoveType_SetValue ToSetValue()
	{
		return new INewSplineMoveType_SetValue
		{
			Type = Type
		};
	}
}
