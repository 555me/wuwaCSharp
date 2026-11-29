using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPunishReport : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPunishReport? FbInstance;

	protected new IPunishReport_SetValue? PocoInterface;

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

	public virtual string MainText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MainText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MainText;
		}
		set
		{
			GetOrCreatePoco().MainText = value;
		}
	}

	public virtual string SubText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SubText;
		}
		set
		{
			GetOrCreatePoco().SubText = value;
		}
	}

	public virtual EPunishReportShowType? ShowType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowType;
			}
			return PocoInterface?.ShowType;
		}
		set
		{
			GetOrCreatePoco().ShowType = value;
		}
	}

	private IPunishReport_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPunishReport 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPunishReport_SetValue());
	}

	public static IPunishReport Create(Aki.TDConfigMgr.Action.Fb.IPunishReport? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPunishReport
		{
			FbInstance = instance
		};
	}

	public static IPunishReport CreateFromSetValue(IPunishReport_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPunishReport
		{
			PocoInterface = value
		};
	}

	public new IPunishReport_SetValue ToSetValue()
	{
		return new IPunishReport_SetValue
		{
			Type = Type,
			MainText = MainText,
			SubText = SubText,
			ShowType = ShowType
		};
	}
}
