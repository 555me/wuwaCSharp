using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAwakeWithPositionEntity : IAwakePosType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAwakeWithPositionEntity Instance;

	public override EAwakePosType Type => (EAwakePosType)Instance.Type;

	public virtual int PositionEntityId => Instance.PositionEntityId;

	public static IAwakeWithPositionEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IAwakeWithPositionEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAwakeWithPositionEntity
		{
			Instance = instance.Value
		};
	}
}
