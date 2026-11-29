using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ISceneInteractionOperationTypeConverter))]
public class ISceneInteractionOperationType
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneInteractionOperationType? FbInstance;

	protected ISceneInteractionOperationType_SetValue? PocoInterface;

	public virtual ESceneInteractionOperationType Type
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

	private ISceneInteractionOperationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneInteractionOperationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneInteractionOperationType_SetValue());
	}

	public static ISceneInteractionOperationType Create(Aki.TDConfigMgr.Action.Fb.ISceneInteractionOperationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneInteractionOperationType
		{
			FbInstance = instance
		};
	}

	public static ISceneInteractionOperationType CreateFromSetValue(ISceneInteractionOperationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneInteractionOperationType
		{
			PocoInterface = value
		};
	}

	public ISceneInteractionOperationType_SetValue ToSetValue()
	{
		return new ISceneInteractionOperationType_SetValue
		{
			Type = Type
		};
	}
}
