using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionRogueRandomEvent : ITalkOptionParamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionRogueRandomEvent Instance;

	public override ETalkOptionParamType Type => (ETalkOptionParamType)Instance.Type;

	public virtual int? OptionId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.OptionId;
		}
	}

	public static ITalkOptionRogueRandomEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionRogueRandomEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionRogueRandomEvent
		{
			Instance = instance.Value
		};
	}
}
