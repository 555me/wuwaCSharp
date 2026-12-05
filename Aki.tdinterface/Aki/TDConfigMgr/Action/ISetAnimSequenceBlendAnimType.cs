using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetAnimSequenceBlendAnimType : IBlendAnimTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetAnimSequenceBlendAnimType? FbInstance;

	protected new ISetAnimSequenceBlendAnimType_SetValue? PocoInterface;

	public override EBlendAnimType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBlendAnimType.StateMachine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string AnimSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnimSequence;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AnimSequence;
		}
		set
		{
			GetOrCreatePoco().AnimSequence = value;
		}
	}

	public virtual float? ProtectTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProtectTime;
			}
			return PocoInterface?.ProtectTime;
		}
		set
		{
			GetOrCreatePoco().ProtectTime = value;
		}
	}

	private ISetAnimSequenceBlendAnimType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetAnimSequenceBlendAnimType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetAnimSequenceBlendAnimType_SetValue());
	}

	public static ISetAnimSequenceBlendAnimType Create(Aki.TDConfigMgr.Action.Fb.ISetAnimSequenceBlendAnimType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetAnimSequenceBlendAnimType
		{
			FbInstance = instance
		};
	}

	public static ISetAnimSequenceBlendAnimType CreateFromSetValue(ISetAnimSequenceBlendAnimType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetAnimSequenceBlendAnimType
		{
			PocoInterface = value
		};
	}

	public new ISetAnimSequenceBlendAnimType_SetValue ToSetValue()
	{
		return new ISetAnimSequenceBlendAnimType_SetValue
		{
			Type = Type,
			AnimSequence = AnimSequence,
			ProtectTime = ProtectTime
		};
	}
}
