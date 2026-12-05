using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAdjustFixedLookAtTargetBase
{
	protected Aki.TDConfigMgr.Action.Fb.IAdjustFixedLookAtTargetBase? FbInstance;

	protected IAdjustFixedLookAtTargetBase_SetValue? PocoInterface;

	public virtual EFixedLookAtTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFixedLookAtTargetType.RangeEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAdjustFixedLookAtTargetBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAdjustFixedLookAtTargetBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAdjustFixedLookAtTargetBase_SetValue());
	}

	public static IAdjustFixedLookAtTargetBase Create(Aki.TDConfigMgr.Action.Fb.IAdjustFixedLookAtTargetBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAdjustFixedLookAtTargetBase
		{
			FbInstance = instance
		};
	}

	public static IAdjustFixedLookAtTargetBase CreateFromSetValue(IAdjustFixedLookAtTargetBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAdjustFixedLookAtTargetBase
		{
			PocoInterface = value
		};
	}

	public IAdjustFixedLookAtTargetBase_SetValue ToSetValue()
	{
		return new IAdjustFixedLookAtTargetBase_SetValue
		{
			Type = Type
		};
	}
}
