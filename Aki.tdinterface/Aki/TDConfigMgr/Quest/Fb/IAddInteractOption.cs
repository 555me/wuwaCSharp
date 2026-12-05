using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAddInteractOption
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAddInteractOption Instance;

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

	public virtual bool? IsManualFinish
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsManualFinish;
		}
	}

	public virtual bool? IsManualDelete
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsManualDelete;
		}
	}

	public virtual string? InteractToken => Instance.InteractToken;

	public static IAddInteractOption Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAddInteractOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAddInteractOption
		{
			Instance = instance.Value
		};
	}
}
