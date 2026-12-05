using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWhiteCatWarning : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IWhiteCatWarning? FbInstance;

	protected new IWhiteCatWarning_SetValue? PocoInterface;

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

	private IWhiteCatWarning_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWhiteCatWarning 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWhiteCatWarning_SetValue());
	}

	public static IWhiteCatWarning Create(Aki.TDConfigMgr.Action.Fb.IWhiteCatWarning? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWhiteCatWarning
		{
			FbInstance = instance
		};
	}

	public static IWhiteCatWarning CreateFromSetValue(IWhiteCatWarning_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWhiteCatWarning
		{
			PocoInterface = value
		};
	}

	public new IWhiteCatWarning_SetValue ToSetValue()
	{
		return new IWhiteCatWarning_SetValue
		{
			Type = Type,
			WarningText = WarningText
		};
	}
}
