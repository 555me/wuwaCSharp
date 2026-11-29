using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PhoneSystemInteract : ActionParams
{
	private IPhoneSystemInteract Instance;

	private Aki.TDConfigMgr.Action.IPhoneSystemInteractBase _InteractTypeCache;

	private bool _InteractTypeInited;

	public virtual Aki.TDConfigMgr.Action.IPhoneSystemInteractBase InteractType
	{
		get
		{
			if (_InteractTypeInited)
			{
				return _InteractTypeCache;
			}
			_InteractTypeInited = true;
			_InteractTypeCache = ActionReadHelper.ReadPhoneSystemInteract_InteractType(Instance);
			return _InteractTypeCache;
		}
	}

	public static PhoneSystemInteract Create(IPhoneSystemInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PhoneSystemInteract
		{
			Instance = instance.Value
		};
	}
}
