using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICustomPlaceholderBindingProgress
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICustomPlaceholderBindingProgress Instance;

	private IPlayerHavingItemCount? _BindingProgressTypeCache;

	private bool _BindingProgressTypeInited;

	public virtual string PlaceHolderName => Instance.PlaceHolderName;

	public virtual IPlayerHavingItemCount BindingProgressType
	{
		get
		{
			if (_BindingProgressTypeInited)
			{
				return _BindingProgressTypeCache;
			}
			_BindingProgressTypeInited = true;
			_BindingProgressTypeCache = IPlayerHavingItemCount.Create(Instance.BindingProgressType);
			return _BindingProgressTypeCache;
		}
	}

	public static ICustomPlaceholderBindingProgress Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICustomPlaceholderBindingProgress? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomPlaceholderBindingProgress
		{
			Instance = instance.Value
		};
	}
}
