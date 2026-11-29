using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITrapDefenseTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITrapDefenseTip? FbInstance;

	protected new ITrapDefenseTip_SetValue? PocoInterface;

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

	public virtual ETrapDefenseTipType TipType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TipType;
			}
			if (PocoInterface == null)
			{
				return ETrapDefenseTipType.OpenNewAreaTip;
			}
			return PocoInterface.TipType;
		}
		set
		{
			GetOrCreatePoco().TipType = value;
		}
	}

	private ITrapDefenseTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefenseTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefenseTip_SetValue());
	}

	public static ITrapDefenseTip Create(Aki.TDConfigMgr.Action.Fb.ITrapDefenseTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefenseTip
		{
			FbInstance = instance
		};
	}

	public static ITrapDefenseTip CreateFromSetValue(ITrapDefenseTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefenseTip
		{
			PocoInterface = value
		};
	}

	public new ITrapDefenseTip_SetValue ToSetValue()
	{
		return new ITrapDefenseTip_SetValue
		{
			Type = Type,
			MainText = MainText,
			TipType = TipType
		};
	}
}
