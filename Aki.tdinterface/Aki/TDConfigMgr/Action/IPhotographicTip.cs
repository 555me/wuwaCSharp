using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhotographicTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPhotographicTip? FbInstance;

	protected new IPhotographicTip_SetValue? PocoInterface;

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

	private IPhotographicTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographicTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographicTip_SetValue());
	}

	public static IPhotographicTip Create(Aki.TDConfigMgr.Action.Fb.IPhotographicTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographicTip
		{
			FbInstance = instance
		};
	}

	public static IPhotographicTip CreateFromSetValue(IPhotographicTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographicTip
		{
			PocoInterface = value
		};
	}

	public new IPhotographicTip_SetValue ToSetValue()
	{
		return new IPhotographicTip_SetValue
		{
			Type = Type,
			MainText = MainText
		};
	}
}
