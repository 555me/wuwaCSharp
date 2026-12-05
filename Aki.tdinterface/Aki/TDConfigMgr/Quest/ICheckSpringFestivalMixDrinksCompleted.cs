using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckSpringFestivalMixDrinksCompleted : ICheckSpringFestivalGameplayType
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICheckSpringFestivalMixDrinksCompleted? FbInstance;

	protected new ICheckSpringFestivalMixDrinksCompleted_SetValue? PocoInterface;

	public override ESpringFestivalGameplayType Type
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

	public virtual int? Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			return PocoInterface?.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ICheckSpringFestivalMixDrinksCompleted_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckSpringFestivalMixDrinksCompleted 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckSpringFestivalMixDrinksCompleted_SetValue());
	}

	public static ICheckSpringFestivalMixDrinksCompleted Create(Aki.TDConfigMgr.Quest.Fb.ICheckSpringFestivalMixDrinksCompleted? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckSpringFestivalMixDrinksCompleted
		{
			FbInstance = instance
		};
	}

	public static ICheckSpringFestivalMixDrinksCompleted CreateFromSetValue(ICheckSpringFestivalMixDrinksCompleted_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckSpringFestivalMixDrinksCompleted
		{
			PocoInterface = value
		};
	}

	public new ICheckSpringFestivalMixDrinksCompleted_SetValue ToSetValue()
	{
		return new ICheckSpringFestivalMixDrinksCompleted_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
