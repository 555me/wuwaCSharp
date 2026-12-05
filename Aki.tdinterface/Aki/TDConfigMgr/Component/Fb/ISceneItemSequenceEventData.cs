using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneItemSequenceEventData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemSequenceEventData Instance;

	private List<Aki.TDConfigMgr.Component.ISceneItemSeqEventCbType> _EventCallbacksCache;

	private bool _EventCallbacksInited;

	public virtual string SeqGuid => Instance.SeqGuid;

	public virtual string SeqPath => Instance.SeqPath;

	public virtual List<Aki.TDConfigMgr.Component.ISceneItemSeqEventCbType> EventCallbacks
	{
		get
		{
			if (_EventCallbacksInited)
			{
				return _EventCallbacksCache;
			}
			_EventCallbacksInited = true;
			_EventCallbacksCache = ComponentReadHelper.ReadISceneItemSequenceEventData_EventCallbacks(Instance);
			return _EventCallbacksCache;
		}
	}

	public static ISceneItemSequenceEventData Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemSequenceEventData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemSequenceEventData
		{
			Instance = instance.Value
		};
	}
}
