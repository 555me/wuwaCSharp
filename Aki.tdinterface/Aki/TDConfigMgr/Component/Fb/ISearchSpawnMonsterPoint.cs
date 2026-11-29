using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISearchSpawnMonsterPoint : IRangeConstraint
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISearchSpawnMonsterPoint Instance;

	public override ERangeConstraint Type => (ERangeConstraint)Instance.Type;

	public virtual int Radius => Instance.Radius;

	public virtual int? TagId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TagId;
		}
	}

	public static ISearchSpawnMonsterPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.ISearchSpawnMonsterPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISearchSpawnMonsterPoint
		{
			Instance = instance.Value
		};
	}
}
