using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISendPhoneMessage : IPhoneSystemInteractBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISendPhoneMessage Instance;

	private IPhoneRecordActionConfig? _PhoneRecordActionConfigCache;

	private bool _PhoneRecordActionConfigInited;

	public override EPhoneSystemInteractType Type => (EPhoneSystemInteractType)Instance.Type;

	public virtual IPhoneRecordActionConfig PhoneRecordActionConfig
	{
		get
		{
			if (_PhoneRecordActionConfigInited)
			{
				return _PhoneRecordActionConfigCache;
			}
			_PhoneRecordActionConfigInited = true;
			_PhoneRecordActionConfigCache = IPhoneRecordActionConfig.Create(Instance.PhoneRecordActionConfig);
			return _PhoneRecordActionConfigCache;
		}
	}

	public static ISendPhoneMessage Create(Aki.UniverseEditor.Interface.Fbs.Action.ISendPhoneMessage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISendPhoneMessage
		{
			Instance = instance.Value
		};
	}
}
