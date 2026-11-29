using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcAwakeShow
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcAwakeShow Instance;

	private IMontageId? _RegisteredMontageIdCache;

	private bool _RegisteredMontageIdInited;

	public virtual IMontageId? RegisteredMontageId
	{
		get
		{
			if (_RegisteredMontageIdInited)
			{
				return _RegisteredMontageIdCache;
			}
			_RegisteredMontageIdInited = true;
			_RegisteredMontageIdCache = IMontageId.Create(Instance.RegisteredMontageId);
			return _RegisteredMontageIdCache;
		}
	}

	public virtual string? MaterialDa => Instance.MaterialDa;

	public static INpcAwakeShow Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcAwakeShow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcAwakeShow
		{
			Instance = instance.Value
		};
	}
}
