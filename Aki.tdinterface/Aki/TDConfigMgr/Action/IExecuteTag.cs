using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExecuteTag : IInteractEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.IExecuteTag? FbInstance;

	protected new IExecuteTag_SetValue? PocoInterface;

	public override EInteractEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractEffectType.ModifyTipText;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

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

	private IExecuteTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExecuteTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExecuteTag_SetValue());
	}

	public static IExecuteTag Create(Aki.TDConfigMgr.Action.Fb.IExecuteTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExecuteTag
		{
			FbInstance = instance
		};
	}

	public static IExecuteTag CreateFromSetValue(IExecuteTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExecuteTag
		{
			PocoInterface = value
		};
	}

	public new IExecuteTag_SetValue ToSetValue()
	{
		return new IExecuteTag_SetValue
		{
			Type = Type,
			DelayTime = DelayTime,
			Tags = Tags
		};
	}
}
