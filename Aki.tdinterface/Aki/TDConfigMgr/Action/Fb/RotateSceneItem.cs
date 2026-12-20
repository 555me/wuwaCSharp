using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RotateSceneItem : ActionParams
{
	private IRotateSceneItem Instance;

	private IRotateLimitedByAxis? _RotateConfigCache;

	private bool _RotateConfigInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual bool? StopBeforeRotate
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StopBeforeRotate;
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
			_RotateConfigCache = IRotateLimitedByAxis.Create(Instance.RotateConfig);
			return _RotateConfigCache;
		}
	}

	public virtual bool? BypassClientResponse
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.BypassClientResponse;
		}
	}

	public static RotateSceneItem Create(IRotateSceneItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RotateSceneItem
		{
			Instance = instance.Value
		};
	}
}
