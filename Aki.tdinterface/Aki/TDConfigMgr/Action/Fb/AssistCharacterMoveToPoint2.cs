using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AssistCharacterMoveToPoint2 : ActionParams
{
	private IAssistCharacterMoveToPoint2 Instance;

	private Aki.TDConfigMgr.Action.IAssistCharacterMoveToPointOption _OptionCache;

	private bool _OptionInited;

	public virtual Aki.TDConfigMgr.Action.IAssistCharacterMoveToPointOption Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ActionReadHelper.ReadAssistCharacterMoveToPoint2_Option(Instance);
			return _OptionCache;
		}
	}

	public static AssistCharacterMoveToPoint2 Create(IAssistCharacterMoveToPoint2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AssistCharacterMoveToPoint2
		{
			Instance = instance.Value
		};
	}
}
