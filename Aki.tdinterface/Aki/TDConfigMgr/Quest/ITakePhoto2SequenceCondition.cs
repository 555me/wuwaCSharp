using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2SequenceCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2SequenceCondition? FbInstance;

	protected ITakePhoto2SequenceCondition_SetValue? PocoInterface;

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

	private ITakePhoto2SequenceCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2SequenceCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2SequenceCondition_SetValue());
	}

	public static ITakePhoto2SequenceCondition Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2SequenceCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2SequenceCondition
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2SequenceCondition CreateFromSetValue(ITakePhoto2SequenceCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2SequenceCondition
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2SequenceCondition_SetValue ToSetValue()
	{
		return new ITakePhoto2SequenceCondition_SetValue
		{
			SequencePath = SequencePath
		};
	}
}
