using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelRoleIntroductionSolarSchool : IVisualNovelRoleIntroductionConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelRoleIntroductionSolarSchool? FbInstance;

	protected new IVisualNovelRoleIntroductionSolarSchool_SetValue? PocoInterface;

	public override EVisualNovelSubType Type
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

	public virtual int IntroductionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IntroductionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.IntroductionId;
		}
		set
		{
			GetOrCreatePoco().IntroductionId = value;
		}
	}

	public virtual float? Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			return PocoInterface?.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IVisualNovelRoleIntroductionSolarSchool_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelRoleIntroductionSolarSchool 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelRoleIntroductionSolarSchool_SetValue());
	}

	public static IVisualNovelRoleIntroductionSolarSchool Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelRoleIntroductionSolarSchool? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelRoleIntroductionSolarSchool
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelRoleIntroductionSolarSchool CreateFromSetValue(IVisualNovelRoleIntroductionSolarSchool_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelRoleIntroductionSolarSchool
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelRoleIntroductionSolarSchool_SetValue ToSetValue()
	{
		return new IVisualNovelRoleIntroductionSolarSchool_SetValue
		{
			Type = Type,
			IntroductionId = IntroductionId,
			Duration = Duration
		};
	}
}
