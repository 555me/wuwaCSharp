using System;
using Aki.Protocol;
using CSharpScript.Game.Module.CombatMessage;
using Google.Protobuf;

public class CharacterCombatMessageComponent : EntityComponent
{
	private const int MESSAGE_BUFFER_MAX_SIZE = 50;

	private readonly Queue<TCombatMessage> MessageQueue = new Queue<TCombatMessage>(50);

	private bool IsFlushingMessages;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public void FlushPendingMessagesBeforeMorph()
	{
		Entity entity = ((EntityComponent)this).Entity;
		if (entity == null || !entity.IsInit || !entity.Active || entity.IsEnd || IsFlushingMessages)
		{
			return;
		}
		int size = MessageQueue.Size;
		if (size == 0)
		{
			return;
		}
		IsFlushingMessages = true;
		try
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Message, entity, "变身前按序执行缓冲消息", ("Count", (object)size));
			for (int i = 0; i < size; i++)
			{
				if (MessageQueue.Size <= 0)
				{
					break;
				}
				if (entity.IsEnd)
				{
					break;
				}
				if (!entity.Active)
				{
					break;
				}
				TCombatMessage combatMessage = MessageQueue.Pop();
				ProcessCombatMessage(combatMessage);
			}
		}
		finally
		{
			IsFlushingMessages = false;
		}
	}

	public void AddToQueue(ENotifyMessageId id, CombatCommon combatCommon, IMessage message, double executeTime)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		MessageQueue.Push(new TCombatMessage(combatCommon, id, message, executeTime));
		if (MessageQueue.Size >= 50 && !IsFlushingMessages)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("IsInit", ((EntityComponent)this).Entity.IsInit);
			buffer[1] = ("Active", ((EntityComponent)this).Entity.Active);
			instance.Warn(CombatLog.EDebugModule.Message, entity, "战斗消息缓冲满了", buffer);
			TCombatMessage combatMessage = MessageQueue.Pop();
			ProcessCombatMessage(combatMessage);
		}
	}

	protected override void OnActivate()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		while (MessageQueue.Size > 0)
		{
			TCombatMessage tCombatMessage = MessageQueue.Pop();
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Message", ((object)tCombatMessage.MessageId/*cast due to constrained. prefix*/).ToString());
			buffer[1] = ("CombatCommon", tCombatMessage.CombatCommon);
			instance.Info(CombatLog.EDebugModule.Notify, entity, "协议OnActivate执行", buffer);
			ProcessCombatMessage(tCombatMessage);
		}
		CombatMessageController.Instance.RegisterPreTick((EntityComponent)(object)this, PreTickInternal);
	}

	protected override bool OnEnd()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		while (MessageQueue.Size > 0)
		{
			TCombatMessage tCombatMessage = MessageQueue.Pop();
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Message", tCombatMessage.MessageId);
			buffer[1] = ("CombatCommon", tCombatMessage.CombatCommon);
			instance.Info(CombatLog.EDebugModule.Notify, entity, "OnEnd未执行的协议，已抛弃", buffer);
		}
		CombatMessageController.Instance.UnregisterPreTick((EntityComponent)(object)this);
		return true;
	}

	private void PreTickInternal(float _)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (IsFlushingMessages)
		{
			return;
		}
		while (MessageQueue.Size > 0)
		{
			TCombatMessage front = MessageQueue.Front;
			if (front == null)
			{
				break;
			}
			if (Time.Instance.NowSeconds < front.ExecuteTime)
			{
				if (MessageQueue.Size < 50)
				{
					break;
				}
				CombatLog.Instance.Warn(CombatLog.EDebugModule.Message, ((EntityComponent)this).Entity, "战斗缓冲满，立即执行", ("id", (object)front.MessageId));
			}
			MessageQueue.Pop();
			ProcessCombatMessage(front);
		}
	}

	private void ProcessCombatMessage(TCombatMessage combatMessage)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CombatMessageController.Instance.Process(combatMessage.MessageId, ((EntityComponent)this).Entity, combatMessage.Message, combatMessage.CombatCommon);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("messageId", combatMessage.MessageId);
			buffer[1] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)147, (ELogAuthor)14, "战斗协议执行回调方法异常", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterCombatMessageComponent characterCombatMessageComponent = (CharacterCombatMessageComponent)(object)componentTemplate;
		if (characterCombatMessageComponent.MessageQueue != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MessageQueue), "MessageQueue"))
		{
			return false;
		}
		IsFlushingMessages = characterCombatMessageComponent.IsFlushingMessages;
		return true;
	}
}
