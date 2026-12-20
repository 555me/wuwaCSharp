using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFaceExpressionStop : IActorFaceExpressionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorFaceExpressionStop? FbInstance;

	protected new IActorFaceExpressionStop_SetValue? PocoInterface;

	public override EActorFaceExpressionType Type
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

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	private IActorFaceExpressionStop_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IActorFaceExpressionStop_SetValue());
	}

	public static IActorFaceExpressionStop Create(Aki.TDConfigMgr.Action.Fb.IActorFaceExpressionStop? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFaceExpressionStop
		{
			FbInstance = instance
		};
	}

	public static IActorFaceExpressionStop CreateFromSetValue(IActorFaceExpressionStop_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFaceExpressionStop
		{
			PocoInterface = value
		};
	}

	public new IActorFaceExpressionStop_SetValue ToSetValue()
	{
		return new IActorFaceExpressionStop_SetValue
		{
			Type = Type,
			DelayTime = DelayTime
		};
	}
}
