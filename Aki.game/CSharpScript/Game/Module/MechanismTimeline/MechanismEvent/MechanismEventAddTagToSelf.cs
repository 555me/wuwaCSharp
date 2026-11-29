using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.Module.MechanismTimeline.MechanismEvent;

public class MechanismEventAddTagToSelf : MechanismEventBase
{
	public MechanismEventAddTagToSelf(IMechanismEventInfo eventInfo, MechanismEventContext context, SceneItemEventListenerComponent eventListenerComponent, bool isServerAction)
		: base(eventInfo, context, eventListenerComponent, isServerAction)
	{
	}

	protected override void OnTrigger(ActionParams @params)
	{
	}

	protected override void OnStart(ActionParams @params)
	{
		SeqEventAddTagToSelf val = (SeqEventAddTagToSelf)(object)((@params is SeqEventAddTagToSelf) ? @params : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("context", Context);
			buffer[1] = ("eventName", EventName);
			instance.Error((ELogModule)122, (ELogAuthor)19, "MechanismEventAddTagToSelf.参数类型错误", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			EventListenerComponent.AddTags(val.Tags);
		}
	}

	protected override void OnEnd(ActionParams @params)
	{
		SeqEventAddTagToSelf val = (SeqEventAddTagToSelf)(object)((@params is SeqEventAddTagToSelf) ? @params : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("context", Context);
			buffer[1] = ("eventName", EventName);
			instance.Error((ELogModule)122, (ELogAuthor)19, "MechanismEventAddTagToSelf.参数类型错误", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			EventListenerComponent.RemoveTags(val.Tags);
		}
	}
}
