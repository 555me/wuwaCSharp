using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AddGuestCharacter : ActionParams
{
	private IAddGuestCharacter Instance;

	private IActiveRange? _ActiveRangeCache;

	private bool _ActiveRangeInited;

	public virtual int GuestCharacterId => Instance.GuestCharacterId;

	public virtual IActiveRange? ActiveRange
	{
		get
		{
			if (_ActiveRangeInited)
			{
				return _ActiveRangeCache;
			}
			_ActiveRangeInited = true;
			_ActiveRangeCache = IActiveRange.Create(Instance.ActiveRange);
			return _ActiveRangeCache;
		}
	}

	public static AddGuestCharacter Create(IAddGuestCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AddGuestCharacter
		{
			Instance = instance.Value
		};
	}
}
