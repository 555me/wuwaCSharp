using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Protocol;
using Aki.Protocol.Ai;
using Aki.Protocol.CombatMessage;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.Vehicle.Common;
using CSharpScript.Game.Utils;
using CSharpScript.Typing;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.CombatMessage;

[TickController(0)]
public class CombatMessageController : ControllerBase
{
	public bool IsDebugMessageLog;

	public bool IsDebugMoveMessage;

	public float StartTime;

	public int MoveData;

	public int MoveDataCount;

	public int StateData;

	public int StateDataCount;

	private readonly Dictionary<int, Action<Entity, object>> NotifyHandles = new Dictionary<int, Action<Entity, object>>();

	private readonly Dictionary<EntityComponent, Action<float>> PreTickFunctions = new Dictionary<EntityComponent, Action<float>>();

	private readonly Dictionary<EntityComponent, Action<float>> AfterTickFunctions = new Dictionary<EntityComponent, Action<float>>();

	private readonly HashSet<EntityHandle> AiHateEntities = new HashSet<EntityHandle>();

	private readonly HashSet<Entity> LastEntityActive = new HashSet<Entity>();

	private readonly Dictionary<string, Stat> CombatStatMap = new Dictionary<string, Stat>();

	private FVectorDouble LocationCatch = new FVectorDouble();

	private FRotator RotationCatch = new FRotator();

	private double LastPushAiInformationTime;

	private const float SendAiInformationInterval = 1f;

	private const int MAX_AI_INFO_COUNT = 100;

	private readonly int? IS_WITH_EDITOR = (KuroApplication.IsWithEditor() ? new int?(1) : ((int?)null));

	private readonly Stat CombatReceivePackNotifyStat = Stat.Create("CombatPackNotify.CombatReceivePackNotifyStat", "", "STATGROUP_KuroBattle");

	private readonly Stat CombatMessageBufferStat = Stat.Create("CombatMessageBuffer", "", "");

	private readonly Stat CombatMessageHatredStat = Stat.Create("CombatMessageHatred", "", "");

	private static CombatMessageController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public CombatMessageModel Model => CombatMessageModel.Instance;

