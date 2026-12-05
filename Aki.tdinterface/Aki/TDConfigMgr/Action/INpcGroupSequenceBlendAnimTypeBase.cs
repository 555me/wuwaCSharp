using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcGroupSequenceBlendAnimTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceBlendAnimTypeBase? FbInstance;

	protected INpcGroupSequenceBlendAnimTypeBase_SetValue? PocoInterface;

	public virtual ENpcGroupSequenceBlendAnimType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupSequenceBlendAnimType.AnimSequence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INpcGroupSequenceBlendAnimTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcGroupSequenceBlendAnimTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcGroupSequenceBlendAnimTypeBase_SetValue());
	}

	public static INpcGroupSequenceBlendAnimTypeBase Create(Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceBlendAnimTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcGroupSequenceBlendAnimTypeBase
		{
			FbInstance = instance
		};
	}

	public static INpcGroupSequenceBlendAnimTypeBase CreateFromSetValue(INpcGroupSequenceBlendAnimTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcGroupSequenceBlendAnimTypeBase
		{
			PocoInterface = value
		};
	}

	public INpcGroupSequenceBlendAnimTypeBase_SetValue ToSetValue()
	{
		return new INpcGroupSequenceBlendAnimTypeBase_SetValue
		{
			Type = Type
		};
	}
}
