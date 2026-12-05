using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventBreakWeakness : LevelEventBase
{
	public LevelEventBreakWeakness(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (context.Type != EGeneralContextType.Entity)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "破弱交互类型不是EGeneralContextType.Entity，不往下执行", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		Entity val = EntitySystem.Instance.Get((context as EntityContext).EntityId.Value);
		if (val == null || !((ObjectBase)val).Valid)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "破弱目标不存在或非法，不往下执行", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
		}
		else
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "发送怪物开始破弱事件", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.MonsterBeginBroken, ((ObjectBase)val).Id);
			FinishExecute(value: true);
		}
	}
}
