using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConnectorPathAdvanceVasePlantVisual : IConnectorPathAdvanceVisual
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPathAdvanceVasePlantVisual Instance;

	private List<string>? _PathRtListCache;

	private bool _PathRtListInited;

	public override EConnectorPathAdvanceVisualType Type => (EConnectorPathAdvanceVisualType)Instance.Type;

	public virtual float? ScatterWidth
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ScatterWidth;
		}
	}

	public virtual float? ScatterDensity
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ScatterDensity;
		}
	}

	public virtual float? Scale
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Scale;
		}
	}

	public virtual bool? SnapToSurface
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.SnapToSurface;
		}
	}

	public virtual List<string>? PathRtList
	{
		get
		{
			if (_PathRtListInited)
			{
				return _PathRtListCache;
			}
			_PathRtListInited = true;
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			int pathRtListLength = Instance.PathRtListLength;
			_PathRtListCache = new List<string>(pathRtListLength);
			for (int i = 0; i < pathRtListLength; i++)
			{
				_PathRtListCache.Add(Instance.PathRtList(i));
			}
			return _PathRtListCache;
		}
	}

	public static IConnectorPathAdvanceVasePlantVisual Create(Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPathAdvanceVasePlantVisual? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConnectorPathAdvanceVasePlantVisual
		{
			Instance = instance.Value
		};
	}
}
