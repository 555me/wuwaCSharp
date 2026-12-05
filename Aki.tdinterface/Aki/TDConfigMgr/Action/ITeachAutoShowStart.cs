using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeachAutoShowStart : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeachAutoShowStart? FbInstance;

	protected new ITeachAutoShowStart_SetValue? PocoInterface;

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

	private ITeachAutoShowStart_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeachAutoShowStart 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeachAutoShowStart_SetValue());
	}

	public static ITeachAutoShowStart Create(Aki.TDConfigMgr.Action.Fb.ITeachAutoShowStart? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeachAutoShowStart
		{
			FbInstance = instance
		};
	}

	public static ITeachAutoShowStart CreateFromSetValue(ITeachAutoShowStart_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeachAutoShowStart
		{
			PocoInterface = value
		};
	}

	public new ITeachAutoShowStart_SetValue ToSetValue()
	{
		return new ITeachAutoShowStart_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			EdTidMainText = EdTidMainText
		};
	}
}
