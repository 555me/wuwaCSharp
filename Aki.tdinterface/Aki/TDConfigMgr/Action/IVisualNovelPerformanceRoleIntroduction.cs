using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceRoleIntroduction : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceRoleIntroduction? FbInstance;

	protected new IVisualNovelPerformanceRoleIntroduction_SetValue? PocoInterface;

	private IVisualNovelRoleIntroductionSolarSchool _RoleIntroductionConfigCache;

	private bool _RoleIntroductionConfigInited;

	public override EVisualNovelPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? StartTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartTime;
			}
			return PocoInterface?.StartTime;
		}
		set
		{
			GetOrCreatePoco().StartTime = value;
		}
	}

	public virtual IVisualNovelRoleIntroductionSolarSchool RoleIntroductionConfig
	{
		get
		{
			if (_RoleIntroductionConfigInited)
			{
				return _RoleIntroductionConfigCache;
			}
			_RoleIntroductionConfigInited = true;
			if (FbInstance != null)
			{
				_RoleIntroductionConfigCache = IVisualNovelRoleIntroductionSolarSchool.Create(FbInstance.RoleIntroductionConfig);
			}
			else
			{
				_RoleIntroductionConfigCache = PocoInterface?.RoleIntroductionConfig;
			}
			return _RoleIntroductionConfigCache;
		}
		set
		{
			GetOrCreatePoco().RoleIntroductionConfig = value;
			_RoleIntroductionConfigInited = false;
		}
	}

	private IVisualNovelPerformanceRoleIntroduction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceRoleIntroduction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceRoleIntroduction_SetValue());
	}

	public static IVisualNovelPerformanceRoleIntroduction Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceRoleIntroduction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceRoleIntroduction
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceRoleIntroduction CreateFromSetValue(IVisualNovelPerformanceRoleIntroduction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceRoleIntroduction
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformanceRoleIntroduction_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceRoleIntroduction_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			RoleIntroductionConfig = RoleIntroductionConfig
		};
	}
}
