using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillStatueInteractPoint : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillStatueInteractPoint Instance;

	private List<string> _HangingPointListCache;

	private bool _HangingPointListInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual float PullTime => Instance.PullTime;

	public virtual List<string> HangingPointList
	{
		get
		{
			if (_HangingPointListInited)
			{
				return _HangingPointListCache;
			}
			_HangingPointListInited = true;
			int hangingPointListLength = Instance.HangingPointListLength;
			_HangingPointListCache = new List<string>(hangingPointListLength);
			for (int i = 0; i < hangingPointListLength; i++)
			{
				_HangingPointListCache.Add(Instance.HangingPointList(i));
			}
			return _HangingPointListCache;
		}
	}

	public static IExploreSkillStatueInteractPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillStatueInteractPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillStatueInteractPoint
		{
			Instance = instance.Value
		};
	}
}
