using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientSendTagEventToControlCharacter : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientSendTagEventToControlCharacter Instance;

	private List<string> _EventTagsCache;

	private bool _EventTagsInited;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual List<string> EventTags
	{
		get
		{
			if (_EventTagsInited)
			{
				return _EventTagsCache;
			}
			_EventTagsInited = true;
			int eventTagsLength = Instance.EventTagsLength;
			_EventTagsCache = new List<string>(eventTagsLength);
			for (int i = 0; i < eventTagsLength; i++)
			{
				_EventTagsCache.Add(Instance.EventTags(i));
			}
			return _EventTagsCache;
		}
	}

	public static IClientSendTagEventToControlCharacter Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientSendTagEventToControlCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientSendTagEventToControlCharacter
		{
			Instance = instance.Value
		};
	}
}
