using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISequenceUnlockPoints : IInteractPointConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISequenceUnlockPoints Instance;

	private List<ISequenceInteractStage> _StagesCache;

	private bool _StagesInited;

	public override EInteractUnlockType Type => (EInteractUnlockType)Instance.Type;

	public virtual List<ISequenceInteractStage> Stages
	{
		get
		{
			if (_StagesInited)
			{
				return _StagesCache;
			}
			_StagesInited = true;
			int stagesLength = Instance.StagesLength;
			_StagesCache = new List<ISequenceInteractStage>(stagesLength);
			for (int i = 0; i < stagesLength; i++)
			{
				_StagesCache.Add(ISequenceInteractStage.Create(Instance.Stages(i)));
			}
			return _StagesCache;
		}
	}

	public static ISequenceUnlockPoints Create(Aki.UniverseEditor.Interface.Fbs.Action.ISequenceUnlockPoints? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISequenceUnlockPoints
		{
			Instance = instance.Value
		};
	}
}
