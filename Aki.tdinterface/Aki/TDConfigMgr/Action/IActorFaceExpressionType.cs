using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFaceExpressionType
{
	protected Aki.TDConfigMgr.Action.Fb.IActorFaceExpressionType? FbInstance;

	protected IActorFaceExpressionType_SetValue? PocoInterface;

	public virtual EActorFaceExpressionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorFaceExpressionType.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IActorFaceExpressionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFaceExpressionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFaceExpressionType_SetValue());
	}

	public static IActorFaceExpressionType Create(Aki.TDConfigMgr.Action.Fb.IActorFaceExpressionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFaceExpressionType
		{
			FbInstance = instance
		};
	}

	public static IActorFaceExpressionType CreateFromSetValue(IActorFaceExpressionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFaceExpressionType
		{
			PocoInterface = value
		};
	}

	public IActorFaceExpressionType_SetValue ToSetValue()
	{
		return new IActorFaceExpressionType_SetValue
		{
			Type = Type
		};
	}
}
