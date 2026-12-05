using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelRoleIntroductionConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelRoleIntroductionConfigBase? FbInstance;

	protected IVisualNovelRoleIntroductionConfigBase_SetValue? PocoInterface;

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

	private IVisualNovelRoleIntroductionConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelRoleIntroductionConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelRoleIntroductionConfigBase_SetValue());
	}

	public static IVisualNovelRoleIntroductionConfigBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelRoleIntroductionConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelRoleIntroductionConfigBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelRoleIntroductionConfigBase CreateFromSetValue(IVisualNovelRoleIntroductionConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelRoleIntroductionConfigBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelRoleIntroductionConfigBase_SetValue ToSetValue()
	{
		return new IVisualNovelRoleIntroductionConfigBase_SetValue
		{
			Type = Type
		};
	}
}
