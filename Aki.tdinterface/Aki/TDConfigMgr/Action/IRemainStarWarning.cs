using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemainStarWarning : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemainStarWarning? FbInstance;

	protected new IRemainStarWarning_SetValue? PocoInterface;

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

	private IRemainStarWarning_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemainStarWarning 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemainStarWarning_SetValue());
	}

	public static IRemainStarWarning Create(Aki.TDConfigMgr.Action.Fb.IRemainStarWarning? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemainStarWarning
		{
			FbInstance = instance
		};
	}

	public static IRemainStarWarning CreateFromSetValue(IRemainStarWarning_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemainStarWarning
		{
			PocoInterface = value
		};
	}

	public new IRemainStarWarning_SetValue ToSetValue()
	{
		return new IRemainStarWarning_SetValue
		{
			Type = Type,
			WarningText = WarningText
		};
	}
}
