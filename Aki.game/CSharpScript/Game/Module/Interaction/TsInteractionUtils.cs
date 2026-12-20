using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Interaction.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class TsInteractionUtils : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenInteractHintView_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				if (IsInteractHintViewOpened())
				{
					UpdateInteractHintView();
					result = true;
				}
				else if (UiManager.Instance.IsViewOpen(EUiViewName.InteractionHintView) || UiManager.Instance.IsViewCreating(EUiViewName.InteractionHintView))
				{
					result = true;
				}
				else
				{
					if (!WaitOpenViewName.HasValue)
					{
						IsOpenedInteractionHintView = true;
						val = UiManager.Instance.OpenViewAsync(EUiViewName.InteractionHintView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenInteractHintView_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00e6;
					}
					if (UiManager.Instance.IsViewShow(WaitOpenViewName.Value))
					{
						ClearWaitView();
					}
					result = false;
				}
				goto end_IL_0007;
				IL_00e6:
				IsOpenedInteractionHintView = val.GetResult().HasValue;
				result = IsOpenedInteractionHintView;
				end_IL_0007:;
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

	private static EUiViewName? CurrentOpenViewName;

	private static bool LockInteractionRequest;

	private static bool IsOpenedInteractionHintView;

	public static EUiViewName? WaitOpenViewName;

	public static bool IsWaitForInteractOpenViewDone;

	public static bool IsInteractWaitOpenViewName => WaitOpenViewName.HasValue;

	static TsInteractionUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static SInteractionConfig? GetInteractionConfig(string inRow)
	{
		return DataTableUtil.GetDataTableRowFromName<SInteractionConfig>(EDataTable.InteractionConfigs, inRow);
	}

	public static void HandleInteractionOptionFromVision(CommonInteractOption option, PawnInteractController controller, int visionId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (option.OptionType != EOptionType.Normal)
		{
			return;
		}
		IInteractType type = ((IInteractOption)option).Type;
		IInteractActions val = (IInteractActions)(object)((type is IInteractActions) ? type : null);
		if (val == null || val.Actions == null || val.Actions.Count != 1 || EActionExtensions.ToEnumString(val.Actions[0].Name) != "Collect")
		{
			return;
		}
		CreatureDataComponent component = EntitySystem.Instance.GetComponent<CreatureDataComponent>(visionId);
		if (component != null)
		{
			controller.HandleInteractRequest();
			int optionIndex = option.InstanceId - 1;
			LevelGeneralNetworks.RequestEntityInteractOption(controller.CreatureData.GetCreatureDataId(), optionIndex, (EntityInteractResponse? response, CallbackStatus? _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				controller?.HandleInteractResponse(response.ErrorCode, response.Interacting);
			}, component.GetCreatureDataId());
		}
	}

	public static void HandleInteractionOptionNew(CommonInteractOption option, PawnInteractController controller)
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Invalid comparison between Unknown and I4
		if (LockInteractionRequest)
		{
			if (controller.OnInteractActionEnd != null)
			{
				controller.OnInteractActionEnd();
			}
			return;
		}
		EventSystem.Instance.Emit(EEventName.DynamicInteractServerResponse, ((IInteractOption)option).Guid);
		if (option.OptionType != EOptionType.Custom)
		{
			CharacterActorComponent? characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
			if (characterActorComponent != null)
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				if (entity != null)
				{
					entity.GetComponent<CharacterMovementSyncComponent>()?.CollectSampleAndSend(immediately: true);
				}
			}
		}
		switch (option.DelayRemove ? EOptionType.Custom : option.OptionType)
		{
		case EOptionType.Normal:
		{
			LockInteractionRequest = true;
			controller.HandleInteractRequest();
			int optionIndex = option.InstanceId - 1;
			LevelGeneralNetworks.RequestEntityInteractOption(controller.CreatureData.GetCreatureDataId(), optionIndex, (EntityInteractResponse? response, CallbackStatus? _) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				LockInteractionRequest = false;
				controller?.HandleInteractResponse(response.ErrorCode, response.Interacting);
			});
			break;
		}
		case EOptionType.Dynamic:
			LockInteractionRequest = true;
			controller.HandleInteractRequest();
			LevelGeneralNetworks.RequestEntityDynamicInteractOption(controller.CreatureData.GetCreatureDataId(), ((IInteractOption)option).Guid, (EntityDynamicInteractResponse? response, CallbackStatus? _) =>
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				LockInteractionRequest = false;
				controller?.HandleInteractResponse(response.ErrorCode, response.Interacting);
				if (option != null)
				{
					EventSystem.Instance.Emit(EEventName.DynamicInteractServerResponse, ((IInteractOption)option).Guid);
				}
			});
			break;
		case EOptionType.Random:
			LockInteractionRequest = true;
			controller.HandleInteractRequest();
			LevelGeneralNetworks.RequestEntityRandomInteractOption(controller.CreatureData.GetCreatureDataId(), option.RandomOptionIndex.Value, (EntityRandomInteractResponse? response, CallbackStatus? _) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				LockInteractionRequest = false;
				controller?.HandleInteractResponse(response.ErrorCode, response.Interacting);
			});
			break;
		case EOptionType.Custom:
			if ((int)((IInteractOption)option).Type.Type == 0)
			{
				IInteractType type = ((IInteractOption)option).Type;
				IInteractFlow val = (IInteractFlow)(object)((type is IInteractFlow) ? type : null);
				EntityContext context = EntityContext.Create(controller.EntityId.GetValueOrDefault());
				if (val != null)
				{
					FlowController.Instance.StartFlow(val.Flow.FlowListName, val.Flow.FlowId, val.Flow.StateId, context, 0L);
				}
				if (controller?.OnInteractActionEnd != null)
				{
					controller.OnInteractActionEnd();
				}
			}
			else
			{
				if ((int)((IInteractOption)option).Type.Type != 1)
				{
					break;
				}
				controller.HandleInteractClientAction();
				GeneralContext context2 = option.Context;
				context2 = ((context2 != null) ? GeneralContext.Copy(context2) : EntityContext.Create(controller.EntityId.GetValueOrDefault()));
				LevelGeneralController instance = LevelGeneralController.Instance;
				IInteractType type2 = ((IInteractOption)option).Type;
				instance.ExecuteActionsNew(((IInteractActions)((type2 is IInteractActions) ? type2 : null)).Actions, context2, (ELevelEventState result) =>
				{
					if (controller?.OnInteractActionEnd != null)
					{
						controller.OnInteractActionEnd();
					}
					controller?.FinishInteractClientAction();
				});
			}
			break;
		default:
			Log.Instance.Error((ELogModule)133, (ELogAuthor)19, "未定义的交互选项类型", new ReadOnlySpan<(string, object)>(("optionType", (object)option.OptionType)));
			break;
		}
	}

	public static bool IsInteractHintViewOpened()
	{
		return IsOpenedInteractionHintView;
	}

	[AsyncStateMachine(typeof(_003COpenInteractHintView_003Ed__12))]
	public static UniTask<bool> OpenInteractHintView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenInteractHintView_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenInteractHintView_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CloseInteractHintView(string reason = "Unknown")
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (IsInteractHintViewOpened() && !UiManager.Instance.IsViewDestroying(EUiViewName.InteractionHintView))
		{
			if (reason != "Unknown")
			{
				Log.Instance.Info((ELogModule)133, (ELogAuthor)94, "[InteractionDebug]尝试关闭交互界面", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
			}
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(UiManager.Instance.CloseViewAsync(EUiViewName.InteractionHintView), (Action<bool>)((bool _) =>
			{
				IsOpenedInteractionHintView = false;
			})));
		}
	}

	public static void RegisterWaitOpenViewName(EUiViewName waitOpenViewName)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		if (WaitOpenViewName == waitOpenViewName)
		{
			return;
		}
		UiViewInfo? uiViewInfo = UiConfig.Instance.TryGetViewInfo(waitOpenViewName);
		if (uiViewInfo == null || uiViewInfo.Type != ELayerType.Normal)
		{
			return;
		}
		if (!WaitOpenViewName.HasValue)
		{
			EventSystem.Instance.Add<EUiViewName, UiViewBase>(EEventName.OnViewDone, OnOpenWaitViewDone);
		}
		WaitOpenViewName = waitOpenViewName;
		InputDistributeController.Instance.RefreshInputTag();
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (WaitOpenViewName == waitOpenViewName)
			{
				Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "等待界面打开超时", default(ReadOnlySpan<(string, object)>));
				ClearWaitView();
			}
		}), 10000f, (Stat)null, (string)null, true, 1f);
	}

	private static void OnOpenWaitViewDone(EUiViewName viewName, UiViewBase? view)
	{
		EUiViewName? waitOpenViewName = WaitOpenViewName;
		if (!(viewName != waitOpenViewName))
		{
			ClearWaitView();
		}
	}

	public static void Init()
	{
		EventSystem.Instance.Add(EEventName.OnStartLoadingState, (Action)OnOpenLoading);
		LockInteractionRequest = false;
	}

	public static void Clear()
	{
		EventSystem.Instance.Remove(EEventName.OnStartLoadingState, (Action)OnOpenLoading);
		ClearCurrentOpenViewName();
	}

	public static void RegisterOpenViewName(EUiViewName viewName)
	{
		if (!CurrentOpenViewName.HasValue)
		{
			EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		}
		CurrentOpenViewName = viewName;
	}

	public static void ClearCurrentOpenViewName()
	{
		if (CurrentOpenViewName.HasValue)
		{
			CurrentOpenViewName = null;
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		}
	}

	public static EUiViewName? GetCurrentOpenViewName()
	{
		return CurrentOpenViewName;
	}

	private static void OnCloseView(EUiViewName viewName, int viewId)
	{
		EUiViewName? currentOpenViewName = CurrentOpenViewName;
		if (!(viewName != currentOpenViewName))
		{
			CurrentOpenViewName = null;
			InputDistributeController.Instance.RefreshInputTag();
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		}
	}

	private static void OnOpenLoading()
	{
		if (WaitOpenViewName.HasValue)
		{
			OnOpenWaitViewDone(WaitOpenViewName.Value, null);
		}
		if (CurrentOpenViewName.HasValue)
		{
			OnCloseView(CurrentOpenViewName.Value, 0);
		}
	}

	public static bool IsInteractionOpenView()
	{
		return CurrentOpenViewName.HasValue;
	}

	private static void ClearWaitView()
	{
		WaitOpenViewName = null;
		InputDistributeController.Instance.RefreshInputTag();
		EventSystem.Instance.Remove(EEventName.OnViewDone, (Delegate)new Action<EUiViewName, UiViewBase>(OnOpenWaitViewDone));
	}

	public static void UpdateInteractHintView()
	{
		if (!LockInteractionRequest)
		{
			EventSystem.Instance.Emit(EEventName.InteractionViewUpdate);
		}
	}

	public static void HandleEntityInteractByServerNotify(ActionNotify notify, long creatureDataId, int optionIndex)
	{
		WaitEntityTask.Create("TsInteractionUtils.HandleEntityInteractByServerNotify", creatureDataId, (bool? result) =>
		{
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Invalid comparison between Unknown and I4
			if (!result.HasValue || !result.Value)
			{
				Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[基础交互选项继续执行]等待实体超时", default(ReadOnlySpan<(string, object)>));
				LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "等待实体失败，等待实体结果：" + (result?.ToString() ?? "超时"));
			}
			else
			{
				EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
				if (entity == null)
				{
					Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[基础交互选项继续执行]查找不到对应实体", default(ReadOnlySpan<(string, object)>));
					LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "实体不存在");
				}
				else
				{
					PawnInteractNewComponent component = ((Entity)entity.Entity).GetComponent<PawnInteractNewComponent>();
					if (component == null)
					{
						Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[基础交互选项继续执行]实体交互组件为空", default(ReadOnlySpan<(string, object)>));
						LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "交互组件不存在");
					}
					else
					{
						PawnInteractController interactController = component.GetInteractController();
						if (interactController == null)
						{
							Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[基础交互选项继续执行]实体交互控制器为空", default(ReadOnlySpan<(string, object)>));
							LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "交互控制器不存在");
						}
						else
						{
							CommonInteractOption optionByIndex = interactController.GetOptionByIndex(optionIndex);
							if (optionByIndex == null)
							{
								Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[基础交互选项继续执行]实体当前交互选项为空", default(ReadOnlySpan<(string, object)>));
								LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "交互选项不存在");
							}
							else if ((int)((IInteractOption)optionByIndex).Type.Type != 1)
							{
								Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[基础交互选项继续执行]实体当前交互不是行为", default(ReadOnlySpan<(string, object)>));
								LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "交互选项不是行为");
							}
							else
							{
								IInteractType type = ((IInteractOption)optionByIndex).Type;
								IInteractActions val = (IInteractActions)(object)((type is IInteractActions) ? type : null);
								GeneralContext context = optionByIndex.Context;
								context = ((context != null) ? GeneralContext.Copy(context) : EntityContext.Create(interactController.EntityId.GetValueOrDefault()));
								if (context is EntityContext)
								{
									InteractionModel instance = InteractionModel.Instance;
									int? entityId = ((EntityContext)context).EntityId;
									CreatureModel.Instance?.GetCreatureDataId(entityId.Value);
									instance.SetInteractTarget(entityId);
									instance.SetInterctCreatureDataId(creatureDataId);
								}
								LevelGeneralController.Instance.ExecuteActionsByServerNotify(val.Actions, context, notify.PlayerId, notify.IncId, notify.StartIndex, notify.EndIndex, notify.NeedFinishReq);
							}
						}
					}
				}
			}
		}, 90000, checkExist: true, waitUntil: true);
	}

	public static void HandleEntityDynamicInteractByServerNotify(ActionNotify notify, string guid)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		GeneralContext generalContext = LevelGeneralContextUtil.CreateByServerContext((notify != null) ? notify.GameCtx : null);
		if (generalContext == null)
		{
			Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[动态交互选项继续执行]上下文缺失", default(ReadOnlySpan<(string, object)>));
			LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "动态交互上下文缺失");
			return;
		}
		InteractionModel instance = InteractionModel.Instance;
		IInteractOption dynamicConfig = instance.GetDynamicConfig(guid);
		if (dynamicConfig == null)
		{
			Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[动态交互选项继续执行]动态交互选项为空", default(ReadOnlySpan<(string, object)>));
			LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "动态交互选项不存在 Guid：" + guid);
			return;
		}
		if ((int)dynamicConfig.Type.Type != 1)
		{
			Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "[动态交互选项继续执行]动态交互选项不是行为", default(ReadOnlySpan<(string, object)>));
			LevelGeneralController.Instance.HandleServerActionUnavailable(notify, "动态交互选项不是行为 Guid：" + guid);
			return;
		}
		if (generalContext is EntityContext)
		{
			int? entityId = ((EntityContext)generalContext).EntityId;
			long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId.Value);
			instance.SetInteractTarget(entityId);
			instance.SetInterctCreatureDataId(creatureDataId);
		}
		LevelGeneralController instance2 = LevelGeneralController.Instance;
		IInteractType type = dynamicConfig.Type;
		instance2.ExecuteActionsByServerNotify(((IInteractActions)((type is IInteractActions) ? type : null)).Actions, generalContext, notify.PlayerId, notify.IncId, notify.StartIndex, notify.EndIndex, notify.NeedFinishReq);
	}

	public static int HandleInteractionSecondConfirm(CommonInteractOption? option, PawnInteractController controller, Action<int, bool, CommonInteractOption> confirmCallback)
	{
		if (option == null)
		{
			Log.Instance.Error((ELogModule)133, (ELogAuthor)94, "[执行交互] 未提供交互选项信息", new ReadOnlySpan<(string, object)>(("EntityId", (object)controller.InteractEntity.EntityId)));
			return 0;
		}
		if (((IInteractOption)option).ConfirmBox != null)
		{
			int num = InteractConfirmController.Instance.HandleAction(option, confirmCallback);
			if (num == 0)
			{
				if (controller.OnInteractActionEnd != null)
				{
					controller.OnInteractActionEnd();
				}
				return 0;
			}
			return num;
		}
		HandleInteractionOptionNew(option, controller);
		return 0;
	}

	public static bool CheckTeleportInterceptByOption(int optionInstanceId, PawnInteractController controller)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Entity obj = controller.InteractEntity?.GetEntity();
		CreatureDataComponent creatureDataComponent = ((obj != null) ? obj.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null)
		{
			return false;
		}
		IReadOnlyList<TeleportIntercept> configList = ConfigTeleportInterceptByEntityConfigId.GetConfigList(creatureDataComponent.GetPbDataId(), true);
		if (configList == null || configList.Count == 0)
		{
			return false;
		}
		int num = optionInstanceId - 1;
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		foreach (TeleportIntercept item in configList)
		{
			TeleportIntercept current = item;
			if (num == current.OptionIndex && instanceId == current.CurInstConfigId)
			{
				Vector position = Vector.Create((double)current.GetTargetPositionBytes()[0], (double)current.GetTargetPositionBytes()[1], (double)current.GetTargetPositionBytes()[2]);
				var (flag, flag2) = ResourceManagerController.Instance.IsBlockResourceDownloaded(current.TargetMapConfigId, position);
				if (!flag)
				{
					int mapBlockFromPosition = ResourceManagerController.Instance.GetMapBlockFromPosition(current.TargetMapConfigId, position);
					SubPackageDownLoadModel.Instance.OpenSubPackageDownLoadConfirm("SubPackageDownLoad_CommonLock_Confirm", new List<int> { mapBlockFromPosition }, null, 0.0);
					return true;
				}
				if (flag2)
				{
					SubPackageDownLoadModel.Instance.OpenBlockNeedReLoginConfirm();
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckOptionLockType(int optionInstanceId, PawnInteractController controller, BaseTagComponent playerTagComponent)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		CommonInteractOption commonInteractOption = null;
		commonInteractOption = ((optionInstanceId <= -1) ? controller.GetInteractiveOption() : controller.GetOptionByInstanceId(optionInstanceId));
		if (commonInteractOption == null)
		{
			return false;
		}
		if (((IInteractOption)commonInteractOption).OptionLockTypeList != null && ((IInteractOption)commonInteractOption).OptionLockTypeList.Count > 0)
		{
			foreach (EOptionLockType optionLockType in ((IInteractOption)commonInteractOption).OptionLockTypeList)
			{
				if ((int)optionLockType == 0 && playerTagComponent != null && playerTagComponent.HasExactTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托骑乘状态"]))
				{
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew("InteractProhibitTips_Motor", (string)null);
					GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.FloatLinePrompt, null, null, new object[1] { localTextNew });
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckOptionUnlockType(int optionInstanceId, PawnInteractController controller, bool isInMech)
	{
		CommonInteractOption commonInteractOption = null;
		commonInteractOption = ((optionInstanceId <= -1) ? controller.GetInteractiveOption() : controller.GetOptionByInstanceId(optionInstanceId));
		if (commonInteractOption == null)
		{
			return false;
		}
		if (commonInteractOption.CustomOptionType == ECustomOptionType.BreakWeakness || commonInteractOption.CustomOptionType == ECustomOptionType.Execution)
		{
			return true;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			Log.Instance.Warn((ELogModule)133, (ELogAuthor)94, "[CheckOptionUnlockType]无法获取当前角色", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		BaseTagComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		if (component == null)
		{
			Log.Instance.Warn((ELogModule)133, (ELogAuthor)94, "[CheckOptionUnlockType]无法获取当前角色Tag组件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		bool flag = ((IInteractOption)commonInteractOption).OptionUnlockTypeList?.Contains((EOptionUnlockType)0) ?? false;
		bool flag2 = flag && (((IInteractOption)commonInteractOption).OptionUnlockTypeList?.Contains((EOptionUnlockType)1) ?? false);
		List<EOptionUnlockType> optionUnlockTypeList = ((IInteractOption)commonInteractOption).OptionUnlockTypeList;
		bool flag3 = (optionUnlockTypeList != null && optionUnlockTypeList.Contains((EOptionUnlockType)2)) || (((IInteractOption)commonInteractOption).OptionUnlockTypeList?.Contains((EOptionUnlockType)3) ?? false);
		bool flag4 = component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]) || component.HasTag(MechaWaterComponent.WaterTagId);
		bool flag5 = component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮"]);
		bool flag6 = component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行"]);
		bool isPlayerTurnAround = controller.IsPlayerTurnAround;
		bool flag7 = (isPlayerTurnAround & flag4) && !flag3;
		bool flag8 = isInMech && !flag;
		bool flag9 = (isInMech & flag & flag6) && !flag2;
		bool flag10 = !isInMech || (flag && ((!flag6) ? flag5 : flag2));
		if (!flag7 & flag10)
		{
			return true;
		}
		List<string> list = new List<string>(2);
		if (flag7)
		{
			list.Add("需要转身的水中状态未配置InWater或OnWaterSurfaceSwimming");
		}
		if (flag8)
		{
			list.Add("机甲状态未配置OnMecha");
		}
		else if (flag9)
		{
			list.Add("机甲喷射飞行状态未配置OnMechaJetFlight");
		}
		else if ((isInMech & flag) && !flag5 && !flag6)
		{
			list.Add("当前机甲状态不是悬浮或喷射飞行");
		}
		if (list.Count == 0)
		{
			list.Add("未知解锁条件");
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("OptionInstanceId", optionInstanceId);
		buffer[1] = ("BlockReason", string.Join("；", list));
		buffer[2] = ("IsInMech", isInMech);
		buffer[3] = ("IsInWater", flag4);
		buffer[4] = ("RequiresPlayerTurnAround", isPlayerTurnAround);
		buffer[5] = ("IsHover", flag5);
		buffer[6] = ("IsJetFlight", flag6);
		instance.Info((ELogModule)133, (ELogAuthor)94, "[CheckOptionUnlockType]选项解锁条件未满足，拦截交互", (ReadOnlySpan<(string, object)>)buffer);
		if (flag7)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Text_InstanceDungeonShieldViewCantOpen_Text", (string)null);
			GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.FloatLinePrompt, null, null, new object[1] { localTextNew });
		}
		else if (flag8)
		{
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew("NoMechaInteract", (string)null);
			GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.FloatLinePrompt, null, null, new object[1] { localTextNew2 });
		}
		else if (flag9)
		{
			string localTextNew3 = ConfigMultiTextLang.GetLocalTextNew("InteractProhibitTips_Motor", (string)null);
			GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.FloatLinePrompt, null, null, new object[1] { localTextNew3 });
		}
		return false;
	}

	public static bool IsScreenPositionInDetectShape(FVector2D screenPosition, int sizeX, int sizeY, IInteractScreenDetectShapeBase config)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		IInteractScreenDetectShapeCircle val = (IInteractScreenDetectShapeCircle)(object)((config is IInteractScreenDetectShapeCircle) ? config : null);
		if (val != null && (int)config.Type == 0)
		{
			float num = (float)Math.Min(sizeX, sizeY) / 2f * val.RadiusRatio;
			float num2 = screenPosition.X - (float)sizeX / 2f;
			float num3 = screenPosition.Y - (float)sizeY / 2f;
			return num2 * num2 + num3 * num3 <= num * num;
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CurrentOpenViewName = null;
		LockInteractionRequest = false;
		IsOpenedInteractionHintView = false;
		WaitOpenViewName = null;
		IsWaitForInteractOpenViewDone = false;
	}
}
