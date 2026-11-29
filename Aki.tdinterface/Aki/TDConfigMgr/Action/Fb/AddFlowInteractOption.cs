using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AddFlowInteractOption : ActionParams
{
	private IAddFlowInteractOption Instance;

	private IInteractOption? _OptionCache;

	private bool _OptionInited;

	public virtual IInteractOption Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = IInteractOption.Create(Instance.Option);
			return _OptionCache;
		}
	}

	public virtual int EntityId => Instance.EntityId;

	public virtual bool? DelayRemoveByQuestEnd
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayRemoveByQuestEnd;
		}
	}

	public virtual string? InteractToken => Instance.InteractToken;

	public static AddFlowInteractOption Create(IAddFlowInteractOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AddFlowInteractOption
		{
			Instance = instance.Value
		};
	}
}
