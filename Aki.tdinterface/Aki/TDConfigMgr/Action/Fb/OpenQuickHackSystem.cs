using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class OpenQuickHackSystem : ActionParams
{
	private IOpenQuickHackSystem Instance;

	private List<int>? _EntitiesCache;

	private bool _EntitiesInited;

	private IOpenQuickHackCameraConfig? _CameraConfigCache;

	private bool _CameraConfigInited;

	public virtual int DeviceId => Instance.DeviceId;

	public virtual List<int>? Entities
	{
		get
		{
			if (_EntitiesInited)
			{
				return _EntitiesCache;
			}
			_EntitiesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int entitiesLength = Instance.EntitiesLength;
			_EntitiesCache = new List<int>(entitiesLength);
			for (int i = 0; i < entitiesLength; i++)
			{
				_EntitiesCache.Add(Instance.Entities(i));
			}
			return _EntitiesCache;
		}
	}

	public virtual IOpenQuickHackCameraConfig? CameraConfig
	{
		get
		{
			if (_CameraConfigInited)
			{
				return _CameraConfigCache;
			}
			_CameraConfigInited = true;
			_CameraConfigCache = IOpenQuickHackCameraConfig.Create(Instance.CameraConfig);
			return _CameraConfigCache;
		}
	}

	public static OpenQuickHackSystem Create(IOpenQuickHackSystem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new OpenQuickHackSystem
		{
			Instance = instance.Value
		};
	}
}
