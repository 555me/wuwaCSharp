using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Interaction;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetInteractionLockState : LevelEventBase
{
	public LevelEventSetInteractionLockState(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)37, "参数为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SetInteractionLockState val = (SetInteractionLockState)(object)((inParams is SetInteractionLockState) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)37, "参数类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(context is EntityContext entityContext))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)37, "此LevelEvent只能接受以EntityContext为上下文", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InteractionModel instance = InteractionModel.Instance;
		if ((val.IsLock ? instance.InteractingEntity : instance.LockInteractionEntity) != entityContext.EntityId)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)37, "当前申请交互锁定的实体与记录的正在交互的实体不一致，可能是因为服务器重发，交互锁定行为不响应服务器重发", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)122, (ELogAuthor)37, "设置交互锁定状态", new ReadOnlySpan<(string, object)>(("IsLock", (object)val.IsLock)));
		if (val.IsLock)
		{
			InteractionModel.Instance.LockInteract(entityContext.EntityId);
		}
		else
		{
			InteractionModel.Instance.RecoverInteractFromLock();
		}
	}
}
