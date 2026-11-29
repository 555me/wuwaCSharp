using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitlePositionEntity : ISceneUiSubtitlePositionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitlePositionEntity Instance;

	public override ESceneUiSubtitlePositionType Type => (ESceneUiSubtitlePositionType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ISceneUiSubtitlePositionEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitlePositionEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitlePositionEntity
		{
			Instance = instance.Value
		};
	}
}
