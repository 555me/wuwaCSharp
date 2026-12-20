using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnableSceneInteractionOperationConverter))]
public class IEnableSceneInteractionOperation : ISceneInteractionOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableSceneInteractionOperation? FbInstance;

	protected new IEnableSceneInteractionOperation_SetValue? PocoInterface;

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

	private IEnableSceneInteractionOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IEnableSceneInteractionOperation_SetValue());
	}

	public static IEnableSceneInteractionOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableSceneInteractionOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableSceneInteractionOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableSceneInteractionOperation CreateFromSetValue(IEnableSceneInteractionOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableSceneInteractionOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableSceneInteractionOperation_SetValue ToSetValue()
	{
		return new IEnableSceneInteractionOperation_SetValue
		{
			Type = Type
		};
	}
}
