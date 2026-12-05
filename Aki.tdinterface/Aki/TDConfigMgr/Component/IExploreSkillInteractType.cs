using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillInteractType
{
	protected Aki.TDConfigMgr.Component.Fb.IExploreSkillInteractType? FbInstance;

	protected IExploreSkillInteractType_SetValue? PocoInterface;

	public virtual EExploreSkillInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExploreSkillInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillInteractType_SetValue());
	}

	public static IExploreSkillInteractType Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillInteractType
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillInteractType CreateFromSetValue(IExploreSkillInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillInteractType
		{
			PocoInterface = value
		};
	}

	public IExploreSkillInteractType_SetValue ToSetValue()
	{
		return new IExploreSkillInteractType_SetValue
		{
			Type = Type
		};
	}
}
