using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerSlideRailEnd : ISlideRailEndType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerSlideRailEnd? FbInstance;

	protected new IPlayerSlideRailEnd_SetValue? PocoInterface;

	public override ESlideRailEndType Type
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

	private IPlayerSlideRailEnd_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerSlideRailEnd 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerSlideRailEnd_SetValue());
	}

	public static IPlayerSlideRailEnd Create(Aki.TDConfigMgr.Action.Fb.IPlayerSlideRailEnd? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerSlideRailEnd
		{
			FbInstance = instance
		};
	}

	public static IPlayerSlideRailEnd CreateFromSetValue(IPlayerSlideRailEnd_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerSlideRailEnd
		{
			PocoInterface = value
		};
	}

	public new IPlayerSlideRailEnd_SetValue ToSetValue()
	{
		return new IPlayerSlideRailEnd_SetValue
		{
			Type = Type
		};
	}
}
