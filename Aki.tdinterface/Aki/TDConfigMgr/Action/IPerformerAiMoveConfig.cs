using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPerformerAiMoveConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPerformerAiMoveConfig? FbInstance;

	protected IPerformerAiMoveConfig_SetValue? PocoInterface;

	public virtual EPerformerAiMoveToType Type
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

	private IPerformerAiMoveConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPerformerAiMoveConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPerformerAiMoveConfig_SetValue());
	}

	public static IPerformerAiMoveConfig Create(Aki.TDConfigMgr.Action.Fb.IPerformerAiMoveConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPerformerAiMoveConfig
		{
			FbInstance = instance
		};
	}

	public static IPerformerAiMoveConfig CreateFromSetValue(IPerformerAiMoveConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPerformerAiMoveConfig
		{
			PocoInterface = value
		};
	}

	public IPerformerAiMoveConfig_SetValue ToSetValue()
	{
		return new IPerformerAiMoveConfig_SetValue
		{
			Type = Type
		};
	}
}
