using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceModifyRole : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceModifyRole? FbInstance;

	protected new IVisualNovelPerformanceModifyRole_SetValue? PocoInterface;

	private IVisualNovelPortraitTransform _TransformCache;

	private bool _TransformInited;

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

	public virtual IVisualNovelPortraitTransform? Transform
	{
		get
		{
			if (_TransformInited)
			{
				return _TransformCache;
			}
			_TransformInited = true;
			if (FbInstance != null)
			{
				_TransformCache = IVisualNovelPortraitTransform.Create(FbInstance.Transform);
			}
			else
			{
				_TransformCache = PocoInterface?.Transform;
			}
			return _TransformCache;
		}
		set
		{
			GetOrCreatePoco().Transform = value;
			_TransformInited = false;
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

	private IVisualNovelPerformanceModifyRole_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceModifyRole 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceModifyRole_SetValue());
	}

	public static IVisualNovelPerformanceModifyRole Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceModifyRole? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceModifyRole
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceModifyRole CreateFromSetValue(IVisualNovelPerformanceModifyRole_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceModifyRole
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformanceModifyRole_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceModifyRole_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			WhoId = WhoId,
			Transform = Transform,
			RoleConfig = RoleConfig
		};
	}
}
