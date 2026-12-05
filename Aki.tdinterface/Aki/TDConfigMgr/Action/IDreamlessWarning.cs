using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDreamlessWarning : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDreamlessWarning? FbInstance;

	protected new IDreamlessWarning_SetValue? PocoInterface;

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

	private IDreamlessWarning_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDreamlessWarning 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDreamlessWarning_SetValue());
	}

	public static IDreamlessWarning Create(Aki.TDConfigMgr.Action.Fb.IDreamlessWarning? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDreamlessWarning
		{
			FbInstance = instance
		};
	}

	public static IDreamlessWarning CreateFromSetValue(IDreamlessWarning_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDreamlessWarning
		{
			PocoInterface = value
		};
	}

	public new IDreamlessWarning_SetValue ToSetValue()
	{
		return new IDreamlessWarning_SetValue
		{
			Type = Type,
			WarningText = WarningText
		};
	}
}
