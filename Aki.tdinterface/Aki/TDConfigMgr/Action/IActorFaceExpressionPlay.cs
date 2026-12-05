using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFaceExpressionPlay : IActorFaceExpressionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorFaceExpressionPlay? FbInstance;

	protected new IActorFaceExpressionPlay_SetValue? PocoInterface;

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

	public virtual int FaceExpressionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceExpressionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FaceExpressionId;
		}
		set
		{
			GetOrCreatePoco().FaceExpressionId = value;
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

	private IActorFaceExpressionPlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFaceExpressionPlay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFaceExpressionPlay_SetValue());
	}

	public static IActorFaceExpressionPlay Create(Aki.TDConfigMgr.Action.Fb.IActorFaceExpressionPlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFaceExpressionPlay
		{
			FbInstance = instance
		};
	}

	public static IActorFaceExpressionPlay CreateFromSetValue(IActorFaceExpressionPlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFaceExpressionPlay
		{
			PocoInterface = value
		};
	}

	public new IActorFaceExpressionPlay_SetValue ToSetValue()
	{
		return new IActorFaceExpressionPlay_SetValue
		{
			Type = Type,
			FaceExpressionId = FaceExpressionId,
			DelayTime = DelayTime
		};
	}
}
