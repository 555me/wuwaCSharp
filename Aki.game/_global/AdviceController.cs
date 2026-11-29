using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.CreatureTools;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class AdviceController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenAdviceInfoView_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AdviceController _003C_003E4__this;

		public int entityId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdviceController adviceController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				}
				if (!adviceController.CheckEntityIfInBattle())
				{
					AdviceModel.Instance.SetCurrentEntityId(entityId);
					adviceController.PlayMotionAnimation(entityId);
					val = UiManager.Instance.OpenViewAsync(EUiViewName.AdviceInfoView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenAdviceInfoView_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00ab;
				}
				result = false;
				goto end_IL_000e;
				IL_00ab:
				int? result2 = val.GetResult();
				EventSystem.Instance.Emit(EEventName.RefreshAdviceInfoView);
				AdviceData adviceData = AdviceModel.Instance.GetCurrentEntityAdviceData()?.GetAdviceData();
				AdviceEntityData currentEntityAdviceData = AdviceModel.Instance.GetCurrentEntityAdviceData();
				AdviceWatchLogData adviceWatchLogData = new AdviceWatchLogData();
				if (adviceData != null)
				{
					adviceWatchLogData.l_advice_id = adviceData.GetAdviceBigId()?.ToString() ?? "";
				}
				if (adviceData != null)
				{
					List<AdviceContentData> adviceContentData = adviceData.GetAdviceContentData();
					List<LogAdviceData> list = new List<LogAdviceData>();
					List<AdviceContentData>.Enumerator enumerator = adviceContentData.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							AdviceContentData current = enumerator.Current;
							LogAdviceData logAdviceData = new LogAdviceData();
							logAdviceData.Phrase(current);
							list.Add(logAdviceData);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					adviceWatchLogData.o_content = list;
				}
				if (currentEntityAdviceData != null)
				{
					adviceWatchLogData.i_creator_id = (int)currentEntityAdviceData.GetPlayerId();
				}
				Nullable areaInfo = AreaModel.Instance.AreaInfo;
				int i_area_id;
				Area valueOrDefault;
				if (!areaInfo.HasValue)
				{
					i_area_id = 0;
				}
				else
				{
					valueOrDefault = areaInfo.GetValueOrDefault();
					i_area_id = valueOrDefault.AreaId;
				}
				adviceWatchLogData.i_area_id = i_area_id;
				areaInfo = AreaModel.Instance.AreaInfo;
				int i_father_area_id;
				if (!areaInfo.HasValue)
				{
					i_father_area_id = 0;
				}
				else
				{
					valueOrDefault = areaInfo.GetValueOrDefault();
					i_father_area_id = valueOrDefault.Father;
				}
				adviceWatchLogData.i_father_area_id = i_father_area_id;
				Vector val2 = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
				if (val2 != null)
				{
					adviceWatchLogData.f_pos_x = (float)val2.X;
					adviceWatchLogData.f_pos_y = (float)val2.Y;
					adviceWatchLogData.f_pos_z = (float)val2.Z;
				}
				areaInfo = AreaModel.Instance.AreaInfo;
				int i_expression;
				if (!areaInfo.HasValue)
				{
					i_expression = 0;
				}
				else
				{
					valueOrDefault = areaInfo.GetValueOrDefault();
					i_expression = valueOrDefault.AreaId;
				}
				adviceWatchLogData.i_expression = i_expression;
				areaInfo = AreaModel.Instance.AreaInfo;
				int i_motion;
				if (!areaInfo.HasValue)
				{
					i_motion = 0;
				}
				else
				{
					valueOrDefault = areaInfo.GetValueOrDefault();
					i_motion = valueOrDefault.Father;
				}
				adviceWatchLogData.i_motion = i_motion;
				LogReportController.Instance.LogReport(adviceWatchLogData);
				result = result2.HasValue;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public const int INFO_ADVICE_ITEM_TYPE = 20;

	private const string PROFILE_KEY = "Advice";

	private static AdviceController? _Instance;

	public static AdviceController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnGetFriendInitData, (Action)RequestAdviceData);
		EventSystem.Instance.Add(EEventName.OnItemUse, (Delegate)new Action<int, int>(OnItemUse));
		EventSystem.Instance.Add(EEventName.OriginWorldLevelUp, (Action)OnWorldLevelUp);
		EventSystem.Instance.Add(EEventName.OnPlayerLevelChanged, (Delegate)new Action<int, int, int, int, int, int, int>(OnPlayerLevelChanged));
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnCrossDay);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnGetFriendInitData, (Action)RequestAdviceData);
		EventSystem.Instance.Remove(EEventName.OnItemUse, (Delegate)new Action<int, int>(OnItemUse));
		EventSystem.Instance.Remove(EEventName.OriginWorldLevelUp, (Action)OnWorldLevelUp);
		EventSystem.Instance.Remove(EEventName.OnPlayerLevelChanged, (Delegate)new Action<int, int, int, int, int, int, int>(OnPlayerLevelChanged));
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnCrossDay);
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26807, (Action<IMessage, CallbackStatus>)OnAdviceContentUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)24508, (Action<IMessage, CallbackStatus>)OnAdviceVoteUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20844, (Action<IMessage, CallbackStatus>)OnAdviceUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29551, (Action<IMessage, CallbackStatus>)OnAdviceSettingNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26807);
		Net.Instance.UnRegister((ENotifyMessageId)24508);
		Net.Instance.UnRegister((ENotifyMessageId)29551);
		Net.Instance.UnRegister((ENotifyMessageId)20844);
	}

	private void OnWorldLevelUp()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.AdviceInfoView))
		{
			UiManager.Instance.CloseView(EUiViewName.AdviceInfoView);
		}
	}

	private void OnPlayerLevelChanged(int lastLevel, int currentLevel, int currentExp, int lastExp, int addExp, int currentMaxExp, int lastMaxExp)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.AdviceInfoView))
		{
			UiManager.Instance.CloseView(EUiViewName.AdviceInfoView);
		}
	}

	private void OnItemUse(int configId, int useCount)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(configId);
		if (!itemConfig.HasValue)
		{
			return;
		}
		ItemInfo value = itemConfig.Value;
		if (value.Parameters() == null)
		{
			return;
		}
		value = itemConfig.Value;
		if (value.Parameters().Count > 0)
		{
			value = itemConfig.Value;
			if (value.Parameters().TryGetValue(20, out var value2) && value2 != 0)
			{
				OpenAdviceCreateView();
			}
		}
	}

	private void OnCrossDay()
	{
		AdviceModel.Instance.ResetVoteIds();
	}

	public void OpenAdviceConjunctionSelectView()
	{
		AdviceModel instance = AdviceModel.Instance;
		instance.CurrentChangeWordType = EChangeWordType.Conjunction;
		instance.CurrentSelectWordId = instance.CurrentConjunctionId;
		UiManager.Instance.OpenView(EUiViewName.AdviceWordView);
	}

	public void OpenAdviceWordSelectView(int wordIndex)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		AdviceModel instance = AdviceModel.Instance;
		if (instance.CurrentWordMap.TryGetValue(wordIndex, out var value) && value > 0)
		{
			instance.CurrentSelectSortTypeId = AdviceConfig.Instance.GetAdviceWordType(value).GetValueOrDefault();
			instance.CurrentSelectSortWordId = value;
		}
		else
		{
			IReadOnlyList<AdviceWordType> adviceWordTypeConfigs = AdviceConfig.Instance.GetAdviceWordTypeConfigs();
			int num;
			if (adviceWordTypeConfigs == null || adviceWordTypeConfigs.Count <= 0)
			{
				num = 0;
			}
			else
			{
				AdviceWordType val = adviceWordTypeConfigs[0];
				num = val.Id;
			}
			int currentSelectSortTypeId = num;
			instance.CurrentSelectSortTypeId = currentSelectSortTypeId;
			instance.CurrentSelectSortWordId = -1;
		}
		instance.CurrentSelectWordIndex = wordIndex;
		UiManager.Instance.OpenView(EUiViewName.AdviceSortWordView);
	}

	public void OpenAdviceSentenceSelectView()
	{
		AdviceModel instance = AdviceModel.Instance;
		if (instance.CurrentLineModel == ELineMode.SingleLine)
		{
			instance.CurrentChangeWordType = EChangeWordType.Sentence;
			instance.CurrentSentenceWordMap.TryGetValue(0, out var value);
			instance.CurrentSelectWordId = value;
			instance.CurrentPreSelectSentenceIndex = 0;
			UiManager.Instance.OpenView(EUiViewName.AdviceWordView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.AdviceMutiSentenceSelectView);
		}
	}

	public void OpenAdviceExpressionView()
	{
		UiManager.Instance.OpenView(EUiViewName.AdviceExpressionView);
	}

	public void OpenAdviceCreateView()
	{
		if (AdviceModel.Instance.GetCreateAdvicePreConditionState())
		{
			AdviceModel.Instance.ResetWordData();
			UiManager.Instance.OpenView(EUiViewName.AdviceCreateView);
		}
		else
		{
			string createPreConditionFailText = AdviceModel.Instance.GetCreatePreConditionFailText();
			GenericPromptController.Instance.ShowPromptByCode(createPreConditionFailText);
		}
	}

	public void OpenAdviceView()
	{
		AdviceModel.Instance.AdviceViewShowId = null;
		UiManager.Instance.OpenView(EUiViewName.AdviceView);
	}

	[AsyncStateMachine(typeof(_003COpenAdviceInfoView_003Ed__18))]
	public UniTask<bool> OpenAdviceInfoView(int entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAdviceInfoView_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.entityId = entityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAdviceInfoView_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckEntityIfInBattle()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
			{
				GenericPromptController.Instance.ShowPromptByCode("BattleCannotOpenAdvice");
				return true;
			}
		}
		return false;
	}

	private void PlayMotionAnimation(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null)
		{
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			if (component?.GetAdviceInfo()?.GetAdviceData() != null && component.GetAdviceInfo().GetAdviceData().GetAdviceMotionId() > 0)
			{
				AdviceModel.Instance.GetAdviceMotionActor(entityId).PlayMotion(entityId);
			}
			val.GetComponent<SceneItemAdviceComponent>()?.DoInteract();
		}
	}

	private void RequestAdviceData()
	{
		AdviceRequest val = AdviceRequest.Create();
		Net.Instance.Call((ERequestMessageId)18888, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			AdviceResponse val2 = (AdviceResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28496);
			}
			else if (val2 != null)
			{
				AdviceModel.Instance.PhraseAdviceData(val2);
			}
		}), 0);
	}

	public void RequestCreateAdvice(Vector position, Rotator rotator, AdviceContentData[] adviceContent, Action callback)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		AdviceCreateRequest val = AdviceCreateRequest.Create();
		val.Pos = new Vector
		{
			X = (float)position.X,
			Y = (float)position.Y,
			Z = (float)position.Z
		};
		val.Rot = new Rotator
		{
			Pitch = rotator.Pitch,
			Yaw = rotator.Yaw,
			Roll = rotator.Roll
		};
		val.Contents.Add((IEnumerable<PbAdviceContent>)new List<PbAdviceContent>());
		foreach (AdviceContentData adviceContentData in adviceContent)
		{
			val.Contents.Add(adviceContentData.ConvertToPb());
		}
		Net.Instance.Call((ERequestMessageId)15651, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			AdviceCreateResponse val2 = (AdviceCreateResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21101);
			}
			else
			{
				callback?.Invoke();
				GenericPromptController.Instance.ShowPromptByCode("HasPublishAdvice");
				if (val2 != null)
				{
					AdviceModel.Instance.PhraseAdviceCreateData(val2);
				}
			}
		}), 0);
	}

	public void RequestModifyAdvice(long id, AdviceContentData[] adviceContent)
	{
		AdviceModifyRequest val = AdviceModifyRequest.Create();
		val.Id = id;
		val.Contents.Add((IEnumerable<PbAdviceContent>)new List<PbAdviceContent>());
		AdviceContentData[] array = adviceContent;
		foreach (AdviceContentData adviceContentData in array)
		{
			val.Contents.Add(adviceContentData.ConvertToPb());
		}
		Net.Instance.Call((ERequestMessageId)28125, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			AdviceModifyResponse val2 = (AdviceModifyResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17723);
			}
			else
			{
				AdviceModel.Instance.OnModifyAdvice(id, adviceContent);
			}
		}), 0);
	}

	public void RequestDeleteAdvice(long id)
	{
		AdviceDeleteRequest val = AdviceDeleteRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)18590, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			AdviceDeleteResponse val2 = (AdviceDeleteResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16321);
			}
			else
			{
				AdviceModel.Instance.OnDeleteAdvice(id);
			}
		}), 0);
	}

	public void RequestVote(long entityId, long adviceId, PbAdviceVoteType type)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		AdviceVoteRequest val = AdviceVoteRequest.Create();
		val.Id = entityId;
		val.Type = type;
		Net.Instance.Call((ERequestMessageId)25561, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			AdviceVoteResponse val2 = (AdviceVoteResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28616);
				EventSystem.Instance.Emit(EEventName.OnAdviceVoteNotify);
			}
			else
			{
				AdviceModel.Instance.OnRequestVote(adviceId, type);
			}
		}), 0);
	}

	private void OnAdviceContentUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AdviceContentUpdateNotify val = (AdviceContentUpdateNotify)msg;
		int num = (int)MathUtils.Instance.LongToBigInt(val.Id);
		Entity val2 = EntitySystem.Instance.Get(num);
		if (val2 != null)
		{
			val2.GetComponent<CreatureDataComponent>()?.GetAdviceInfo()?.PhraseContent(new List<PbAdviceContent>((IEnumerable<PbAdviceContent>)val.Contents));
		}
	}

	private void OnAdviceVoteUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AdviceVoteUpdateNotify val = (AdviceVoteUpdateNotify)msg;
		long creatureDataId = MathUtils.Instance.LongToNumber(val.Id);
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		if (entity == null || !entity.Valid || entity.Entity == null)
		{
			return;
		}
		CreatureDataComponent component = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>();
		if (component?.GetAdviceInfo() != null)
		{
			component.GetAdviceInfo().PhraseVote(val.UpVote);
			AdviceData adviceData = component.GetAdviceInfo().GetAdviceData();
			if (adviceData != null && adviceData.GetAdviceBigId().HasValue)
			{
				AdviceModel.Instance.OnAdviceVoteUpdate(adviceData.GetAdviceBigId().Value, val);
			}
		}
	}

	private void OnAdviceUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AdviceUpdateNotify response = (AdviceUpdateNotify)msg;
		AdviceModel.Instance.OnAdviceUpdateNotify(response);
	}

	private void OnAdviceSettingNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AdviceSettingNotify val = (AdviceSettingNotify)msg;
		AdviceModel.Instance.SetAdviceShowSetting(val.IsShow);
	}

	public void RequestSetAdviceShowState(bool state)
	{
		AdviceSetRequest message = AdviceSetRequest.Create();
		message.IsShow = state;
		Net.Instance.Call((ERequestMessageId)19398, (IMessage)(object)message, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			AdviceSetResponse val = (AdviceSetResponse)msg;
			if (val == null || (int)val.ErrorCode > 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 21812);
			}
			else
			{
				AdviceModel.Instance.SetAdviceShowSetting(message.IsShow);
			}
		}), 0);
	}

	public bool CheckInInValidArea()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> adviceCannotPutArea = AdviceConfig.Instance.GetAdviceCannotPutArea();
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		int num;
		if (!areaInfo.HasValue)
		{
			num = 0;
		}
		else
		{
			Area valueOrDefault = areaInfo.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		int num2 = num;
		if (adviceCannotPutArea != null)
		{
			foreach (int item in adviceCannotPutArea)
			{
				if (item == num2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckBehindAdviceActor()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		int playerId = FunctionModel.Instance.PlayerId;
		int adviceCannotPutDistance = AdviceConfig.Instance.GetAdviceCannotPutDistance();
		if (allEntities == null)
		{
			return false;
		}
		foreach (EntityHandle item in allEntities)
		{
			if (item?.Entity == null)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)item.Entity).GetComponent<CreatureDataComponent>();
			if (component == null || component.GetAdviceInfo()?.GetPlayerId() != playerId)
			{
				continue;
			}
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			AActor val = ((Entity)item.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (baseCharacter != null && val != null)
			{
				FVectorDouble val2 = val.D_K2_GetActorLocation();
				FVectorDouble val3 = ((AActor)baseCharacter).D_K2_GetActorLocation();
				if (UKismetMathLibrary.D_Vector_Distance(val2, val3) <= (double)adviceCannotPutDistance)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIfStandAndInValidActor()
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return false;
		}
		Vector actorLocationProxy = characterActorComponent.ActorLocationProxy;
		val.DeepCopy(actorLocationProxy);
		val.Z += (double)characterActorComponent.DefaultHalfHeight;
		val2.DeepCopy(actorLocationProxy);
		val2.Z -= (double)(characterActorComponent.DefaultHalfHeight + 300f);
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		if (actorTrace == null)
		{
			return false;
		}
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)characterActorComponent.Actor;
		actorTrace.Radius = characterActorComponent.DefaultRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)val);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)val2);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)characterActorComponent.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "Advice", "Advice"))
		{
			TraceElementModel.Instance.ClearActorTrace();
			return false;
		}
		UKuroHitResult hitResult = ((UTraceBaseElement)actorTrace).HitResult;
		int num = ((hitResult != null) ? hitResult.GetHitCount() : 0);
		for (int i = 0; i < num; i++)
		{
			UKuroHitResult hitResult2 = ((UTraceBaseElement)actorTrace).HitResult;
			Nullable val3 = ((hitResult2 == null) ? ((Nullable)null) : hitResult2.Actors?.Get(i));
			if (val3.HasValue)
			{
				Nullable val4 = val3;
				if (!GetActorIfValidForAdvice(val4.HasValue ? TWeakObjectPtr<AActor>.op_Implicit(val4.GetValueOrDefault()) : null))
				{
					TraceElementModel.Instance.ClearActorTrace();
					return false;
				}
			}
		}
		TraceElementModel.Instance.ClearActorTrace();
		return true;
	}

	private bool GetActorIfValidForAdvice(AActor hitActor)
	{
		if (hitActor != null && hitActor is IBPI_CreatureInterface_C)
		{
			int num = (hitActor as IBPI_CreatureInterface_C)?.GetEntityId() ?? 0;
			Entity val = EntitySystem.Instance.Get(num);
			if (val != null && ((ObjectBase)val).Valid)
			{
				return false;
			}
			return true;
		}
		EntityHandle? entityHandle = SceneInteractionModel.Instance?.GetEntityByActor(hitActor);
		if (entityHandle != null && entityHandle.Valid)
		{
			return false;
		}
		return true;
	}

	public static AdviceController GetOrCreateInstance()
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
		_Instance = new AdviceController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AdviceController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
