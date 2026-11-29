using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeachAutoShowEnd : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeachAutoShowEnd? FbInstance;

	protected new ITeachAutoShowEnd_SetValue? PocoInterface;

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

	private ITeachAutoShowEnd_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeachAutoShowEnd 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeachAutoShowEnd_SetValue());
	}

	public static ITeachAutoShowEnd Create(Aki.TDConfigMgr.Action.Fb.ITeachAutoShowEnd? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeachAutoShowEnd
		{
			FbInstance = instance
		};
	}

	public static ITeachAutoShowEnd CreateFromSetValue(ITeachAutoShowEnd_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeachAutoShowEnd
		{
			PocoInterface = value
		};
	}

	public new ITeachAutoShowEnd_SetValue ToSetValue()
	{
		return new ITeachAutoShowEnd_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			EdTidMainText = EdTidMainText
		};
	}
}
