using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RotateSceneItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RotateSceneItem? FbInstance;

	protected RotateSceneItem_SetValue? PocoInterface;

	private IRotateLimitedByAxis _RotateConfigCache;

	private bool _RotateConfigInited;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual bool? StopBeforeRotate
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopBeforeRotate;
			}
			return PocoInterface?.StopBeforeRotate;
		}
		set
		{
			GetOrCreatePoco().StopBeforeRotate = value;
		}
	}

	public virtual IRotateLimitedByAxis RotateConfig
	{
		get
		{
			if (_RotateConfigInited)
			{
				return _RotateConfigCache;
			}
			_RotateConfigInited = true;
			if (FbInstance != null)
			{
				_RotateConfigCache = IRotateLimitedByAxis.Create(FbInstance.RotateConfig);
			}
			else
			{
				_RotateConfigCache = PocoInterface?.RotateConfig;
			}
			return _RotateConfigCache;
		}
		set
		{
			GetOrCreatePoco().RotateConfig = value;
			_RotateConfigInited = false;
		}
	}

	public virtual bool? BypassClientResponse
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BypassClientResponse;
			}
			return PocoInterface?.BypassClientResponse;
		}
		set
		{
			GetOrCreatePoco().BypassClientResponse = value;
		}
	}

	private RotateSceneItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new RotateSceneItem_SetValue());
	}

	public static RotateSceneItem Create(Aki.TDConfigMgr.Action.Fb.RotateSceneItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RotateSceneItem
		{
			FbInstance = instance
		};
	}

	public static RotateSceneItem CreateFromSetValue(RotateSceneItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RotateSceneItem
		{
			PocoInterface = value
		};
	}

	public RotateSceneItem_SetValue ToSetValue()
	{
		return new RotateSceneItem_SetValue
		{
			EntityId = EntityId,
			StopBeforeRotate = StopBeforeRotate,
			RotateConfig = RotateConfig,
			BypassClientResponse = BypassClientResponse
		};
	}
}
