using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateRepPerfSkillId : IStateRepPerfBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfSkillId Instance;

	public override EStateRepPerfType Type => (EStateRepPerfType)Instance.Type;

	public virtual long SkillId => Instance.SkillId;

	public static IStateRepPerfSkillId Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfSkillId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateRepPerfSkillId
		{
			Instance = instance.Value
		};
	}
}
