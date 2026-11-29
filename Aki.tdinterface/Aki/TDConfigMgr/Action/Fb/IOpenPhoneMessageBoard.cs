using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenPhoneMessageBoard : IPhoneSystemInteractBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenPhoneMessageBoard Instance;

	private IMessageBoard? _PhoneBoardTypeCache;

	private bool _PhoneBoardTypeInited;

	public override EPhoneSystemInteractType Type => (EPhoneSystemInteractType)Instance.Type;

	public virtual IMessageBoard PhoneBoardType
	{
		get
		{
			if (_PhoneBoardTypeInited)
			{
				return _PhoneBoardTypeCache;
			}
			_PhoneBoardTypeInited = true;
			_PhoneBoardTypeCache = IMessageBoard.Create(Instance.PhoneBoardType);
			return _PhoneBoardTypeCache;
		}
	}

	public static IOpenPhoneMessageBoard Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenPhoneMessageBoard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenPhoneMessageBoard
		{
			Instance = instance.Value
		};
	}
}
