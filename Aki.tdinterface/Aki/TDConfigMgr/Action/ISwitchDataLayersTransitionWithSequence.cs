using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchDataLayersTransitionWithSequence : ISwitchDataLayersTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchDataLayersTransitionWithSequence? FbInstance;

	protected new ISwitchDataLayersTransitionWithSequence_SetValue? PocoInterface;

	public override ESwitchDataLayersTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESwitchDataLayersTransitionType.Sequence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string SequencePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SequencePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SequencePath;
		}
		set
		{
			GetOrCreatePoco().SequencePath = value;
		}
	}

	public virtual string? SeqMarkBeforeModifyMat
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SeqMarkBeforeModifyMat;
			}
			return PocoInterface?.SeqMarkBeforeModifyMat;
		}
		set
		{
			GetOrCreatePoco().SeqMarkBeforeModifyMat = value;
		}
	}

	private ISwitchDataLayersTransitionWithSequence_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchDataLayersTransitionWithSequence 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchDataLayersTransitionWithSequence_SetValue());
	}

	public static ISwitchDataLayersTransitionWithSequence Create(Aki.TDConfigMgr.Action.Fb.ISwitchDataLayersTransitionWithSequence? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchDataLayersTransitionWithSequence
		{
			FbInstance = instance
		};
	}

	public static ISwitchDataLayersTransitionWithSequence CreateFromSetValue(ISwitchDataLayersTransitionWithSequence_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchDataLayersTransitionWithSequence
		{
			PocoInterface = value
		};
	}

	public new ISwitchDataLayersTransitionWithSequence_SetValue ToSetValue()
	{
		return new ISwitchDataLayersTransitionWithSequence_SetValue
		{
			Type = Type,
			SequencePath = SequencePath,
			SeqMarkBeforeModifyMat = SeqMarkBeforeModifyMat
		};
	}
}
