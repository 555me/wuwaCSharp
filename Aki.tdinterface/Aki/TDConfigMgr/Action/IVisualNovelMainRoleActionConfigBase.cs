using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelMainRoleActionConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelMainRoleActionConfigBase? FbInstance;

	protected IVisualNovelMainRoleActionConfigBase_SetValue? PocoInterface;

	public virtual EVisualNovelSubType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelMainRoleActionConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelMainRoleActionConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelMainRoleActionConfigBase_SetValue());
	}

	public static IVisualNovelMainRoleActionConfigBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelMainRoleActionConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelMainRoleActionConfigBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelMainRoleActionConfigBase CreateFromSetValue(IVisualNovelMainRoleActionConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelMainRoleActionConfigBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelMainRoleActionConfigBase_SetValue ToSetValue()
	{
		return new IVisualNovelMainRoleActionConfigBase_SetValue
		{
			Type = Type
		};
	}
}
