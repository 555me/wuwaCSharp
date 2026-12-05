using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifyTipText : IInteractEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.IModifyTipText? FbInstance;

	protected new IModifyTipText_SetValue? PocoInterface;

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

	public virtual string TipText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TipText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TipText;
		}
		set
		{
			GetOrCreatePoco().TipText = value;
		}
	}

	private IModifyTipText_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModifyTipText 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModifyTipText_SetValue());
	}

	public static IModifyTipText Create(Aki.TDConfigMgr.Action.Fb.IModifyTipText? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifyTipText
		{
			FbInstance = instance
		};
	}

	public static IModifyTipText CreateFromSetValue(IModifyTipText_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifyTipText
		{
			PocoInterface = value
		};
	}

	public new IModifyTipText_SetValue ToSetValue()
	{
		return new IModifyTipText_SetValue
		{
			Type = Type,
			DelayTime = DelayTime,
			TipText = TipText
		};
	}
}
