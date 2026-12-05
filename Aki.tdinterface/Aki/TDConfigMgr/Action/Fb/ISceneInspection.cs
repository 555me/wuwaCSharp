using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneInspection : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneInspection Instance;

	private List<ISceneInspectionPoint> _InteractPointsCache;

	private bool _InteractPointsInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual string SaveVarName => Instance.SaveVarName;

	public virtual List<ISceneInspectionPoint> InteractPoints
	{
		get
		{
			if (_InteractPointsInited)
			{
				return _InteractPointsCache;
			}
			_InteractPointsInited = true;
			int interactPointsLength = Instance.InteractPointsLength;
			_InteractPointsCache = new List<ISceneInspectionPoint>(interactPointsLength);
			for (int i = 0; i < interactPointsLength; i++)
			{
				_InteractPointsCache.Add(ISceneInspectionPoint.Create(Instance.InteractPoints(i)));
			}
			return _InteractPointsCache;
		}
	}

	public static ISceneInspection Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneInspection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneInspection
		{
			Instance = instance.Value
		};
	}
}
