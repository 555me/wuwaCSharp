using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckSpringFestivalGuessJokerCompleted : ICheckSpringFestivalGameplayType
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICheckSpringFestivalGuessJokerCompleted? FbInstance;

	protected new ICheckSpringFestivalGuessJokerCompleted_SetValue? PocoInterface;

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

	private ICheckSpringFestivalGuessJokerCompleted_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckSpringFestivalGuessJokerCompleted 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckSpringFestivalGuessJokerCompleted_SetValue());
	}

	public static ICheckSpringFestivalGuessJokerCompleted Create(Aki.TDConfigMgr.Quest.Fb.ICheckSpringFestivalGuessJokerCompleted? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckSpringFestivalGuessJokerCompleted
		{
			FbInstance = instance
		};
	}

	public static ICheckSpringFestivalGuessJokerCompleted CreateFromSetValue(ICheckSpringFestivalGuessJokerCompleted_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckSpringFestivalGuessJokerCompleted
		{
			PocoInterface = value
		};
	}

	public new ICheckSpringFestivalGuessJokerCompleted_SetValue ToSetValue()
	{
		return new ICheckSpringFestivalGuessJokerCompleted_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
