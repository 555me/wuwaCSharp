using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceExit : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceExit? FbInstance;

	protected new IVisualNovelPerformanceExit_SetValue? PocoInterface;

	private IVisualNovelRoleConfig _RoleConfigCache;

	private bool _RoleConfigInited;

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

	public virtual int WhoId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WhoId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WhoId;
		}
		set
		{
			GetOrCreatePoco().WhoId = value;
		}
	}

	public virtual bool? AllExit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AllExit;
			}
			return PocoInterface?.AllExit;
		}
		set
		{
			GetOrCreatePoco().AllExit = value;
		}
	}

	public virtual float? FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			return PocoInterface?.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	public virtual IVisualNovelRoleConfig? RoleConfig
	{
		get
		{
			if (_RoleConfigInited)
			{
				return _RoleConfigCache;
			}
			_RoleConfigInited = true;
			if (FbInstance != null)
			{
				_RoleConfigCache = IVisualNovelRoleConfig.Create(FbInstance.RoleConfig);
			}
			else
			{
				_RoleConfigCache = PocoInterface?.RoleConfig;
			}
			return _RoleConfigCache;
		}
		set
		{
			GetOrCreatePoco().RoleConfig = value;
			_RoleConfigInited = false;
		}
	}

	private IVisualNovelPerformanceExit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceExit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceExit_SetValue());
	}

	public static IVisualNovelPerformanceExit Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceExit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceExit
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceExit CreateFromSetValue(IVisualNovelPerformanceExit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceExit
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformanceExit_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceExit_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			WhoId = WhoId,
			AllExit = AllExit,
			FadeOutTime = FadeOutTime,
			RoleConfig = RoleConfig
		};
	}
}
