using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckPlayerBattleAttribute : ITargetBattleAttribute
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckPlayerBattleAttribute Instance;

	private IHealthAttributeToTarget? _OptionCache;

	private bool _OptionInited;

	public override ETargetBattleAttribute Type => (ETargetBattleAttribute)Instance.Type;

	public virtual IHealthAttributeToTarget Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = IHealthAttributeToTarget.Create(Instance.Option);
			return _OptionCache;
		}
	}

	public static ICheckPlayerBattleAttribute Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckPlayerBattleAttribute? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckPlayerBattleAttribute
		{
			Instance = instance.Value
		};
	}
}
