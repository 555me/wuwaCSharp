using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionSystemCondition : ITalkOptionPreConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionSystemCondition Instance;

	private ITalkOptionConditionSolarSchool? _SystemCache;

	private bool _SystemInited;

	public override ETalkOptionPreConditionType Type => (ETalkOptionPreConditionType)Instance.Type;

	public virtual ITalkOptionConditionSolarSchool System
	{
		get
		{
			if (_SystemInited)
			{
				return _SystemCache;
			}
			_SystemInited = true;
			_SystemCache = ITalkOptionConditionSolarSchool.Create(Instance.System);
			return _SystemCache;
		}
	}

	public virtual bool? HideWhenUnmet
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.HideWhenUnmet;
		}
	}

	public virtual bool? HideConditionTextWhenUnmet
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.HideConditionTextWhenUnmet;
		}
	}

	public virtual string? TidReplaceTextWhenUnmet => Instance.TidReplaceTextWhenUnmet;

	public static ITalkOptionSystemCondition Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionSystemCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionSystemCondition
		{
			Instance = instance.Value
		};
	}
}
