using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHeadStyleMonsterDisplay : IHeadStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleMonsterDisplay Instance;

	public override EHeadStyle Type => (EHeadStyle)Instance.Type;

	public virtual int MonsterDisplayId => Instance.MonsterDisplayId;

	public static IHeadStyleMonsterDisplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleMonsterDisplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHeadStyleMonsterDisplay
		{
			Instance = instance.Value
		};
	}
}
