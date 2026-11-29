using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGroupAiCommunicateRemoveTag : IGroupAiCommunicateMode
{
	protected new Aki.TDConfigMgr.Action.Fb.IGroupAiCommunicateRemoveTag? FbInstance;

	protected new IGroupAiCommunicateRemoveTag_SetValue? PocoInterface;

	public override EGroupAiCommunicateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGroupAiCommunicateType.AddTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<string> Tags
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

	private IGroupAiCommunicateRemoveTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiCommunicateRemoveTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiCommunicateRemoveTag_SetValue());
	}

	public static IGroupAiCommunicateRemoveTag Create(Aki.TDConfigMgr.Action.Fb.IGroupAiCommunicateRemoveTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiCommunicateRemoveTag
		{
			FbInstance = instance
		};
	}

	public static IGroupAiCommunicateRemoveTag CreateFromSetValue(IGroupAiCommunicateRemoveTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiCommunicateRemoveTag
		{
			PocoInterface = value
		};
	}

	public new IGroupAiCommunicateRemoveTag_SetValue ToSetValue()
	{
		return new IGroupAiCommunicateRemoveTag_SetValue
		{
			Type = Type,
			Tags = Tags
		};
	}
}
