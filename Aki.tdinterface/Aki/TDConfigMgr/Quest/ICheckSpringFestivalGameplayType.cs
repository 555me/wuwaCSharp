using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckSpringFestivalGameplayType
{
	protected Aki.TDConfigMgr.Quest.Fb.ICheckSpringFestivalGameplayType? FbInstance;

	protected ICheckSpringFestivalGameplayType_SetValue? PocoInterface;

	public virtual ESpringFestivalGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpringFestivalGameplayType.MixDrinks;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICheckSpringFestivalGameplayType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckSpringFestivalGameplayType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckSpringFestivalGameplayType_SetValue());
	}

	public static ICheckSpringFestivalGameplayType Create(Aki.TDConfigMgr.Quest.Fb.ICheckSpringFestivalGameplayType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckSpringFestivalGameplayType
		{
			FbInstance = instance
		};
	}

	public static ICheckSpringFestivalGameplayType CreateFromSetValue(ICheckSpringFestivalGameplayType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckSpringFestivalGameplayType
		{
			PocoInterface = value
		};
	}

	public ICheckSpringFestivalGameplayType_SetValue ToSetValue()
	{
		return new ICheckSpringFestivalGameplayType_SetValue
		{
			Type = Type
		};
	}
}
