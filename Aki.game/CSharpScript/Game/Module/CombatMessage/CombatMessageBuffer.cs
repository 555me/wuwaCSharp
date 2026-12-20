using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Utils;
using Google.Protobuf;

namespace CSharpScript.Game.Module.CombatMessage;

public class CombatMessageBuffer
{
	public double TimelineOffsetBase;

	public double DesiredBuffer;

	public double Buffer;

	public double LastNotifyExecuteTime;

	private double LastMessageReceiveTime;

	private readonly Queue<(double, double)> MessageReceiveTimeQueue = new Queue<(double, double)>(4);

	protected long CreatureDataId;

	public double TimelineOffset => TimelineOffsetBase + Buffer;

	public double RemainBufferTime => LastNotifyExecuteTime - Time.Instance.NowSeconds;

	public CombatMessageBuffer(long creatureDataId)
	{
		CreatureDataId = creatureDataId;
	}

	public void AddToQueue(ENotifyMessageId id, Entity? entity, CombatCommon combatCommon, IMessage message)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataId);
			buffer[1] = ("id", id);
			instance.Error((ELogModule)146, (ELogAuthor)20, "[CombatMessageModel.Push]失败, entity非法", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CharacterCombatMessageComponent characterCombatMessageComponent = ((entity != null) ? entity.GetComponent<CharacterCombatMessageComponent>() : null);
		if (characterCombatMessageComponent == null)
		{
			CombatMessageController.Instance.Process(id, entity, message, combatCommon);
			return;
		}
		if ((int)id == 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", CreatureDataId);
			buffer2[1] = ("id", id);
			instance2.Error((ELogModule)146, (ELogAuthor)14, "[CombatMessageModel.Push]失败, id非法", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		float timeStamp = combatCommon.TimeStamp;
		if (timeStamp == 0f)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("CreatureDataId", CreatureDataId);
			buffer3[1] = ("id", id);
			buffer3[2] = ("messageTime", timeStamp);
			instance3.Warn((ELogModule)146, (ELogAuthor)14, "[CombatMessageModel.Push]失败, messageTime非法", (ReadOnlySpan<(string, object)>)buffer3);
			CombatMessageController.Instance.Process(id, entity, message, combatCommon);
		}
		else
		{
			CreatureDataComponent creatureDataComponent = ((entity != null) ? entity.GetComponent<CreatureDataComponent>() : null);
			RecordMessageTime(timeStamp, creatureDataComponent.GetPbDataId());
			double executeTime = (double)timeStamp + TimelineOffset;
			characterCombatMessageComponent.AddToQueue(id, combatCommon, message, executeTime);
		}
	}

	public void RecordMessageTime(double messageTime, int pbDataId, bool udpMessage = false)
	{
		double nowSeconds = Time.Instance.NowSeconds;
		if (!udpMessage || nowSeconds - LastMessageReceiveTime > 0.20000000298023224)
		{
			MessageReceiveTimeQueue.Push((messageTime, nowSeconds));
			if (MessageReceiveTimeQueue.Size >= 20)
			{
				MessageReceiveTimeQueue.Pop();
			}
			LastMessageReceiveTime = nowSeconds;
		}
		RefreshDelayTime();
		double num = messageTime + TimelineOffset;
		if (num > LastNotifyExecuteTime)
		{
			LastNotifyExecuteTime = num;
		}
		ReportMoveDataReceiveInfo(nowSeconds - messageTime, pbDataId, udpMessage);
	}

	private void RefreshDelayTime()
	{
		if (MessageReceiveTimeQueue.Size == 0)
		{
			return;
		}
		int num = MessageReceiveTimeQueue.Size - 1;
		(double, double) tuple = MessageReceiveTimeQueue.Get(num);
		double num2 = tuple.Item2 - tuple.Item1;
		double num3 = num2;
		double item = tuple.Item1;
		int num4 = 0;
		while (num > 0)
		{
			num4++;
			double item2 = MessageReceiveTimeQueue.Get(num).Item1;
			double item3 = MessageReceiveTimeQueue.Get(num).Item2;
			if ((float)num4 > 3f && item - item2 > 5.0)
			{
				break;
			}
			double num5 = item3 - item2;
			if (num2 > num5)
			{
				num2 = num5;
			}
			else if (num3 < num5)
			{
				num3 = num5;
			}
			num--;
		}
		double num6 = num3 - num2;
		num6 = MathUtils.Instance.Clamp(num6, num6, 0.5);
		TimelineOffsetBase = num2;
		if (CombatMessageModel.Instance.MoveSyncUdpMode)
		{
			DesiredBuffer = num6 * 1.0499999523162842 + (double)CombatMessageModel.Instance.MoveSyncUdpSendInterval;
		}
		else
		{
			DesiredBuffer = num6 * 1.0499999523162842 + 0.07999999821186066;
		}
		RefreshBuffer();
	}

	private void RefreshBuffer(double increment = 0.0)
	{
		if (DesiredBuffer < Buffer)
		{
			Buffer = Math.Max(DesiredBuffer, Buffer - increment);
		}
		else if (RemainBufferTime > increment)
		{
			Buffer = Math.Min(DesiredBuffer, Buffer + increment);
		}
		else
		{
			Buffer = DesiredBuffer;
		}
	}

	public void OnTick(float delta)
	{
		RefreshBuffer(delta * 0.1f);
	}

	public void ReportMoveDataReceiveInfo(double offset, int pbDataId, bool udpMessage)
	{
		string data = Json.Encode((object)new Dictionary<string, object>
		{
			{
				"udp_mode",
				CombatMessageModel.Instance.MoveSyncUdpMode
			},
			{ "creature_id", CreatureDataId },
			{ "pb_data_id", pbDataId },
			{ "offset", offset },
			{ "timeline_offset", TimelineOffsetBase },
			{ "buffer", Buffer },
			{ "desired_buffer", DesiredBuffer },
			{ "remain_buffer", RemainBufferTime },
			{ "udp_message", udpMessage }
		}, (JsonSerializerOptions)null);
		CombatDebugController.Instance.DataReport("MOVE_SYNC_RECEIVE_INFO", data);
	}
}
