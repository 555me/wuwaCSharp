using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechEscortFly : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechEscortFly Instance;

	private List<IMechEscortPoint> _EscortPointsCache;

	private bool _EscortPointsInited;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int TargetEntity => Instance.TargetEntity;

	public virtual int TargetSpline => Instance.TargetSpline;

	public virtual List<IMechEscortPoint> EscortPoints
	{
		get
		{
			if (_EscortPointsInited)
			{
				return _EscortPointsCache;
			}
			_EscortPointsInited = true;
			int escortPointsLength = Instance.EscortPointsLength;
			_EscortPointsCache = new List<IMechEscortPoint>(escortPointsLength);
			for (int i = 0; i < escortPointsLength; i++)
			{
				_EscortPointsCache.Add(IMechEscortPoint.Create(Instance.EscortPoints(i)));
			}
			return _EscortPointsCache;
		}
	}

	public static IMechEscortFly Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechEscortFly? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechEscortFly
		{
			Instance = instance.Value
		};
	}
}
