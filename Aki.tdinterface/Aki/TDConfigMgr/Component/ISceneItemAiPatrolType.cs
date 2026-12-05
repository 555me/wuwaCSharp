using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneItemAiPatrolType
{
	protected Aki.TDConfigMgr.Component.Fb.ISceneItemAiPatrolType? FbInstance;

	protected ISceneItemAiPatrolType_SetValue? PocoInterface;

	public virtual ESceneItemAiPatrolType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneItemAiPatrolType.ByGameTime;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISceneItemAiPatrolType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemAiPatrolType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemAiPatrolType_SetValue());
	}

	public static ISceneItemAiPatrolType Create(Aki.TDConfigMgr.Component.Fb.ISceneItemAiPatrolType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemAiPatrolType
		{
			FbInstance = instance
		};
	}

	public static ISceneItemAiPatrolType CreateFromSetValue(ISceneItemAiPatrolType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemAiPatrolType
		{
			PocoInterface = value
		};
	}

	public ISceneItemAiPatrolType_SetValue ToSetValue()
	{
		return new ISceneItemAiPatrolType_SetValue
		{
			Type = Type
		};
	}
}
