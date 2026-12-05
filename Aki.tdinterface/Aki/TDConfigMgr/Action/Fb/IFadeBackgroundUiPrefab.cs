using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundUiPrefab : IFadeBackgroundType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundUiPrefab Instance;

	private IFadeBackgroundUiPrefabBlackScreenWhiteText? _PrefabTypeCache;

	private bool _PrefabTypeInited;

	public override EFadeBackgroundType Type => (EFadeBackgroundType)Instance.Type;

	public virtual IFadeBackgroundUiPrefabBlackScreenWhiteText PrefabType
	{
		get
		{
			if (_PrefabTypeInited)
			{
				return _PrefabTypeCache;
			}
			_PrefabTypeInited = true;
			_PrefabTypeCache = IFadeBackgroundUiPrefabBlackScreenWhiteText.Create(Instance.PrefabType);
			return _PrefabTypeCache;
		}
	}

	public static IFadeBackgroundUiPrefab Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundUiPrefab? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefab
		{
			Instance = instance.Value
		};
	}
}
