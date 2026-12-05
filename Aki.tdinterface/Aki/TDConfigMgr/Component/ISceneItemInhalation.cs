using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneItemInhalation : IInhalationPerformanceType
{
	protected new Aki.TDConfigMgr.Component.Fb.ISceneItemInhalation? FbInstance;

	protected new ISceneItemInhalation_SetValue? PocoInterface;

	public override EInhalationPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInhalationPerformanceType.Role;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISceneItemInhalation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemInhalation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemInhalation_SetValue());
	}

	public static ISceneItemInhalation Create(Aki.TDConfigMgr.Component.Fb.ISceneItemInhalation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemInhalation
		{
			FbInstance = instance
		};
	}

	public static ISceneItemInhalation CreateFromSetValue(ISceneItemInhalation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemInhalation
		{
			PocoInterface = value
		};
	}

	public new ISceneItemInhalation_SetValue ToSetValue()
	{
		return new ISceneItemInhalation_SetValue
		{
			Type = Type
		};
	}
}
