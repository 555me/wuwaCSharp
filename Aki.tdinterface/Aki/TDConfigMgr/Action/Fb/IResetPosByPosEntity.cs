using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResetPosByPosEntity : IResetPosType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResetPosByPosEntity Instance;

	public override EResetPosType Type => (EResetPosType)Instance.Type;

	public virtual int Entity => Instance.Entity;

	public static IResetPosByPosEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IResetPosByPosEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResetPosByPosEntity
		{
			Instance = instance.Value
		};
	}
}
