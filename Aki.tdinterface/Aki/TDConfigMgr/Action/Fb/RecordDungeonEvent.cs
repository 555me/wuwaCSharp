using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RecordDungeonEvent : ActionParams
{
	private IRecordDungeonEvent Instance;

	private IRecordTimeStampType? _EventConfigCache;

	private bool _EventConfigInited;

	public virtual IRecordTimeStampType EventConfig
	{
		get
		{
			if (_EventConfigInited)
			{
				return _EventConfigCache;
			}
			_EventConfigInited = true;
			_EventConfigCache = IRecordTimeStampType.Create(Instance.EventConfig);
			return _EventConfigCache;
		}
	}

	public static RecordDungeonEvent Create(IRecordDungeonEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RecordDungeonEvent
		{
			Instance = instance.Value
		};
	}
}
