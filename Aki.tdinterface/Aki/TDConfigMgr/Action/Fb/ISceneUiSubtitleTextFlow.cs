using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitleTextFlow : ISceneUiSubtitleTextBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleTextFlow Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	public override ESceneUiSubtitleTextType Type => (ESceneUiSubtitleTextType)Instance.Type;

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = PlayFlow.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public static ISceneUiSubtitleTextFlow Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleTextFlow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitleTextFlow
		{
			Instance = instance.Value
		};
	}
}
