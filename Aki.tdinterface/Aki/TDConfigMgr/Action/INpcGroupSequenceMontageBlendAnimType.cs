using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcGroupSequenceMontageBlendAnimType : INpcGroupSequenceBlendAnimTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceMontageBlendAnimType? FbInstance;

	protected new INpcGroupSequenceMontageBlendAnimType_SetValue? PocoInterface;

	public override ENpcGroupSequenceBlendAnimType Type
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

	public virtual int MontageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MontageId;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
		}
	}

	private INpcGroupSequenceMontageBlendAnimType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcGroupSequenceMontageBlendAnimType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcGroupSequenceMontageBlendAnimType_SetValue());
	}

	public static INpcGroupSequenceMontageBlendAnimType Create(Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceMontageBlendAnimType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcGroupSequenceMontageBlendAnimType
		{
			FbInstance = instance
		};
	}

	public static INpcGroupSequenceMontageBlendAnimType CreateFromSetValue(INpcGroupSequenceMontageBlendAnimType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcGroupSequenceMontageBlendAnimType
		{
			PocoInterface = value
		};
	}

	public new INpcGroupSequenceMontageBlendAnimType_SetValue ToSetValue()
	{
		return new INpcGroupSequenceMontageBlendAnimType_SetValue
		{
			Type = Type,
			MontageId = MontageId
		};
	}
}
