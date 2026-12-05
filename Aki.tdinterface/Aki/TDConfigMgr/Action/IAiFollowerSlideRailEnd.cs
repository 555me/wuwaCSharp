using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAiFollowerSlideRailEnd : ISlideRailEndType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAiFollowerSlideRailEnd? FbInstance;

	protected new IAiFollowerSlideRailEnd_SetValue? PocoInterface;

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

	public virtual int AiEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AiEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AiEntityId;
		}
		set
		{
			GetOrCreatePoco().AiEntityId = value;
		}
	}

	private IAiFollowerSlideRailEnd_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAiFollowerSlideRailEnd 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAiFollowerSlideRailEnd_SetValue());
	}

	public static IAiFollowerSlideRailEnd Create(Aki.TDConfigMgr.Action.Fb.IAiFollowerSlideRailEnd? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAiFollowerSlideRailEnd
		{
			FbInstance = instance
		};
	}

	public static IAiFollowerSlideRailEnd CreateFromSetValue(IAiFollowerSlideRailEnd_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAiFollowerSlideRailEnd
		{
			PocoInterface = value
		};
	}

	public new IAiFollowerSlideRailEnd_SetValue ToSetValue()
	{
		return new IAiFollowerSlideRailEnd_SetValue
		{
			Type = Type,
			AiEntityId = AiEntityId
		};
	}
}
