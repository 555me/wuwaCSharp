using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlipperTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlipperTip? FbInstance;

	protected new IFlipperTip_SetValue? PocoInterface;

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

	public virtual string TidSubText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidSubText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidSubText;
		}
		set
		{
			GetOrCreatePoco().TidSubText = value;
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

	public virtual string? EdTidSubText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidSubText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidSubText = value;
		}
	}

	private IFlipperTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlipperTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlipperTip_SetValue());
	}

	public static IFlipperTip Create(Aki.TDConfigMgr.Action.Fb.IFlipperTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlipperTip
		{
			FbInstance = instance
		};
	}

	public static IFlipperTip CreateFromSetValue(IFlipperTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlipperTip
		{
			PocoInterface = value
		};
	}

	public new IFlipperTip_SetValue ToSetValue()
	{
		return new IFlipperTip_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			TidSubText = TidSubText,
			EdTidMainText = EdTidMainText,
			EdTidSubText = EdTidSubText
		};
	}
}
