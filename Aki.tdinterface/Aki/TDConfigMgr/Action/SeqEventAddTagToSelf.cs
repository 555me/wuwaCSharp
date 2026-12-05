using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SeqEventAddTagToSelf : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SeqEventAddTagToSelf? FbInstance;

	protected SeqEventAddTagToSelf_SetValue? PocoInterface;

	public virtual List<int> Tags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Tags;
			}
			return PocoInterface?.Tags;
		}
		set
		{
			GetOrCreatePoco().Tags = value;
		}
	}

	private SeqEventAddTagToSelf_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SeqEventAddTagToSelf 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SeqEventAddTagToSelf_SetValue());
	}

	public static SeqEventAddTagToSelf Create(Aki.TDConfigMgr.Action.Fb.SeqEventAddTagToSelf? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SeqEventAddTagToSelf
		{
			FbInstance = instance
		};
	}

	public static SeqEventAddTagToSelf CreateFromSetValue(SeqEventAddTagToSelf_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SeqEventAddTagToSelf
		{
			PocoInterface = value
		};
	}

	public SeqEventAddTagToSelf_SetValue ToSetValue()
	{
		return new SeqEventAddTagToSelf_SetValue
		{
			Tags = Tags
		};
	}
}
