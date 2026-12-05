using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupAiEcologyGameplayAbp
{
	protected Aki.TDConfigMgr.Component.Fb.IGroupAiEcologyGameplayAbp? FbInstance;

	protected IGroupAiEcologyGameplayAbp_SetValue? PocoInterface;

	public virtual EGroupAiEcologyGameplayType GameplayType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GameplayType;
			}
			if (PocoInterface == null)
			{
				return EGroupAiEcologyGameplayType.FloatParade;
			}
			return PocoInterface.GameplayType;
		}
		set
		{
			GetOrCreatePoco().GameplayType = value;
		}
	}

	private IGroupAiEcologyGameplayAbp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiEcologyGameplayAbp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiEcologyGameplayAbp_SetValue());
	}

	public static IGroupAiEcologyGameplayAbp Create(Aki.TDConfigMgr.Component.Fb.IGroupAiEcologyGameplayAbp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiEcologyGameplayAbp
		{
			FbInstance = instance
		};
	}

	public static IGroupAiEcologyGameplayAbp CreateFromSetValue(IGroupAiEcologyGameplayAbp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiEcologyGameplayAbp
		{
			PocoInterface = value
		};
	}

	public IGroupAiEcologyGameplayAbp_SetValue ToSetValue()
	{
		return new IGroupAiEcologyGameplayAbp_SetValue
		{
			GameplayType = GameplayType
		};
	}
}
