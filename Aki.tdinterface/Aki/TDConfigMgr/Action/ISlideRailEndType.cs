using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISlideRailEndType
{
	protected Aki.TDConfigMgr.Action.Fb.ISlideRailEndType? FbInstance;

	protected ISlideRailEndType_SetValue? PocoInterface;

	public virtual ESlideRailEndType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESlideRailEndType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISlideRailEndType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlideRailEndType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlideRailEndType_SetValue());
	}

	public static ISlideRailEndType Create(Aki.TDConfigMgr.Action.Fb.ISlideRailEndType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlideRailEndType
		{
			FbInstance = instance
		};
	}

	public static ISlideRailEndType CreateFromSetValue(ISlideRailEndType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlideRailEndType
		{
			PocoInterface = value
		};
	}

	public ISlideRailEndType_SetValue ToSetValue()
	{
		return new ISlideRailEndType_SetValue
		{
			Type = Type
		};
	}
}
