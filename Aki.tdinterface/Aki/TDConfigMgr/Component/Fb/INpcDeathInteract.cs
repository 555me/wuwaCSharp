using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcDeathInteract
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcDeathInteract Instance;

	private IMontageId? _MontageCache;

	private bool _MontageInited;

	public virtual IMontageId? Montage
	{
		get
		{
			if (_MontageInited)
			{
				return _MontageCache;
			}
			_MontageInited = true;
			_MontageCache = IMontageId.Create(Instance.Montage);
			return _MontageCache;
		}
	}

	public virtual string? MaterialDa => Instance.MaterialDa;

	public static INpcDeathInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcDeathInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcDeathInteract
		{
			Instance = instance.Value
		};
	}
}
