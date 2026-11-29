using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPointAkEvent : IAkEventTypeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPointAkEvent Instance;

	private List<int>? _PointIdsCache;

	private bool _PointIdsInited;

	public override EAkEventType Type => (EAkEventType)Instance.Type;

	public virtual List<int>? PointIds
	{
		get
		{
			if (_PointIdsInited)
			{
				return _PointIdsCache;
			}
			_PointIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int pointIdsLength = Instance.PointIdsLength;
			_PointIdsCache = new List<int>(pointIdsLength);
			for (int i = 0; i < pointIdsLength; i++)
			{
				_PointIdsCache.Add(Instance.PointIds(i));
			}
			return _PointIdsCache;
		}
	}

	public virtual bool? UseListenerCone
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.UseListenerCone;
		}
	}

	public virtual bool? EnableOcclusion
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.EnableOcclusion;
		}
	}

	public static IPointAkEvent Create(Aki.UniverseEditor.Interface.Fbs.Component.IPointAkEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPointAkEvent
		{
			Instance = instance.Value
		};
	}
}
