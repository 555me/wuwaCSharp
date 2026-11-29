using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhotographConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhotographConfig Instance;

	private List<int>? _PhotoTargetsCache;

	private bool _PhotoTargetsInited;

	private IPhotographPlayerPerform? _PlayerPerformCache;

	private bool _PlayerPerformInited;

	private IPhotographCameraParams? _CameraParamsCache;

	private bool _CameraParamsInited;

	public virtual List<int>? PhotoTargets
	{
		get
		{
			if (_PhotoTargetsInited)
			{
				return _PhotoTargetsCache;
			}
			_PhotoTargetsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int photoTargetsLength = Instance.PhotoTargetsLength;
			_PhotoTargetsCache = new List<int>(photoTargetsLength);
			for (int i = 0; i < photoTargetsLength; i++)
			{
				_PhotoTargetsCache.Add(Instance.PhotoTargets(i));
			}
			return _PhotoTargetsCache;
		}
	}

	public virtual IPhotographPlayerPerform? PlayerPerform
	{
		get
		{
			if (_PlayerPerformInited)
			{
				return _PlayerPerformCache;
			}
			_PlayerPerformInited = true;
			_PlayerPerformCache = IPhotographPlayerPerform.Create(Instance.PlayerPerform);
			return _PlayerPerformCache;
		}
	}

	public virtual IPhotographCameraParams? CameraParams
	{
		get
		{
			if (_CameraParamsInited)
			{
				return _CameraParamsCache;
			}
			_CameraParamsInited = true;
			_CameraParamsCache = IPhotographCameraParams.Create(Instance.CameraParams);
			return _CameraParamsCache;
		}
	}

	public static IPhotographConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhotographConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographConfig
		{
			Instance = instance.Value
		};
	}
}
