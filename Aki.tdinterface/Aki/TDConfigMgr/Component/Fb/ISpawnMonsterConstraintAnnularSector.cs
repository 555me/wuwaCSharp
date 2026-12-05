using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpawnMonsterConstraintAnnularSector : ISpwanMonsterMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterConstraintAnnularSector Instance;

	public override ESpawnMonsterConstraint Type => (ESpawnMonsterConstraint)Instance.Type;

	public virtual float InnerRadius => Instance.InnerRadius;

	public virtual float OuterRadius => Instance.OuterRadius;

	public virtual float Angle => Instance.Angle;

	public static ISpawnMonsterConstraintAnnularSector Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterConstraintAnnularSector? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnMonsterConstraintAnnularSector
		{
			Instance = instance.Value
		};
	}
}
