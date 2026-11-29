using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMontageRegistered : IMontageConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMontageRegistered Instance;

	private IMontageId? _MontageIdCache;

	private bool _MontageIdInited;

	public override EMontageConfigType Type => (EMontageConfigType)Instance.Type;

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			_MontageIdCache = IMontageId.Create(Instance.MontageId);
			return _MontageIdCache;
		}
	}

	public static IMontageRegistered Create(Aki.UniverseEditor.Interface.Fbs.Action.IMontageRegistered? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMontageRegistered
		{
			Instance = instance.Value
		};
	}
}
