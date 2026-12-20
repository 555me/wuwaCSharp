using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMoveLimitedByDirection : IMoveSceneItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMoveLimitedByDirection Instance;

	private List<ILimitedMoveDirectionConfig>? _DirectionsCache;

	private bool _DirectionsInited;

	public override EMoveSceneItemType Type => (EMoveSceneItemType)Instance.Type;

	public virtual List<ILimitedMoveDirectionConfig>? Directions
	{
		get
		{
			if (_DirectionsInited)
			{
				return _DirectionsCache;
			}
			_DirectionsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int directionsLength = Instance.DirectionsLength;
			_DirectionsCache = new List<ILimitedMoveDirectionConfig>(directionsLength);
			for (int i = 0; i < directionsLength; i++)
			{
				_DirectionsCache.Add(ILimitedMoveDirectionConfig.Create(Instance.Directions(i)));
			}
			return _DirectionsCache;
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

	public static IMoveLimitedByDirection Create(Aki.UniverseEditor.Interface.Fbs.Action.IMoveLimitedByDirection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMoveLimitedByDirection
		{
			Instance = instance.Value
		};
	}
}
