using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFaceExpression
{
	protected Aki.TDConfigMgr.Action.Fb.IActorFaceExpression? FbInstance;

	protected IActorFaceExpression_SetValue? PocoInterface;

	public virtual int ActorIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ActorIndex;
		}
		set
		{
			GetOrCreatePoco().ActorIndex = value;
		}
	}

	public virtual IActorFaceExpressionType FaceExpression
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceExpression;
			}
			return PocoInterface?.FaceExpression;
		}
		set
		{
			GetOrCreatePoco().FaceExpression = value;
		}
	}

	private IActorFaceExpression_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFaceExpression 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFaceExpression_SetValue());
	}

	public static IActorFaceExpression Create(Aki.TDConfigMgr.Action.Fb.IActorFaceExpression? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFaceExpression
		{
			FbInstance = instance
		};
	}

	public static IActorFaceExpression CreateFromSetValue(IActorFaceExpression_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFaceExpression
		{
			PocoInterface = value
		};
	}

	public IActorFaceExpression_SetValue ToSetValue()
	{
		return new IActorFaceExpression_SetValue
		{
			ActorIndex = ActorIndex,
			FaceExpression = FaceExpression
		};
	}
}
