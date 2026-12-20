using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRotateLimitedByAxis : IRotateSceneItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRotateLimitedByAxis Instance;

	private List<ILimitedRotateAxisConfig>? _AxesCache;

	private bool _AxesInited;

	public override ERotateSceneItemType Type => (ERotateSceneItemType)Instance.Type;

	public virtual List<ILimitedRotateAxisConfig>? Axes
	{
		get
		{
			if (_AxesInited)
			{
				return _AxesCache;
			}
			_AxesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int axesLength = Instance.AxesLength;
			_AxesCache = new List<ILimitedRotateAxisConfig>(axesLength);
			for (int i = 0; i < axesLength; i++)
			{
				_AxesCache.Add(ILimitedRotateAxisConfig.Create(Instance.Axes(i)));
			}
			return _AxesCache;
		}
	}

	public virtual bool? StopOnCollision
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.StopOnCollision;
		}
	}

	public static IRotateLimitedByAxis Create(Aki.UniverseEditor.Interface.Fbs.Action.IRotateLimitedByAxis? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRotateLimitedByAxis
		{
			Instance = instance.Value
		};
	}
}
