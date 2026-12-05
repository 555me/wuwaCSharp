using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

[Controller(0)]
public class SpringManorController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeRoleRequest_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int targetRoleId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c0;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023b;
				}
				FormationModel instance = FormationModel.Instance;
				FormationData currentFormationData = instance.CurrentFormationData;
				if (currentFormationData == null)
				{
					Log.Instance.Error((ELogModule)321, (ELogAuthor)91, "尝试切换角色，但没有当前编队数据！", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					int? currentFormationId = instance.CurrentFormationId;
					if (!currentFormationId.HasValue)
					{
						Log.Instance.Error((ELogModule)321, (ELogAuthor)91, "尝试切换角色，但没有当前角色ID！", default(ReadOnlySpan<(string, object)>));
					}
					else if (currentFormationId != targetRoleId)
					{
						List<int> list = new List<int>();
						List<int>.Enumerator enumerator = currentFormationData.RoleIdList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								list.Add(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						bool flag = list.Contains(targetRoleId);
						int index = currentFormationData.CurrentRolePosition - 1;
						if (flag)
						{
							int index2 = list.IndexOf(targetRoleId);
							int value = list[index];
							list[index] = list[index2];
							list[index2] = value;
						}
						else
						{
							list[index] = targetRoleId;
						}
						val = FormationNetHandler.UpdateFormationRequest(instance.CurrentFormationId.Value, isCurrent: true, list.ToArray(), targetRoleId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CChangeRoleRequest_003Ed__51>(ref val, ref this);
							return;
						}
						goto IL_01c0;
					}
				}
				goto end_IL_0007;
				IL_01c0:
				if (val.GetResult() && SceneTeamModel.Instance.LoadTeamPromise != null)
				{
					val = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CChangeRoleRequest_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_023b;
				}
				goto end_IL_0007;
				IL_023b:
				val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	public int LatestUnlockBookItemId;

	public int LatestUnlockBrochureId;

	private TimerHandle? TrackCheckTimerHandle;

	private const int AUTO_CHECK_TRACK_RANGE_INTERVAL = 500;

	private const int VECTOR_DIMENSION = 3;

	private static SpringManorController? _Instance;

	public static SpringManorController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_Spring26ActivityEntry";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new SpringManorSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new SpringManorData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public void RequestExhibitionSave(List<EntityItemBundleInfo> bundleInfos)
	{
		ExhibitionItemSaveRequest val = ExhibitionItemSaveRequest.Create();
		val.EntityItemBundleInfos.AddRange((IEnumerable<EntityItemBundleInfo>)bundleInfos);
		Net.Instance.Call((ERequestMessageId)24520, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ExhibitionItemSaveResponse val2 = (ExhibitionItemSaveResponse)msg;
			if (val2 != null && (int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)18661);
			}
		}), 0);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16164, (Action<IMessage, CallbackStatus>)OnSpringFestivalUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26608, (Action<IMessage, CallbackStatus>)OnAtmosphereUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)27626, (Action<IMessage, CallbackStatus>)OnBookItemUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16164);
		Net.Instance.UnRegister((ENotifyMessageId)26608);
		Net.Instance.UnRegister((ENotifyMessageId)27626);
	}

	private void OnAtmosphereUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		SpringFestivalAtmosphereUpdateNotify val = (SpringFestivalAtmosphereUpdateNotify)msg;
		SpringManorModel instance = SpringManorModel.Instance;
		SpringManorData activityData = instance.ActivityData;
		int atmosphere = activityData.GetAtmosphere();
		int atmosphere2 = val.Atmosphere;
		int atmosphereLevel = activityData.GetAtmosphereLevel();
		int atmosphereLevel2 = val.AtmosphereLevel;
		int id = (instance.IsMaxLevel(atmosphereLevel2) ? atmosphereLevel2 : (atmosphereLevel2 + 1));
		AtmosphereLevel value = SpringManorConfig.Instance.GetLevelConfigById(id).Value;
		int atmosphereNeed = value.AtmosphereNeed;
		bool flag = instance.CheckInInstance();
		if ((atmosphere < atmosphere2) & flag)
		{
			SpringManorAtmosphereLevelUpViewData param = new SpringManorAtmosphereLevelUpViewData
			{
				OldLevel = atmosphereLevel,
				NewLevel = atmosphereLevel2,
				OldAtmosphere = atmosphere,
				NewAtmosphere = atmosphere2,
				MaxAtmosphere = atmosphereNeed
			};
			UiManager.Instance.OpenView(EUiViewName.SpringManorAtmosphereLevelUpView, param);
			value = SpringManorConfig.Instance.GetLevelConfigById(atmosphereLevel2).Value;
			bool flag2 = value.UnlockFunctionLength > 0;
			if ((atmosphereLevel2 > atmosphereLevel) & flag2)
			{
				UiManager.Instance.OpenView(EUiViewName.SpringManorUnlockView);
			}
			int atmosphereLevelStage = instance.GetAtmosphereLevelStage(atmosphereLevel);
			int atmosphereLevelStage2 = instance.GetAtmosphereLevelStage(atmosphereLevel2);
			if (atmosphereLevelStage2 > atmosphereLevelStage)
			{
				AtmosphereStageUpParam atmosphereStageUpParam = new AtmosphereStageUpParam
				{
					OldAtmosphere = atmosphere,
					NewAtmosphere = atmosphere2,
					OldLevel = atmosphereLevel,
					NewLevel = atmosphereLevel2,
					Stage = atmosphereLevelStage2
				};
				instance.SetAtmosphereStageUpParam(atmosphereStageUpParam);
			}
		}
		SpringManorModel.Instance?.ActivityData.OnAtmosphereUpdateNotify(atmosphere2, atmosphereLevel2);
		EventSystem.Instance.Emit(EEventName.SpringManorAtmosphereUpdate);
	}

	private void OnSpringFestivalUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SpringFestivalUpdateNotify val = (SpringFestivalUpdateNotify)msg;
		if (val.FunctionId != 0)
		{
			OnFunctionOpenNotify(val.FunctionId);
		}
		else if (val.Task != null)
		{
			OnTaskUpdateNotify(val.Task);
		}
		else if (val.SkipEntry != null)
		{
			OnSkipEntryUpdateNotify(val.SkipEntry);
		}
		else if (val.JokerLevelInfos != null)
		{
			OnJokerLevelUpdateNotify(val.JokerLevelInfos);
		}
	}

	private void OnSkipEntryUpdateNotify(SpringSkipEntry skipEntry)
	{
		SpringManorModel.Instance?.ActivityData.OnSkipEntryUpdateNotify(skipEntry);
	}

	private void OnJokerLevelUpdateNotify(GuessJokerLevelInfoArray jokerLevelInfos)
	{
		SpringManorModel.Instance?.ActivityData.UpdateGuessJokerGameData(jokerLevelInfos.GuessJokerLevelInfos);
	}

	private void OnFunctionOpenNotify(int functionId)
	{
		SpringManorModel.Instance?.ActivityData.OnFunctionUpdateNotify(functionId);
		EventSystem.Instance.Emit(EEventName.SpringManorFunctionOpenNotify);
		if (SpringManorDefine.furnitureFunctionTypeList.Contains((ESpringFunctionType)functionId))
		{
			EventSystem.Instance.Emit(EEventName.FurnitureFunctionOpenNotify, functionId);
		}
	}

	private void OnTaskUpdateNotify(ConditionTask task)
	{
		SpringManorModel.Instance?.ActivityData.OnTaskUpdateNotify(task);
		UpdateRewardTrack();
		EventSystem.Instance.Emit(EEventName.SpringManorTaskUpdateNotify);
	}

	public void RequestTaskRewardReceive(int tabId, Action? finishCallback = null)
	{
		SpringFestivalTaskRewardRequest val = SpringFestivalTaskRewardRequest.Create();
		val.ActivityId = SpringManorModel.Instance.ActivityData.Id;
		List<int> canClaimedTaskIdList = SpringManorModel.Instance.ActivityData.GetTabCanClaimableTaskId(tabId);
		val.TaskIds.AddRange((IEnumerable<int>)canClaimedTaskIdList);
		Net.Instance.Call((ERequestMessageId)27247, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			SpringFestivalTaskRewardResponse val2 = (SpringFestivalTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)19632);
				}
				else
				{
					SpringManorModel.Instance?.ActivityData.OnRewardTaskClaimed(canClaimedTaskIdList);
					finishCallback?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestScoreRewardReceive(Action? finishCallback = null)
	{
		SpringFestivalScoreRewardRequest val = SpringFestivalScoreRewardRequest.Create();
		val.ActivityId = SpringManorModel.Instance.ActivityData.Id;
		List<int> canClaimedScoreIdList = SpringManorModel.Instance.ActivityData.GetCanClaimedScoreRewardList();
		val.ScoreIds.AddRange((IEnumerable<int>)canClaimedScoreIdList);
		Net.Instance.Call((ERequestMessageId)17619, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			SpringFestivalScoreRewardResponse val2 = (SpringFestivalScoreRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)20918);
				}
				else
				{
					SpringManorModel.Instance?.ActivityData.OnScoreRewardClaimed(canClaimedScoreIdList);
					finishCallback?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestAtmosphereRewardReceive(Action? finishCallback = null)
	{
		SpringFestivalAtmosphereRewardRequest val = SpringFestivalAtmosphereRewardRequest.Create();
		val.ActivityId = SpringManorModel.Instance.ActivityData.Id;
		List<int> levelIdList = SpringManorModel.Instance.GetCanClaimedLevelIdList();
		val.LevelIds.AddRange((IEnumerable<int>)levelIdList);
		Net.Instance.Call((ERequestMessageId)24192, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			SpringFestivalAtmosphereRewardResponse val2 = (SpringFestivalAtmosphereRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)17452);
				}
				else
				{
					SpringManorModel.Instance?.ActivityData.OnAtmosphereLevelRewardUpdateNotify(levelIdList);
					finishCallback?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestTrackQuest(int questId, bool isTrack)
	{
		if (SpringManorModel.Instance.IsMainQuest(questId))
		{
			QuestNewController.Instance.RequestTrackQuest(questId, isTrack, ERequestTrackOperate.Auto);
		}
		else if (isTrack)
		{
			TrackSubQuest(questId);
		}
		else
		{
			StopTrackSubQuest(questId);
		}
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorActivityOpenView);
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)state == 3 || (int)state == 4)
		{
			StopTrackSubQuest(questId);
		}
	}

	private void OnWorldDone()
	{
		if (SpringManorModel.Instance.CheckInInstance())
		{
			SetLimitTag(enable: true);
		}
	}

	public void LeaveInstanceDungeonRequest()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SetLimitTag(enable: false);
		ClearCustomTrack();
		InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
	}

	private void SetLimitTag(bool enable)
	{
		SetPlayerTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.快速攀爬禁止"], enable);
		SetPlayerTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.滑翔禁止"], enable);
		SetPlayerTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止上墙"], enable);
		SetPlayerTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用探索工具轮盘"], enable);
	}

	private void SetPlayerTag(int tagId, bool enable)
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (!FormationDataController.Instance.IsPlayerExist(playerId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PlayerId", playerId);
			buffer[1] = ("TagName", GameplayTagUtils.GetNameByTagId(tagId));
			instance.Error((ELogModule)119, (ELogAuthor)91, "找不到当前玩家", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (enable)
		{
			if (!FormationDataController.Instance.HasPlayerTag(playerId, tagId, checkInTagContainer: true))
			{
				FormationDataController.Instance.AddPlayerTag(playerId, tagId);
			}
		}
		else if (FormationDataController.Instance.HasPlayerTag(playerId, tagId, checkInTagContainer: true))
		{
			FormationDataController.Instance.RemovePlayerTag(playerId, tagId);
		}
	}

	public void EnterBigWorldInstRequestAndUnTrackQuest()
	{
		Quest curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
		if (curTrackedQuest != null && !SpringManorModel.Instance.IsMainQuest(curTrackedQuest.Id))
		{
			QuestNewController.Instance.RequestTrackQuest(curTrackedQuest.Id, bTrack: false, ERequestTrackOperate.Auto, ESetTrackReason.None, EnterBigWorldInstRequest);
		}
		else
		{
			EnterBigWorldInstRequest();
		}
	}

	public void EnterBigWorldInstRequest()
	{
		EnterBigWorldInstRequest val = EnterBigWorldInstRequest.Create();
		EnterBigWorldInstContext val2 = EnterBigWorldInstContext.Create();
		val2.SpringFestivalCtx = SpringFestivalCtx.Create();
		val2.SpringFestivalCtx.ActivityId = SpringManorModel.Instance.ActivityData.Id;
		val.EnterBigWorldInstContext = val2;
		Net.Instance.Call((ERequestMessageId)17063, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			EnterBigWorldInstResponse val3 = (EnterBigWorldInstResponse)msg;
			if (val3 != null && (int)val3.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)15876);
			}
		}), 0);
	}

	public void SpringManorInputHandler(string actionName)
	{
		SpringManorData springManorData = SpringManorModel.Instance?.ActivityData;
		if (springManorData == null)
		{
			return;
		}
		switch (actionName)
		{
		case "切换角色1":
			if (springManorData.IsFunctionUnlocked(ESpringFunctionType.Gameplay))
			{
				UiManager.Instance.OpenView(EUiViewName.SpringManorGameplayEntryView);
			}
			break;
		case "切换角色2":
			if (springManorData.IsFunctionUnlocked(ESpringFunctionType.DIY))
			{
				FurnitureController.Instance.OpenFurnitureAreaSelectView();
			}
			break;
		case "切换角色3":
			UiManager.Instance.OpenView(EUiViewName.SpringManorRewardView);
			break;
		}
	}

	private void OnBookItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		BookItemUpdateNotify val = (BookItemUpdateNotify)msg;
		if (val == null)
		{
			return;
		}
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		int num = 0;
		foreach (BookItemInfo bookItem in val.BookItems)
		{
			int bookItemId = bookItem.BookItemId;
			EBrochureState bookItemStateById = activityData.GetBookItemStateById(bookItemId);
			activityData?.SetBookItemDataById(bookItemId, bookItem);
			if (bookItemStateById == EBrochureState.Lock && (int)bookItem.BookItemState == 1)
			{
				num = bookItemId;
			}
		}
		if (num > 0)
		{
			OpenPropView(val.ActivityId, val.BrochureId, num);
		}
		EventSystem.Instance.Emit(EEventName.OnBrochureBookItemStateUpdate);
	}

	private void OpenPropView(int activityId, int brochureId, int configId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureById(brochureId);
		if (!val.HasValue)
		{
			return;
		}
		Brochure value = val.Value;
		if (!IsUnlockBrochureType((EBrochureType)value.Type))
		{
			return;
		}
		value = val.Value;
		switch ((EBrochureType)value.Type)
		{
		case EBrochureType.Character:
		case EBrochureType.EasterEggBook:
			if (!UiManager.Instance.IsViewOpen(EUiViewName.SpringManorAlbumPropView))
			{
				LatestUnlockBookItemId = configId;
				LatestUnlockBrochureId = brochureId;
				SpringManorAlbumPropViewOpenParam param2 = new SpringManorAlbumPropViewOpenParam
				{
					ActivityId = activityId,
					ConfigId = configId,
					BrochureId = brochureId
				};
				UiManager.Instance.OpenView(EUiViewName.SpringManorAlbumPropView, param2);
			}
			break;
		case EBrochureType.Brochure:
			if (!UiManager.Instance.IsViewOpen(EUiViewName.SpringManorBrochureCompletedView))
			{
				SpringManorBrochureCompletedViewOpenParam param = new SpringManorBrochureCompletedViewOpenParam
				{
					ConfigId = configId
				};
				UiManager.Instance.OpenView(EUiViewName.SpringManorBrochureCompletedView, param);
			}
			break;
		}
	}

	private bool IsUnlockBrochureType(EBrochureType type)
	{
		switch (type)
		{
		case EBrochureType.Character:
		case EBrochureType.EasterEggBook:
			return SpringManorModel.Instance.ActivityData.IsFunctionUnlocked(ESpringFunctionType.Draw);
		case EBrochureType.Brochure:
			return SpringManorModel.Instance.ActivityData.IsFunctionUnlocked(ESpringFunctionType.Publicity);
		default:
			return false;
		}
	}

	public void RequestBrochureReward(int activityId, EBrochureType brochureType, int bookItemId, bool isAllReward = false)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureByActivityAndType(activityId, brochureType);
		if (!val.HasValue)
		{
			return;
		}
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		BrochureRewardRequest val2 = BrochureRewardRequest.Create();
		val2.ActivityId = activityId;
		Brochure value = val.Value;
		val2.BrochureId = value.Id;
		List<int> bookItemIds = new List<int>();
		if (isAllReward)
		{
			int num = 0;
			while (true)
			{
				int num2 = num;
				value = val.Value;
				if (num2 < value.BookItemIdsLength)
				{
					value = val.Value;
					int num3 = value.BookItemIds(num);
					BookItemInfo val3 = activityData?.GetBookItemDataById(num3);
					if (val3 != null && (int)val3.BookItemState == 1)
					{
						bookItemIds.Add(num3);
					}
					num++;
					continue;
				}
				break;
			}
		}
		else
		{
			bookItemIds.Add(bookItemId);
		}
		val2.BookItems.AddRange((IEnumerable<int>)bookItemIds);
		Net.Instance.Call((ERequestMessageId)20771, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			BrochureRewardResponse val4 = (BrochureRewardResponse)msg;
			if (val4 != null)
			{
				if ((int)val4.ErrCode == 0)
				{
					foreach (int item in bookItemIds)
					{
						activityData?.SetTargetBookItemState(item, (BookItemState)2);
						if (Instance.LatestUnlockBookItemId == item)
						{
							Instance.LatestUnlockBookItemId = 0;
							Instance.LatestUnlockBrochureId = 0;
						}
					}
					EventSystem.Instance.Emit(EEventName.OnBrochureBookItemStateUpdate);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrCode, (EResponseMessageId)18649);
				}
			}
		}), 0);
	}

	public void ClearCustomTrack()
	{
		StopTrackRewardTask();
		StopTrackSkipEntry();
		StopCurrentTrackSubQuest();
		if (TrackCheckTimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TrackCheckTimerHandle);
		}
	}

	public void TryStartTrackCheckTimer()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		if (TrackCheckTimerHandle != null)
		{
			return;
		}
		SpringManorModel model = SpringManorModel.Instance;
		if (!model.HasAnyCanAutoEndTrack())
		{
			return;
		}
		TrackCheckTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			if (!model.HasAnyCanAutoEndTrack())
			{
				if (TrackCheckTimerHandle != null)
				{
					TimerSystem.GameplayTimeInstance.Remove(TrackCheckTimerHandle);
				}
				TrackCheckTimerHandle = null;
			}
			else
			{
				Vector currentTrackRewardPosition = model.GetCurrentTrackRewardPosition();
				if (currentTrackRewardPosition != null && model.CheckPositionIsInAutoEndRange(currentTrackRewardPosition))
				{
					StopTrackRewardTask();
				}
				Vector currentTrackGetWayPosition = model.GetCurrentTrackGetWayPosition();
				if (currentTrackGetWayPosition != null && model.CheckPositionIsInAutoEndRange(currentTrackGetWayPosition))
				{
					StopTrackSkipEntry();
				}
			}
		}), 500f, 1f, (Stat)null, (string)null, true);
	}

	public void ExecuteSkipEntry(int skipEntryId, Action? onTrackPositionCallback = null)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SpringManorConfig.Instance?.GetSkipEntryConfigById(skipEntryId);
		if (!val.HasValue)
		{
			return;
		}
		SpringFestivalSkipEntry value = val.Value;
		if (value.JumpId > 0)
		{
			value = val.Value;
			SkipTaskManager.RunByConfigId(value.JumpId);
			return;
		}
		value = val.Value;
		if (!value.IsTeleport)
		{
			Instance?.TrackSkipEntry(skipEntryId);
			onTrackPositionCallback?.Invoke();
			return;
		}
		value = val.Value;
		double num = value.TrackPosition(0);
		value = val.Value;
		double num2 = value.TrackPosition(1);
		value = val.Value;
		Vector val2 = Vector.Create(num, num2, (double)value.TrackPosition(2));
		value = val.Value;
		float num3 = value.TrackPosition(3);
		value = val.Value;
		float num4 = value.TrackPosition(4);
		value = val.Value;
		Rotator val3 = Rotator.Create(num3, num4, (float)value.TrackPosition(5));
		TeleportController.Instance.TeleportPlayer(new ITeleportContextParam
		{
			ClientReason = "SpringManorSkipEntry",
			TargetPosition = val2.ToUeVector(false),
			TargetRotation = (IRotator?)(object)val3.ToUeRotator(),
			TeleportMode = ETeleportMode.NoLoading
		});
		onTrackPositionCallback?.Invoke();
	}

	public void TrackSkipEntry(int skipEntryId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		SpringManorModel instance = SpringManorModel.Instance;
		int currentTrackGetWayId = instance.GetCurrentTrackGetWayId();
		if (currentTrackGetWayId == skipEntryId)
		{
			return;
		}
		Nullable skipEntryConfigById = SpringManorConfig.Instance.GetSkipEntryConfigById(skipEntryId);
		if (!skipEntryConfigById.HasValue)
		{
			return;
		}
		SpringFestivalSkipEntry value = skipEntryConfigById.Value;
		if (value.TrackPositionLength >= 3)
		{
			if (currentTrackGetWayId > 0)
			{
				StopTrackSkipEntry();
			}
			value = skipEntryConfigById.Value;
			double num = value.TrackPosition(0);
			value = skipEntryConfigById.Value;
			double num2 = value.TrackPosition(1);
			value = skipEntryConfigById.Value;
			Vector val = Vector.Create(num, num2, (double)value.TrackPosition(2));
			TrackController instance2 = TrackController.Instance;
			TrackData trackData = new TrackData
			{
				TrackSource = ETrackSource.None,
				Id = skipEntryId,
				TrackTarget = val
			};
			value = skipEntryConfigById.Value;
			trackData.IconPath = value.TrackIconPath;
			instance2.StartTrack(trackData);
			instance.SetCurrentTrackGetWayId(skipEntryId, val);
			TryStartTrackCheckTimer();
		}
	}

	public void StopTrackSkipEntry()
	{
		SpringManorModel instance = SpringManorModel.Instance;
		int currentTrackGetWayId = instance.GetCurrentTrackGetWayId();
		if (currentTrackGetWayId != 0)
		{
			instance.ClearCurrentTrackGetWayId();
			TrackController.Instance.EndTrack(ETrackSource.None, currentTrackGetWayId);
		}
	}

	public void TrackRewardTask(int rewardTaskId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		SpringManorModel instance = SpringManorModel.Instance;
		int currentTrackRewardId = instance.GetCurrentTrackRewardId();
		if (currentTrackRewardId == rewardTaskId)
		{
			return;
		}
		Nullable rewardTaskConfigById = SpringManorConfig.Instance.GetRewardTaskConfigById(rewardTaskId);
		if (!rewardTaskConfigById.HasValue)
		{
			return;
		}
		SpringFestivalReward value = rewardTaskConfigById.Value;
		if (value.SkipType == 2)
		{
			if (currentTrackRewardId > 0)
			{
				StopTrackRewardTask();
			}
			value = rewardTaskConfigById.Value;
			double num = float.Parse(value.SkipParam(0));
			value = rewardTaskConfigById.Value;
			double num2 = float.Parse(value.SkipParam(1));
			value = rewardTaskConfigById.Value;
			Vector val = Vector.Create(num, num2, (double)float.Parse(value.SkipParam(2)));
			SpringFestival activityConfig = instance.GetActivityConfig();
			TrackController.Instance.StartTrack(new TrackData
			{
				TrackSource = ETrackSource.None,
				Id = rewardTaskId,
				TrackTarget = val,
				IconPath = activityConfig.TrackRewardIconPath
			});
			instance.SetCurrentTrackRewardId(rewardTaskId, val);
			TryStartTrackCheckTimer();
		}
	}

	public void StopTrackRewardTask()
	{
		SpringManorModel instance = SpringManorModel.Instance;
		int currentTrackRewardId = instance.GetCurrentTrackRewardId();
		if (currentTrackRewardId != 0)
		{
			instance.ClearCurrentTrackRewardId();
			TrackController.Instance.EndTrack(ETrackSource.None, currentTrackRewardId);
		}
	}

	public void UpdateRewardTrack()
	{
		SpringManorModel instance = SpringManorModel.Instance;
		int currentTrackRewardId = instance.GetCurrentTrackRewardId();
		if (currentTrackRewardId > 0 && instance.ActivityData?.GetRewardTaskData(currentTrackRewardId)?.Status != EActivityTaskState.Active)
		{
			StopTrackRewardTask();
		}
	}

	public void TrackSubQuest(int questId)
	{
		SpringManorModel instance = SpringManorModel.Instance;
		int trackingSubQuestId = instance.GetTrackingSubQuestId();
		if (trackingSubQuestId != questId && QuestNewModel.Instance.GetQuest(questId) != null)
		{
			if (instance.CheckTrackingSubQuest())
			{
				StopTrackSubQuest(trackingSubQuestId);
			}
			StartShowTrackText(questId);
			StartShowSubQuestTrackIcon(questId);
			instance.SetTrackingSubQuestId(questId);
		}
	}

	public void StopCurrentTrackSubQuest()
	{
		int trackingSubQuestId = SpringManorModel.Instance.GetTrackingSubQuestId();
		StopTrackSubQuest(trackingSubQuestId);
	}

	public void StopTrackSubQuest(int questId)
	{
		SpringManorModel instance = SpringManorModel.Instance;
		if (instance.IsTrackingSubQuest(questId))
		{
			EndShowSubQuestTrackIcon();
			EndShowTrackText();
			instance.ClearTrackingSubQuest();
		}
	}

	private void StartShowSubQuestTrackIcon(int questId)
	{
		SpringManorModel instance = SpringManorModel.Instance;
		if (instance.CheckTrackingSubQuest())
		{
			EndShowSubQuestTrackIcon();
		}
		Vector questTrackPosition = instance.GetQuestTrackPosition(questId);
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		string questTypeMark = QuestNewConfig.Instance.GetQuestTypeMark(quest.QuestMarkId);
		TrackController.Instance.StartTrack(new TrackData
		{
			TrackSource = ETrackSource.Quest,
			Id = questId,
			TrackTarget = questTrackPosition,
			IconPath = questTypeMark
		});
	}

	private void EndShowSubQuestTrackIcon()
	{
		SpringManorModel instance = SpringManorModel.Instance;
		if (instance.CheckTrackingSubQuest())
		{
			TrackController.Instance.EndTrack(ETrackSource.Quest, instance.GetTrackingSubQuestId());
		}
	}

	private void StartShowTrackText(int questId)
	{
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		if (quest != null && quest.HasBehaviorTree())
		{
			BehaviorTreeViewShowData behaviorTreeViewShowData = quest.Tree?.GetBlackBoard()?.CreateShowData(bTrackText: false);
			if (behaviorTreeViewShowData != null)
			{
				EventSystem.Instance.Emit(EEventName.GeneralLogicTreeStartShowTrackText, behaviorTreeViewShowData, ETreeTextExpressReason.None, p3: false);
			}
		}
	}

	private void EndShowTrackText()
	{
		int trackingSubQuestId = SpringManorModel.Instance.GetTrackingSubQuestId();
		Quest quest = QuestNewModel.Instance.GetQuest(trackingSubQuestId);
		if (quest != null && quest.HasBehaviorTree())
		{
			EventSystem.Instance.Emit(EEventName.GeneralLogicTreeEndShowTrackText, quest.TreeId.Value, ETreeTextExpressReason.None, p3: false);
		}
	}

	[AsyncStateMachine(typeof(_003CChangeRoleRequest_003Ed__51))]
	public UniTask ChangeRoleRequest(int targetRoleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeRoleRequest_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.targetRoleId = targetRoleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeRoleRequest_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static SpringManorController GetOrCreateInstance()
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
		_Instance = new SpringManorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SpringManorController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
