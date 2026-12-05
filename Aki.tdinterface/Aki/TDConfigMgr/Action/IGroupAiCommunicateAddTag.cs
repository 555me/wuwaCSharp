using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGroupAiCommunicateAddTag : IGroupAiCommunicateMode
{
	protected new Aki.TDConfigMgr.Action.Fb.IGroupAiCommunicateAddTag? FbInstance;

	protected new IGroupAiCommunicateAddTag_SetValue? PocoInterface;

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

	private IGroupAiCommunicateAddTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiCommunicateAddTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiCommunicateAddTag_SetValue());
	}

	public static IGroupAiCommunicateAddTag Create(Aki.TDConfigMgr.Action.Fb.IGroupAiCommunicateAddTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiCommunicateAddTag
		{
			FbInstance = instance
		};
	}

	public static IGroupAiCommunicateAddTag CreateFromSetValue(IGroupAiCommunicateAddTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiCommunicateAddTag
		{
			PocoInterface = value
		};
	}

	public new IGroupAiCommunicateAddTag_SetValue ToSetValue()
	{
		return new IGroupAiCommunicateAddTag_SetValue
		{
			Type = Type,
			Tags = Tags
		};
	}
}
