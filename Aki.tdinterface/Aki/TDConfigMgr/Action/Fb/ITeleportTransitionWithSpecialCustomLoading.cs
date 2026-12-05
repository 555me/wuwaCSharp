using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithSpecialCustomLoading : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithSpecialCustomLoading Instance;

	private IHonamiStoryCustomLoading? _LoadingTypeCache;

	private bool _LoadingTypeInited;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual IHonamiStoryCustomLoading LoadingType
	{
		get
		{
			if (_LoadingTypeInited)
			{
				return _LoadingTypeCache;
			}
			_LoadingTypeInited = true;
			_LoadingTypeCache = IHonamiStoryCustomLoading.Create(Instance.LoadingType);
			return _LoadingTypeCache;
		}
	}

	public static ITeleportTransitionWithSpecialCustomLoading Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithSpecialCustomLoading? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithSpecialCustomLoading
		{
			Instance = instance.Value
		};
	}
}
