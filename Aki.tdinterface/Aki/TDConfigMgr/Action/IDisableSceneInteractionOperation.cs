using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableSceneInteractionOperationConverter))]
public class IDisableSceneInteractionOperation : ISceneInteractionOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableSceneInteractionOperation? FbInstance;

	protected new IDisableSceneInteractionOperation_SetValue? PocoInterface;

	public override ESceneInteractionOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneInteractionOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDisableSceneInteractionOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableSceneInteractionOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableSceneInteractionOperation_SetValue());
	}

	public static IDisableSceneInteractionOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableSceneInteractionOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableSceneInteractionOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableSceneInteractionOperation CreateFromSetValue(IDisableSceneInteractionOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableSceneInteractionOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableSceneInteractionOperation_SetValue ToSetValue()
	{
		return new IDisableSceneInteractionOperation_SetValue
		{
			Type = Type
		};
	}
}
