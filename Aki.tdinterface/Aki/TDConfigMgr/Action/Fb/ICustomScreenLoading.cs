using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomScreenLoading : ICustomScreenTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenLoading Instance;

	private ICustomScreenLoadingCyberpunk? _LoadingTypeCache;

	private bool _LoadingTypeInited;

	public override ECustomScreenType Type => (ECustomScreenType)Instance.Type;

	public virtual ICustomScreenLoadingCyberpunk LoadingType
	{
		get
		{
			if (_LoadingTypeInited)
			{
				return _LoadingTypeCache;
			}
			_LoadingTypeInited = true;
			_LoadingTypeCache = ICustomScreenLoadingCyberpunk.Create(Instance.LoadingType);
			return _LoadingTypeCache;
		}
	}

	public static ICustomScreenLoading Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenLoading? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomScreenLoading
		{
			Instance = instance.Value
		};
	}
}
