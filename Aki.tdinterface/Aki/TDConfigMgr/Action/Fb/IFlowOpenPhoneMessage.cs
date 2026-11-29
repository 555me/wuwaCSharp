using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowOpenPhoneMessage : IPhoneSystemInteractBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowOpenPhoneMessage Instance;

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

	public static IFlowOpenPhoneMessage Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowOpenPhoneMessage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowOpenPhoneMessage
		{
			Instance = instance.Value
		};
	}
}
