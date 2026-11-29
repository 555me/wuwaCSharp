using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideBossEventModule : IDarkTideModule
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideBossEventModule Instance;

	private Aki.TDConfigMgr.Quest.IDarkTideBossEvent _EventTypeCache;

	private bool _EventTypeInited;

	public override EDarkTideModuleType Type => (EDarkTideModuleType)Instance.Type;

	public virtual Aki.TDConfigMgr.Quest.IDarkTideBossEvent EventType
	{
		get
		{
			if (_EventTypeInited)
			{
				return _EventTypeCache;
			}
			_EventTypeInited = true;
			_EventTypeCache = QuestReadHelper.ReadIDarkTideBossEventModule_EventType(Instance);
			return _EventTypeCache;
		}
	}

	public static IDarkTideBossEventModule Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideBossEventModule? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideBossEventModule
		{
			Instance = instance.Value
		};
	}
}
