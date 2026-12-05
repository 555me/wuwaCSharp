using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IReignsSetUiEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.IReignsSetUiEffect? FbInstance;

	protected IReignsSetUiEffect_SetValue? PocoInterface;

	public virtual string Effect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Effect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Effect;
		}
		set
		{
			GetOrCreatePoco().Effect = value;
		}
	}

	public virtual bool IsVisible
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsVisible;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsVisible;
		}
		set
		{
			GetOrCreatePoco().IsVisible = value;
		}
	}

	private IReignsSetUiEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IReignsSetUiEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IReignsSetUiEffect_SetValue());
	}

	public static IReignsSetUiEffect Create(Aki.TDConfigMgr.Action.Fb.IReignsSetUiEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IReignsSetUiEffect
		{
			FbInstance = instance
		};
	}

	public static IReignsSetUiEffect CreateFromSetValue(IReignsSetUiEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IReignsSetUiEffect
		{
			PocoInterface = value
		};
	}

	public IReignsSetUiEffect_SetValue ToSetValue()
	{
		return new IReignsSetUiEffect_SetValue
		{
			Effect = Effect,
			IsVisible = IsVisible
		};
	}
}
