using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISpawnSceneUiSubtitle : ISceneUiSubtitleOperationBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISpawnSceneUiSubtitle Instance;

	private Aki.TDConfigMgr.Action.ISceneUiSubtitleStyleBase _StyleCache;

	private bool _StyleInited;

	private Aki.TDConfigMgr.Action.ISceneUiSubtitleTextBase _TextCache;

	private bool _TextInited;

	public override ESceneUiSubtitleOperationType Type => (ESceneUiSubtitleOperationType)Instance.Type;

	public virtual string Mark => Instance.Mark;

	public virtual Aki.TDConfigMgr.Action.ISceneUiSubtitleStyleBase Style
	{
		get
		{
			if (_StyleInited)
			{
				return _StyleCache;
			}
			_StyleInited = true;
			_StyleCache = ActionReadHelper.ReadISpawnSceneUiSubtitle_Style(Instance);
			return _StyleCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ISceneUiSubtitleTextBase Text
	{
		get
		{
			if (_TextInited)
			{
				return _TextCache;
			}
			_TextInited = true;
			_TextCache = ActionReadHelper.ReadISpawnSceneUiSubtitle_Text(Instance);
			return _TextCache;
		}
	}

	public virtual bool? RemoveAfterPlay
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.RemoveAfterPlay;
		}
	}

	public static ISpawnSceneUiSubtitle Create(Aki.UniverseEditor.Interface.Fbs.Action.ISpawnSceneUiSubtitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnSceneUiSubtitle
		{
			Instance = instance.Value
		};
	}
}
