using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipFirstComplete : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipFirstComplete? FbInstance;

	protected new ICommonTipFirstComplete_SetValue? PocoInterface;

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

	private ICommonTipFirstComplete_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipFirstComplete 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipFirstComplete_SetValue());
	}

	public static ICommonTipFirstComplete Create(Aki.TDConfigMgr.Action.Fb.ICommonTipFirstComplete? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipFirstComplete
		{
			FbInstance = instance
		};
	}

	public static ICommonTipFirstComplete CreateFromSetValue(ICommonTipFirstComplete_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipFirstComplete
		{
			PocoInterface = value
		};
	}

	public new ICommonTipFirstComplete_SetValue ToSetValue()
	{
		return new ICommonTipFirstComplete_SetValue
		{
			Type = Type,
			TidText = TidText,
			EdTidText = EdTidText
		};
	}
}