	public static CombatMessageController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)26903, (Action<IMessage, CallbackStatus>)ResetLocationForZRangeNotify);
		Net.Instance.Register((ENotifyMessageId)16536, (Action<IMessage, CallbackStatus>)MovePackageNotify);
		Net.Instance.Register((ENotifyMessageId)17145, (Action<IMessage, CallbackStatus>)UDPMovePackageNotify);
		Net.Instance.Register((ENotifyMessageId)19452, (Action<IMessage, CallbackStatus>)UDPMotorAnimNotify);
		Net.Instance.Register((ENotifyMessageId)23459, (Action<IMessage, CallbackStatus>)SceneItemMoveTargetNotify);
		Net.Instance.Register((ENotifyMessageId)24485, (Action<IMessage, CallbackStatus>)AiControlSwitchNotify);
		Net.Instance.Register((ENotifyMessageId)25560, (Action<IMessage, CallbackStatus>)PreAiControlSwitchNotify);
		Net.Instance.Register((ENotifyMessageId)21416, (Action<IMessage, CallbackStatus>)OnPackNotify);
		Net.Instance.Register((ENotifyMessageId)16814, (Action<IMessage, CallbackStatus>)SplineMoveNotify);
		EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, RegisterAiHateEntity);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26903);
		Net.Instance.UnRegister((ENotifyMessageId)16536);
		Net.Instance.UnRegister((ENotifyMessageId)17145);
		Net.Instance.UnRegister((ENotifyMessageId)23459);
		Net.Instance.UnRegister((ENotifyMessageId)24485);
		Net.Instance.UnRegister((ENotifyMessageId)25560);
		Net.Instance.UnRegister((ENotifyMessageId)21416);
		Net.Instance.UnRegister((ENotifyMessageId)16814);
		EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, RegisterAiHateEntity);
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		return true;
	}

	private Stat? GetCombatStat(string name)
	{
		if (!CombatStatMap.TryGetValue(name, out Stat value))
		{
			value = Stat.CreateNoFlameGraph(name, "", "STATGROUP_KuroBattle");
			CombatStatMap[name] = value;
		}
		return value;
	}

	private void OnPackNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		foreach (CombatReceiveData datum in ((CombatReceivePackNotify)msg).Data)
		{
			if (datum.CombatNotifyData != null)
			{
				CombatNotifyData combatNotifyData = datum.CombatNotifyData;
				GetCombatStat(((object)combatNotifyData.MessageCase/*cast due to constrained. prefix*/).ToString());
				OnCombatNotify(combatNotifyData.CombatCommon, combatNotifyData);
			}
			else if (datum.CombatResponseData != null)
			{
				CombatResponseData combatResponseData = datum.CombatResponseData;
				GetCombatStat(((object)combatResponseData.MessageCase/*cast due to constrained. prefix*/).ToString());
				OnCombatResponse(combatResponseData.CombatCommon, combatResponseData);
			}
		}
	}

	private void OnCombatNotify(CombatCommon combatCommon, CombatNotifyData notify)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		CombatExactNotifyDataPack exactNotifyDataPack = notify.GetExactNotifyDataPack();
		string value = ((object)notify.MessageCase/*cast due to constrained. prefix*/).ToString();
		if (exactNotifyDataPack == null || !Enum.TryParse<ECombatNotifyDataMessage>(value, true, out ECombatNotifyDataMessage result))
		{
			CombatLog instance = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MessageCase :", notify.MessageCase);
			buffer[1] = ("CombatCommon :", combatCommon);
			instance.Error(CombatLog.EDebugModule.Message, null, "无法解析协议数据", buffer);
			return;
		}
		CombatDebugController.Instance.CombatInfoMessage(CombatLog.EDebugModule.Notify, (EMessageId)result, combatCommon);
		long entityId = combatCommon.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		Entity val = (Entity)(object)entity?.Entity;
		if (val == null)
		{
			CombatLog instance2 = CombatLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("MessageCase :", notify.MessageCase);
			buffer2[1] = ("CombatCommon :", combatCommon);
			buffer2[2] = ("msg", notify);
			instance2.Warn(CombatLog.EDebugModule.Notify, entityId, "服务器下发打包协议找不到实体", buffer2);
			return;
		}
		if (!CombatNet.Instance.NotifyMap.TryGetValue((ENotifyMessageId)result, out IHandler value2))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("MessageCase :", notify.MessageCase);
			buffer3[1] = ("CombatCommon :", combatCommon);
			instance3.Error((ELogModule)146, (ELogAuthor)20, "协议找不到对应的监听器", (ReadOnlySpan<(string, object)>)buffer3);
		}
		long originator = combatCommon.Originator;
		CombatMessageBuffer messageBuffer = Model.GetMessageBuffer(originator);
		if (entity != null && !entity.IsInit && value2 != null)
		{
			if (((!value2.IsCache) ?? true) ? true : false)
			{
				CombatLog instance4 = CombatLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("MessageCase :", notify.MessageCase);
				buffer4[1] = ("CombatCommon :", combatCommon);
				instance4.Warn(CombatLog.EDebugModule.Notify, entityId, "协议丢弃，实体未加载完成", buffer4);
			}
			else
			{
				messageBuffer?.AddToQueue((ENotifyMessageId)result, val, combatCommon, exactNotifyDataPack.Message);
			}
		}
		else
		{
			if (value2 == null)
			{
				return;
			}
			if (value2.Type != EHandlerType.Static)
			{
				_ = 1;
			}
			else
			{
				if (!(value2 is StaticHandler staticHandler))
				{
					return;
				}
				Func<Entity, IMessage, CombatCommon, bool> preprocessor = staticHandler.Preprocessor;
				if (preprocessor == null || preprocessor(val, exactNotifyDataPack.Message, combatCommon))
				{
					bool? isSync = value2.IsSync;
					if (isSync.HasValue && isSync == true && messageBuffer != null && GameModeModel.Instance.IsMulti)
					{
						messageBuffer.AddToQueue((ENotifyMessageId)result, val, combatCommon, exactNotifyDataPack.Message);
					}
					else
					{
						staticHandler.Listener?.Invoke(val, exactNotifyDataPack.Message, combatCommon);
					}
				}
			}
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEBUG_EDITOR")]
	[Conditional("DEVELOPMENT")]
	[Conditional("DEVELOPMENT_EDITOR")]
	private void NotifyDataReport(ECombatNotifyDataMessage id, EntityHandle? handle, CombatNotifyData notify)
	{
	}

	private void OnCombatResponse(CombatCommon combatCommon, CombatResponseData response)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, Action<IMessage>> requestMap = CombatNet.Instance.RequestMap;
		int requestId = response.RequestId;
		if (!requestMap.TryGetValue(requestId, out var value))
		{
			Log.Instance.Error((ELogModule)146, (ELogAuthor)20, "unexpected response RPC id from server", new ReadOnlySpan<(string, object)>(("messageType", (object)response.MessageCase)));
			return;
		}
		CombatExactResponseDataPack exactResponseDataPack = response.GetExactResponseDataPack();
		requestMap.Remove(requestId);
		if (exactResponseDataPack == null)
		{
			Log.Instance.Warn((ELogModule)146, (ELogAuthor)20, "unexpected null combat response", new ReadOnlySpan<(string, object)>(("messageType", (object)response.MessageCase)));
			return;
		}
		try
		{
			value?.Invoke(exactResponseDataPack.Message);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("response", exactResponseDataPack.Message);
			buffer[1] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)147, (ELogAuthor)14, "战斗协议执行response异常", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void Process(ENotifyMessageId id, Entity entity, IMessage message, CombatCommon combatCommon)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		Action<Entity, object> value2;
		if (CombatNet.Instance.NotifyMap.TryGetValue(id, out IHandler value) && value is StaticHandler { Listener: var listener })
		{
			listener?.Invoke(entity, message, combatCommon);
		}
		else if (NotifyHandles.TryGetValue((int)id, out value2))
		{
			value2(entity, message);
		}
	}

	public void RegisterAiHateEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		if (handle.EntityType == 2 || handle.EntityType == 7)
		{
			if (!AiHateEntities.Add(handle))
			{
				Log.Instance.Warn((ELogModule)147, (ELogAuthor)14, "[CombatMessageController.RegisterAiHateEntity] 当前已经注册过Monster", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, handle, EEventName.RemoveEntity, UnregisterMonster);
			}
		}
	}

	public void UnregisterMonster(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (handle.EntityType == 2 || handle.EntityType == 7)
		{
			if (!AiHateEntities.Remove(handle))
			{
				Log.Instance.Warn((ELogModule)147, (ELogAuthor)14, "[CombatMessageController.RegisterAiHateEntity] 当前Monster未被注册", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				EventSystem.Instance.RemoveWithTargetUseKey<ERemoveEntityType, EntityHandle>(this, handle, EEventName.RemoveEntity, UnregisterMonster);
			}
		}
	}

	public void RegisterPreTick(EntityComponent comp, Action<float> func)
	{
		if (!PreTickFunctions.TryAdd(comp, func))
		{
			Log.Instance.Warn((ELogModule)147, (ELogAuthor)14, "[CombatMessageController.RegisterPreTick] 当前Comp已经注册过PreTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
	}

	public void UnregisterPreTick(EntityComponent comp)
	{
		if (!PreTickFunctions.Remove(comp))
		{
			Log.Instance.Warn((ELogModule)147, (ELogAuthor)14, "[CombatMessageController.RegisterPreTick] 当前Comp未注册过PreTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
	}

	public void RegisterAfterTick(EntityComponent comp, Action<float> func)
	{
		if (!AfterTickFunctions.TryAdd(comp, func))
		{
			Log.Instance.Warn((ELogModule)147, (ELogAuthor)14, "[CombatMessageController.RegisterAfterTick] 当前Comp已经注册过AfterTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
	}

	public void UnregisterAfterTick(EntityComponent comp)
	{
		if (!AfterTickFunctions.Remove(comp))
		{
			Log.Instance.Warn((ELogModule)147, (ELogAuthor)14, "[CombatMessageController.UnregisterAfterTick] 当前Comp未注册过AfterTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
	}

	public void TickPriority1(float delta)
	{
		if (!Net.Instance.IsServerConnected() || !GameModeModel.Instance.MapDone)
		{
			return;
		}
		float delta2 = delta * 0.001f;
		foreach (CombatMessageBuffer value2 in Model.CombatMessageBufferMap.Values)
		{
			value2.OnTick(delta2);
		}
		foreach (KeyValuePair<EntityComponent, Action<float>> preTickFunction in PreTickFunctions)
		{
			EntityComponent key = preTickFunction.Key;
			Action<float> value = preTickFunction.Value;
			try
			{
				Entity entity = key.Entity;
				if (entity != null && ((ObjectBase)entity).Valid)
				{
					value(delta);
				}
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("comp", key);
				buffer[1] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)147, (ELogAuthor)14, "处理方法执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	protected override void OnAfterTick(float delta)
	{
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected Obj, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Expected Obj, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected Obj, but got Unknown
		if (!Net.Instance.IsServerConnected() || !GameModeModel.Instance.MapDone)
		{
			return;
		}
		foreach (KeyValuePair<EntityComponent, Action<float>> afterTickFunction in AfterTickFunctions)
		{
			EntityComponent key = afterTickFunction.Key;
			Action<float> value = afterTickFunction.Value;
			try
			{
				Entity entity = key.Entity;
				if (entity == null || !((ObjectBase)entity).Valid)
				{
					continue;
				}
				if (!key.Entity.Active && !LastEntityActive.Contains(key.Entity))
				{
					LastEntityActive.Remove(key.Entity);
					continue;
				}
				value(delta);
				if (key.Entity.Active)
				{
					LastEntityActive.Add(key.Entity);
				}
				else
				{
					LastEntityActive.Remove(key.Entity);
				}
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("comp", ((object)key).ToString());
				buffer[1] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)147, (ELogAuthor)14, "处理方法执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (Time.Instance.NowSeconds > LastPushAiInformationTime + 1.0 || Model.AnyHateChange)
		{
			bool flag = false;
			foreach (EntityHandle aiHateEntity in AiHateEntities)
			{
				if (!aiHateEntity.IsInit)
				{
					continue;
				}
				if (!flag)
				{
					WorldEntity? entity2 = aiHateEntity.Entity;
					flag = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterUnifiedStateComponent>() : null)?.IsInFightState() ?? false;
				}
				AiHatePush val = new AiHatePush();
				bool flag2 = GameModeModel.Instance.IsMulti || Model.AnyHateChange;
				if (flag2)
				{
					WorldEntity? entity3 = aiHateEntity.Entity;
					CharacterAiComponent characterAiComponent = ((entity3 != null) ? ((Entity)entity3).GetComponent<CharacterAiComponent>() : null);
					if (characterAiComponent != null)
					{
						foreach (KeyValuePair<int, HatredItem> item in characterAiComponent.AiController.AiHateList.GetHatredMap())
						{
							AiHateEntity val2 = new AiHateEntity();
							val2.EntityId = CreatureModel.Instance.GetCreatureDataId(item.Key);
							val2.HatredValue = (int)item.Value.HatredValue;
							val.HateList.Add(val2);
						}
					}
				}
				if (val.HateList.Count > 100)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("CreatureData", aiHateEntity.CreatureDataId);
					buffer2[1] = ("HateList", val.HateList.Count);
					instance2.Error((ELogModule)146, (ELogAuthor)20, "仇恨数据过大", (ReadOnlySpan<(string, object)>)buffer2);
				}
				if (flag2)
				{
					CombatNet.Instance.Send((EPushMessageId)19778, (Entity)(object)aiHateEntity.Entity, (IMessage)(object)val);
				}
			}
			LastPushAiInformationTime = Time.Instance.NowSeconds;
		}
		Model.AnyHateChange = false;
		if (GameModeModel.Instance.IsMulti && BlackboardController.Instance.PendingBlackboardParams.Count > 0)
		{
			foreach (EntityHandle aiHateEntity2 in AiHateEntities)
			{
				if (aiHateEntity2.IsInit)
				{
					AiBlackboardsPush val3 = new AiBlackboardsPush();
					if (BlackboardController.Instance.PendingBlackboardParams.TryGetValue(aiHateEntity2.CreatureDataId, out Dictionary<string, BlackboardParam> value2))
					{
						val3.AiBlackboards.AddRange((IEnumerable<BlackboardParam>)value2.Values);
						CombatNet.Instance.Send((EPushMessageId)26804, (Entity)(object)aiHateEntity2.Entity, (IMessage)(object)val3);
					}
					if (val3.AiBlackboards.Count > 100)
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("CreatureData", aiHateEntity2.CreatureDataId);
						buffer3[1] = ("AiBlackboards", val3.AiBlackboards.Count);
						instance3.Error((ELogModule)146, (ELogAuthor)20, "黑板数据过大", (ReadOnlySpan<(string, object)>)buffer3);
					}
				}
			}
			BlackboardController.Instance.PendingBlackboardParams.Clear();
		}
		if ((!CombatMessageModel.Instance.MoveSyncUdpMode || !GameModeModel.Instance.IsMulti) && CombatMessageModel.Instance.NeedPushMove)
		{
			MovePackagePush val4 = new MovePackagePush();
			val4.SceneOwnerId = (GameModeModel.Instance.IsMulti ? OnlineModel.Instance.OwnerId : CreatureModel.Instance.GetPlayerId());
			foreach (IMoveSync item2 in CombatMessageModel.Instance.MoveSyncSet)
			{
				MovingEntityData val5 = item2.CollectPendingMoveInfos();
				if (val5 != null)
				{
					val4.MovingEntities.Add(val5);
				}
			}
			if (val4.MovingEntities.Count > 0)
			{
				Net.Instance.Send((EPushMessageId)26098, (IMessage)(object)val4);
			}
			CombatMessageModel.Instance.NeedPushMove = false;
		}
		FlushMessagePack();
		if (CombatMessageModel.Instance.SkillDirtySet.Count <= 0)
		{
			return;
		}
		foreach (long item3 in CombatMessageModel.Instance.SkillDirtySet)
		{
			int num = (int)item3;
			CombatMessageModel.Instance?.TryClearSkillCount(num);
		}
		CombatMessageModel.Instance.SkillDirtySet.Clear();
	}

	public void FlushMessagePack()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		List<string> list = new List<string>();
		CombatSendPackRequest messagePack = Model.MessagePack;
		messagePack.HostPlayerId = CreatureModel.Instance.GetWorldOwner();
		if (messagePack.Data.Count <= 0 || !(Time.Instance.SystemNowSeconds >= CombatMessageModel.Instance.CombatMessageSendLastTime + (double)CombatMessageModel.Instance.CombatMessageSendInterval))
		{
			return;
		}
		foreach (CombatSendData datum in messagePack.Data)
		{
			CombatRequestData request = datum.Request;
			if (request != null)
			{
				string text = ((object)request.MessageCase/*cast due to constrained. prefix*/).ToString();
				Enum.TryParse<ECombatRequestDataMessage>(text, true, out ECombatRequestDataMessage result);
				CombatDebugController.Instance.CombatContextInfoMessage(CombatLog.EDebugModule.Request, (EMessageId)result, request);
				list.Add(text);
			}
		}
		Net.Instance.Call((ERequestMessageId)27155, (IMessage)(object)messagePack, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			CombatSendPackResponse val = (CombatSendPackResponse)msg;
			if (val.ReceivePackNotify != null)
			{
				OnPackNotify((IMessage?)(object)val.ReceivePackNotify, _);
			}
		}), 0);
		Model.MessagePack = new CombatSendPackRequest();
		CombatMessageModel.Instance.CombatMessageSendLastTime = Time.Instance.SystemNowSeconds;
	}

	private void ResetLocationForZRangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ResetLocationForZRangeNotify val = (ResetLocationForZRangeNotify)msg;
		long entityId = val.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity == null || !entity.Valid)
		{
			Log.Instance.Error((ELogModule)33, (ELogAuthor)32, "[ResetLocationForZRangeNotify] 找不到对应的Entity", new ReadOnlySpan<(string, object)>(("id", (object)entityId)));
		}
		else
		{
			ResetLocationForZRangeInternal(entity, val);
		}
	}

	private void ResetLocationForZRangeInternal(EntityHandle handle, ResetLocationForZRangeNotify data)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create((IVector)(object)data.ResetLocation);
		WorldEntity? entity = handle.Entity;
		CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		WorldEntity? entity2 = handle.Entity;
		BaseActorComponent baseActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
		if (handle.IsInit)
		{
			if (baseActorComponent is CharacterActorComponent characterActorComponent)
			{
				if (!characterActorComponent.FixBornLocation("ResetLocationForZRangeNotify", showLog: true, val, bUseTeleportTo: false, ignoreHalfHeight: true))
				{
					baseActorComponent?.SetActorLocation(val.ToUeVector(false), "ResetLocationForZRangeNotify", sweep: false);
				}
			}
			else if (baseActorComponent is VehicleActorComponent vehicleActorComponent)
			{
				vehicleActorComponent.FixBornLocation(val, "ResetLocationForZRangeNotify");
			}
			else
			{
				baseActorComponent?.SetActorLocation(val.ToUeVector(false), "ResetLocationForZRangeNotify", sweep: false);
			}
			if (data.NotifyRot)
			{
				FRotator val2 = WorldGlobal.ToUeRotator(data.Rotation);
				baseActorComponent?.SetActorRotation(val2, "ResetLocationForZRangeNotify");
				WorldEntity? entity3 = handle.Entity;
				if (((entity3 != null) ? ((Entity)entity3).GetComponent<NpcMoveComponent>() : null) == null)
				{
					WorldEntity? entity4 = handle.Entity;
					if (entity4 == null || ((Entity)entity4).GetComponent<RoleTeamComponent>()?.GetTeamState() != ETeamState.OnStageWithAi)
					{
						goto IL_0137;
					}
				}
				if (baseActorComponent is CharacterActorComponent characterActorComponent2)
				{
					characterActorComponent2.SetInputRotator((IRotator)(object)val2);
				}
			}
			goto IL_0137;
		}
		creatureDataComponent?.SetLocation(val.ToProtocolVector());
		if (data.NotifyRot)
		{
			creatureDataComponent?.SetRotation(data.Rotation);
		}
		goto IL_01df;
		IL_0137:
		WorldEntity? entity5 = handle.Entity;
		CharacterMoveComponent obj = ((entity5 != null) ? ((Entity)entity5).GetComponent<CharacterMoveComponent>() : null);
		WorldEntity? entity6 = handle.Entity;
		VehicleMoveComponent vehicleMoveComponent = ((entity6 != null) ? ((Entity)entity6).GetComponent<VehicleMoveComponent>() : null);
		obj?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		vehicleMoveComponent?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		WorldEntity? entity7 = handle.Entity;
		((entity7 != null) ? ((Entity)entity7).GetComponent<BaseMovementSyncComponent>() : null)?.ClearReplaySamples();
		WorldEntity? entity8 = handle.Entity;
		((entity8 != null) ? ((Entity)entity8).GetComponent<SceneItemManipulatableComponent>() : null)?.ResetManipulatableState();
		goto IL_01df;
		IL_01df:
		if (data.ChangeInitPos)
		{
			creatureDataComponent?.SetInitLocation(val.ToProtocolVector());
			WorldEntity? entity9 = handle.Entity;
			((entity9 != null) ? ((Entity)entity9).GetComponent<CharacterActorComponent>() : null)?.SetInitLocation(OneOf<Vector, FVectorDouble>.op_Implicit(val.ToProtocolVector()));
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("CreatureDataId", handle.CreatureDataId);
		buffer[1] = ("PbDataId", handle.PbDataId);
		buffer[2] = ("EntityId", ((ObjectBase)handle.Entity).Id);
		buffer[3] = ("ChangeInitPos", data.ChangeInitPos);
		buffer[4] = ("IsInit", handle.IsInit);
		buffer[5] = ("Location", ((object)val).ToString());
		buffer[6] = ("FinalLocation", baseActorComponent?.ActorLocationProxy);
		instance.Info((ELogModule)9, (ELogAuthor)14, "ResetLocationForZRangeNotify 重置实体位置", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void MoveInfoHandle(MovingEntityData data)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		long entityId = data.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		long originator = data.Originator;
		_ = IsDebugMessageLog;
		if (entity == null)
		{
			return;
		}
		if (data.MoveInfos == null || data.MoveInfos.Count <= 0)
		{
			Log.Instance.Error((ELogModule)146, (ELogAuthor)14, "[CombatMessageController.MoveInfosHandle], MoveInfos 是空的", new ReadOnlySpan<(string, object)>(("Originator", (object)originator)));
			return;
		}
		float timeStamp = data.MoveInfos[0].TimeStamp;
		if (!((Entity)entity.Entity).Active)
		{
			if (entity.IsInit)
			{
				BaseMovementSyncComponent component = ((Entity)entity.Entity).GetComponent<BaseMovementSyncComponent>();
				CharacterDriveVehicleComponent component2 = ((Entity)entity.Entity).GetComponent<CharacterDriveVehicleComponent>();
				if (component2 != null && component2.Seat >= 0)
				{
					component?.ClearReplaySamples();
					return;
				}
				RepeatedField<MoveReplaySample> moveInfos = data.MoveInfos;
				MoveReplaySample val = moveInfos[moveInfos.Count - 1];
				CopyToUeVector(val.Location, ref LocationCatch);
				CopyToUeRotator(val.Rotation, ref RotationCatch);
				((Entity)entity.Entity).GetComponent<CharacterActorComponent>()?.SetActorLocationAndRotation(LocationCatch, RotationCatch, "MoveInfosHandle");
				component?.ClearReplaySamples();
			}
		}
		else
		{
			CombatMessageBuffer messageBuffer = Model.GetMessageBuffer(originator);
			if (messageBuffer != null)
			{
				CreatureDataComponent component3 = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>();
				Model.SetEntityMap(entity.Id, originator);
				messageBuffer.RecordMessageTime(timeStamp, component3.GetPbDataId(), udpMessage: true);
			}
			BaseMovementSyncComponent component4 = ((Entity)entity.Entity).GetComponent<BaseMovementSyncComponent>();
			if (component4 != null)
			{
				component4.ReceiveMoveInfos(data.MoveInfos, (int)originator, timeStamp);
			}
			else
			{
				CombatLog.Instance.Warn(CombatLog.EDebugModule.Move, (Entity?)(object)entity.Entity, "entity不存在组件CharacterMovementSyncComponent", ("creatureDataId", (object)entityId));
			}
		}
	}

	private void MotorAnimInfoHandle(MotorAnimEntity data)
	{
		long entityId = data.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity != null)
		{
			if (data.MotorAnimInfos == null || data.MotorAnimInfos.Count <= 0)
			{
				Log.Instance.Error((ELogModule)146, (ELogAuthor)36, "[CombatMessageController.MotorAnimInfoHandle], MotorAnimInfos 是空的", new ReadOnlySpan<(string, object)>(("creatureDataId", (object)entityId)));
			}
			WorldEntity? entity2 = entity.Entity;
			((entity2 != null) ? ((Entity)entity2).GetComponent<MotorAnimationSyncComponent>() : null)?.ReceiveMotorAnimSample((IList<MotorAnimInfo>)data.MotorAnimInfos);
		}
	}

	private void MovePackageNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (MovingEntityData movingEntity in ((MovePackageNotify)msg).MovingEntities)
		{
			MoveInfoHandle(movingEntity);
		}
	}

	private void UDPMovePackageNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (MovingEntityData movingEntity in ((UDPMovePackageNotify)msg).MovingEntities)
		{
			MoveInfoHandle(movingEntity);
		}
	}

	private void UDPMotorAnimNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorAnimEntity motorAnimEntity in ((MotorAnimReplaySampleUdpNotify)msg).MotorAnimEntities)
		{
			MotorAnimInfoHandle(motorAnimEntity);
		}
	}

	private void SceneItemMoveTargetNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SceneItemMoveTargetNotify val = (SceneItemMoveTargetNotify)msg;
		long entityId = val.MoveInfo.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity != null)
		{
			WorldEntity? entity2 = entity.Entity;
			((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemMoveComponent>() : null)?.HandleMoveToTarget(val);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void EntityIsVisibleNotify(Entity entity, EntityIsVisibleNotify data, CombatCommon? combatCommon = null)
	{
		if (!entity.IsInit)
		{
			entity.GetComponent<CreatureDataComponent>()?.SetVisible(data.IsVisible);
			return;
		}
		CombatLog.Instance.Info(CombatLog.EDebugModule.Actor, entity, "Entity通知设置显隐", ("v", (object)data.IsVisible));
		CreatureController.Instance.SetEntityEnable(entity, data.IsVisible, "CombatMessageController.EntityIsVisibleNotify");
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void ActorIsVisibleNotify(Entity entity, ActorVisibleNotify data, CombatCommon? combatCommon = null)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			component.ActorVisible = data.IsActorVisible;
		}
		if (entity.IsInit)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Actor, entity, "Actor通知设置显隐", ("v", (object)data.IsActorVisible));
			CreatureController.Instance.SetActorVisible(entity, data.IsActorVisible, data.IsActorVisible, data.IsActorVisible, "ActorIsVisibleNotify");
		}
	}

	private void OnSyncAiInformation(AiControlSwitch switchInfo)
	{
		long entityId = switchInfo.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Ai, entityId, "OnSyncAiInformation 不存在实体", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WorldEntity? entity2 = entity.Entity;
		CharacterAiComponent characterAiComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterAiComponent>() : null);
		if (characterAiComponent == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Ai, entityId, "OnSyncAiInformation 不存在CharacterAiComponent", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			characterAiComponent.OnSyncAiInformation(switchInfo);
		}
	}

	private void AiControlSwitchNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (AiControlSwitch aiControlSwitchInfo in ((AiControlSwitchNotify)msg).AiControlSwitchInfos)
		{
			OnSyncAiInformation(aiControlSwitchInfo);
		}
	}

	protected void PreAiControlSwitchNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (long entityId in ((PreAiControlSwitchNotify)msg).EntityIds)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
			if (entity == null)
			{
				CombatLog.Instance.Warn(CombatLog.EDebugModule.Ai, entityId, "PreAiControlSwitchNotify 不存在实体", ("id", (object)entityId));
				continue;
			}
			WorldEntity? entity2 = entity.Entity;
			((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterAiComponent>() : null)?.AiController.PreSwitchControl();
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void EntityLoadCompleteNotify(Entity entity, EntityLoadCompleteNotify data, CombatCommon? combatCommon = null)
	{
		int playerId = data.PlayerId;
		foreach (long entityId in data.EntityIds)
		{
			EntityHandle entity2 = CreatureModel.Instance.GetEntity(entityId);
			if (entity2 != null)
			{
				WorldEntity? entity3 = entity2.Entity;
				((entity3 != null) ? ((Entity)entity3).GetComponent<CharacterAiComponent>() : null)?.SetLoadCompletePlayer(playerId);
			}
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void PlayerRebackSceneNotify(Entity entity, PlayerRebackSceneNotify data, CombatCommon? combatCommon = null)
	{
		long curControlEntityId = data.CurControlEntityId;
		EntityHandle entity2 = CreatureModel.Instance.GetEntity(curControlEntityId);
		if (entity2 != null)
		{
			((Entity)entity2.Entity).GetComponent<CharacterMovementSyncComponent>().ClearReplaySamples();
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void MaterialNotify(Entity entity, MaterialNotify data, CombatCommon? combatCommon = null)
	{
		if (string.IsNullOrEmpty(data.MaterialInfo.AssetName) || data.MaterialInfo.AssetName == "None")
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Material, entity, "材质同步失败，参数非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseCharacterComponent baseChar = ((entity != null) ? entity.GetComponent<BaseCharacterComponent>() : null);
		if (baseChar?.Actor == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Material, entity, "材质同步失败，Actor为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (data.MaterialInfo.IsGroup)
		{
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerDataGroup_C>(data.MaterialInfo.AssetName, (Action<PD_CharacterControllerDataGroup_C, string>)((PD_CharacterControllerDataGroup_C? asset, string assetPath) =>
			{
				if (asset == null)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "无法找到材质效果", new ReadOnlySpan<(string, object)>(("data.MaterialInfo.AssetName", (object)data.MaterialInfo.AssetName)));
				}
				else
				{
					baseChar.Actor.CharRenderingComponent.AddMaterialControllerDataGroup((UObject?)(object)asset);
				}
			}), 100, "js_undefined");
			return;
		}
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(data.MaterialInfo.AssetName, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? asset, string assetPath) =>
		{
			if (asset == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "无法找到材质效果组", new ReadOnlySpan<(string, object)>(("data.MaterialInfo.AssetName", (object)data.MaterialInfo.AssetName)));
			}
			else
			{
				baseChar.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)asset);
			}
		}), 100, "js_undefined");
	}

	private void SplineMoveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SplineMoveNotify val = (SplineMoveNotify)msg;
		EntityHandle entity = CreatureModel.Instance.GetEntity(val.EntityId);
		if (entity == null || !entity.IsInit)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Notify, null, "SplineMoveNotify实体不存在", ("id", (object)val.EntityId));
			return;
		}
		WorldEntity? entity2 = entity.Entity;
		((entity2 != null) ? ((Entity)entity2).GetComponent<VehicleMovementSyncComponent>() : null)?.HandleSplineMoveNotify(val.PathId, val.PathRatio);
	}

	private void CopyToUeVector(Vector inV, ref FVectorDouble outV)
	{
		outV.X = inV.X;
		outV.Y = inV.Y;
		outV.Z = inV.Z;
	}

	private void CopyToUeRotator(Rotator inV, ref FRotator outV)
	{
		outV.Pitch = inV.Pitch;
		outV.Roll = inV.Roll;
		outV.Yaw = inV.Yaw;
	}

	public static CombatMessageController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new CombatMessageController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CombatMessageController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public CombatMessageController()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
	}
}
