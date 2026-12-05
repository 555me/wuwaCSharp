using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.Module.MechanismTimeline.MechanismEvent;

public class MechanismEventFireBullet : MechanismEventBase
{
	public int BulletEntityId;

	public MechanismEventFireBullet(IMechanismEventInfo eventInfo, MechanismEventContext context, SceneItemEventListenerComponent eventListenerComponent, bool isServerAction)
		: base(eventInfo, context, eventListenerComponent, isServerAction)
	{
	}

	protected override void OnTrigger(ActionParams @params)
	{
		SeqEventFireBullet val = (SeqEventFireBullet)(object)((@params is SeqEventFireBullet) ? @params : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("context", Context);
			buffer[1] = ("eventName", EventName);
			instance.Error((ELogModule)119, (ELogAuthor)19, "MechanismEventFireBullet.参数类型错误", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			BulletEntityId = EventListenerComponent.CreateBullet(val, EventName);
		}
	}

	protected override void OnStart(ActionParams @params)
	{
		SeqEventFireBullet val = (SeqEventFireBullet)(object)((@params is SeqEventFireBullet) ? @params : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("context", Context);
			buffer[1] = ("eventName", EventName);
			instance.Error((ELogModule)119, (ELogAuthor)19, "MechanismEventFireBullet.参数类型错误", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			BulletEntityId = EventListenerComponent.CreateBullet(val, EventName);
		}
	}

	protected override void OnEnd(ActionParams @params)
	{
		EventListenerComponent.DestroyBullet(BulletEntityId);
	}
}
