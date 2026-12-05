using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkSequenceTransition
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkSequenceTransition? FbInstance;

	protected ITalkSequenceTransition_SetValue? PocoInterface;

	public virtual string OptionText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OptionText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.OptionText;
		}
		set
		{
			GetOrCreatePoco().OptionText = value;
		}
	}

	public virtual string OptionTextKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OptionTextKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.OptionTextKey;
		}
		set
		{
			GetOrCreatePoco().OptionTextKey = value;
		}
	}

	public virtual int NextSequenceIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NextSequenceIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.NextSequenceIndex;
		}
		set
		{
			GetOrCreatePoco().NextSequenceIndex = value;
		}
	}

	private ITalkSequenceTransition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkSequenceTransition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkSequenceTransition_SetValue());
	}

	public static ITalkSequenceTransition Create(Aki.TDConfigMgr.Action.Fb.ITalkSequenceTransition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkSequenceTransition
		{
			FbInstance = instance
		};
	}

	public static ITalkSequenceTransition CreateFromSetValue(ITalkSequenceTransition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkSequenceTransition
		{
			PocoInterface = value
		};
	}

	public ITalkSequenceTransition_SetValue ToSetValue()
	{
		return new ITalkSequenceTransition_SetValue
		{
			OptionText = OptionText,
			OptionTextKey = OptionTextKey,
			NextSequenceIndex = NextSequenceIndex
		};
	}
}
