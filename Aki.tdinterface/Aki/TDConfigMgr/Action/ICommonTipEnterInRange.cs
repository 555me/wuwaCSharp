using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipEnterInRange : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipEnterInRange? FbInstance;

	protected new ICommonTipEnterInRange_SetValue? PocoInterface;

	public override ECommonTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string TidText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidText;
		}
		set
		{
			GetOrCreatePoco().TidText = value;
		}
	}

	public virtual string? EdTidText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidText = value;
		}
	}

	private ICommonTipEnterInRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipEnterInRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipEnterInRange_SetValue());
	}

	public static ICommonTipEnterInRange Create(Aki.TDConfigMgr.Action.Fb.ICommonTipEnterInRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipEnterInRange
		{
			FbInstance = instance
		};
	}

	public static ICommonTipEnterInRange CreateFromSetValue(ICommonTipEnterInRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipEnterInRange
		{
			PocoInterface = value
		};
	}

	public new ICommonTipEnterInRange_SetValue ToSetValue()
	{
		return new ICommonTipEnterInRange_SetValue
		{
			Type = Type,
			TidText = TidText,
			EdTidText = EdTidText
		};
	}
}
