using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipGeneralFloatingTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipGeneralFloatingTip? FbInstance;

	protected new ICommonTipGeneralFloatingTip_SetValue? PocoInterface;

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

	public virtual string TidMainText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidMainText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidMainText;
		}
		set
		{
			GetOrCreatePoco().TidMainText = value;
		}
	}

	public virtual string? EdTidMainText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidMainText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidMainText = value;
		}
	}

	private ICommonTipGeneralFloatingTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipGeneralFloatingTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipGeneralFloatingTip_SetValue());
	}

	public static ICommonTipGeneralFloatingTip Create(Aki.TDConfigMgr.Action.Fb.ICommonTipGeneralFloatingTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipGeneralFloatingTip
		{
			FbInstance = instance
		};
	}

	public static ICommonTipGeneralFloatingTip CreateFromSetValue(ICommonTipGeneralFloatingTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipGeneralFloatingTip
		{
			PocoInterface = value
		};
	}

	public new ICommonTipGeneralFloatingTip_SetValue ToSetValue()
	{
		return new ICommonTipGeneralFloatingTip_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			EdTidMainText = EdTidMainText
		};
	}
}
