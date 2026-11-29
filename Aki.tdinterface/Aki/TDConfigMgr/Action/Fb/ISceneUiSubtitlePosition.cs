using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitlePosition : ISceneUiSubtitlePositionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitlePosition Instance;

	private PosAndRot? _PosCache;

	private bool _PosInited;

	public override ESceneUiSubtitlePositionType Type => (ESceneUiSubtitlePositionType)Instance.Type;

	public virtual PosAndRot Pos
	{
		get
		{
			if (_PosInited)
			{
				return _PosCache;
			}
			_PosInited = true;
			_PosCache = PosAndRot.Create(Instance.Pos);
			return _PosCache;
		}
	}

	public static ISceneUiSubtitlePosition Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitlePosition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitlePosition
		{
			Instance = instance.Value
		};
	}
}
