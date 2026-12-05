using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPerformerAiMoveToPlayer : IPerformerAiMoveConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IPerformerAiMoveToPlayer? FbInstance;

	protected new IPerformerAiMoveToPlayer_SetValue? PocoInterface;

	public override EPerformerAiMoveToType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPerformerAiMoveToType.Position;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPerformerAiMoveToPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPerformerAiMoveToPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPerformerAiMoveToPlayer_SetValue());
	}

	public static IPerformerAiMoveToPlayer Create(Aki.TDConfigMgr.Action.Fb.IPerformerAiMoveToPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPerformerAiMoveToPlayer
		{
			FbInstance = instance
		};
	}

	public static IPerformerAiMoveToPlayer CreateFromSetValue(IPerformerAiMoveToPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPerformerAiMoveToPlayer
		{
			PocoInterface = value
		};
	}

	public new IPerformerAiMoveToPlayer_SetValue ToSetValue()
	{
		return new IPerformerAiMoveToPlayer_SetValue
		{
			Type = Type
		};
	}
}
