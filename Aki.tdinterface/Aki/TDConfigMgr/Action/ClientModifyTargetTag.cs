using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientModifyTargetTag : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientModifyTargetTag? FbInstance;

	protected ClientModifyTargetTag_SetValue? PocoInterface;

	public virtual bool IsAddTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAddTag;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsAddTag;
		}
		set
		{
			GetOrCreatePoco().IsAddTag = value;
		}
	}

	public virtual IClientModifyTarget Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual List<string> PerformanceTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformanceTag;
			}
			return PocoInterface?.PerformanceTag;
		}
		set
		{
			GetOrCreatePoco().PerformanceTag = value;
		}
	}

	private ClientModifyTargetTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientModifyTargetTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientModifyTargetTag_SetValue());
	}

	public static ClientModifyTargetTag Create(Aki.TDConfigMgr.Action.Fb.ClientModifyTargetTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientModifyTargetTag
		{
			FbInstance = instance
		};
	}

	public static ClientModifyTargetTag CreateFromSetValue(ClientModifyTargetTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientModifyTargetTag
		{
			PocoInterface = value
		};
	}

	public ClientModifyTargetTag_SetValue ToSetValue()
	{
		return new ClientModifyTargetTag_SetValue
		{
			IsAddTag = IsAddTag,
			Target = Target,
			PerformanceTag = PerformanceTag
		};
	}
}
