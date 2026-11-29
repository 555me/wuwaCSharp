using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBlackCatWarning : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBlackCatWarning? FbInstance;

	protected new IBlackCatWarning_SetValue? PocoInterface;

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

	public virtual string WarningText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WarningText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.WarningText;
		}
		set
		{
			GetOrCreatePoco().WarningText = value;
		}
	}

	private IBlackCatWarning_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBlackCatWarning 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBlackCatWarning_SetValue());
	}

	public static IBlackCatWarning Create(Aki.TDConfigMgr.Action.Fb.IBlackCatWarning? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlackCatWarning
		{
			FbInstance = instance
		};
	}

	public static IBlackCatWarning CreateFromSetValue(IBlackCatWarning_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlackCatWarning
		{
			PocoInterface = value
		};
	}

	public new IBlackCatWarning_SetValue ToSetValue()
	{
		return new IBlackCatWarning_SetValue
		{
			Type = Type,
			WarningText = WarningText
		};
	}
}
