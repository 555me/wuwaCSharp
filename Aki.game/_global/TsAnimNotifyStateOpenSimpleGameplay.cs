using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter.AnimNotifyState;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateOpenSimpleGameplay.TsAnimNotifyStateOpenSimpleGameplay_C")]
public class TsAnimNotifyStateOpenSimpleGameplay : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCastResultSkill_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TsAnimNotifyStateOpenSimpleGameplay _003C_003E4__this;

		public USkeletalMeshComponent meshComp;

		public int skillId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TsAnimNotifyStateOpenSimpleGameplay tsAnimNotifyStateOpenSimpleGameplay = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0112;
					}
					CharacterActorComponent characterActorComponent = tsAnimNotifyStateOpenSimpleGameplay.GetState(meshComp)?.Owner?.CharacterActorComponent;
					if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || ((EntityComponent)characterActorComponent).Entity == null)
					{
						Log.Instance.Warn((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 触发ANS的Actor为空或已失效，无法释放结果技能", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						BaseSkillComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseSkillComponent>();
						if (component != null)
						{
							val = component.BeginSkillAsync(skillId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCastResultSkill_003Ed__36>(ref val, ref this);
								return;
							}
							goto IL_0112;
						}
						Log.Instance.Warn((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 无法获取BaseSkillComponent", default(ReadOnlySpan<(string, object)>));
					}
					goto end_IL_0011;
					IL_0112:
					if (val.GetResult())
					{
						Log.Instance.Info((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 释放结果技能", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
					}
					end_IL_0011:;
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("SkillId", skillId);
					buffer[1] = ("msg", ex.Message);
					instance.Warn((ELogModule)35, (ELogAuthor)104, "[...] 释放结果技能异常", (ReadOnlySpan<(string, object)>)buffer);
				}
				finally
				{
					if (num < 0)
					{
						tsAnimNotifyStateOpenSimpleGameplay.FinalizeGameplay(meshComp);
					}
				}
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

	private static readonly Dictionary<EANSGameplayType, ESimpleGameplayType> ansGameplayTypeMap;

	private static readonly Dictionary<EInputAction, string> inputActionMap;

	private readonly Dictionary<USkeletalMeshComponent, AnsInstanceState> StateMap = new Dictionary<USkeletalMeshComponent, AnsInstanceState>();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateOpenSimpleGameplay.TsAnimNotifyStateOpenSimpleGameplay_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_InteractInfos;

	private TArray<SAnimNotifyInteractInfo>? _InteractInfos;

	private static int __PropertyOffset_GameplayType;

	private static int __PropertyOffset_SkillInfos;

	private TArray<SGameplayResultSkillInfo>? _SkillInfos;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SAnimNotifyInteractInfo> InteractInfos
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InteractInfos ?? (_InteractInfos = new TArray<SAnimNotifyInteractInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_InteractInfos, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SAnimNotifyInteractInfo>(InteractInfos, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EANSGameplayType GameplayType
	{
		get
		{
			return *(EANSGameplayType*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayType);
		}
		set
		{
			*(EANSGameplayType*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SGameplayResultSkillInfo> SkillInfos
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillInfos ?? (_SkillInfos = new TArray<SGameplayResultSkillInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillInfos, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SGameplayResultSkillInfo>(SkillInfos, value);
		}
	}

	static TsAnimNotifyStateOpenSimpleGameplay()
	{
		ansGameplayTypeMap = new Dictionary<EANSGameplayType, ESimpleGameplayType> { 
		{
			EANSGameplayType.魔偶骇入,
			(ESimpleGameplayType)19
		} };
		inputActionMap = new Dictionary<EInputAction, string> { 
		{
			EInputAction.通用交互,
			"通用交互"
		} };
	}

	private AnsInstanceState? GetState(USkeletalMeshComponent meshComp)
	{
		StateMap.TryGetValue(meshComp, out AnsInstanceState value);
		return value;
	}

	private void DeleteState(USkeletalMeshComponent meshComp)
	{
		StateMap.Remove(meshComp);
	}

	private AnsInstanceState CreateState(USkeletalMeshComponent meshComp, TsAnimNotifyStateOpenSimpleGameplay ans, TsBaseCharacter owner)
	{
		if (!StateMap.TryGetValue(meshComp, out AnsInstanceState value))
		{
			value = new AnsInstanceState
			{
				IsListening = true,
				BoundActionNames = new List<string>(),
				ExternalInteractIds = new List<int>(),
				Owner = owner,
				IsGameplayOpened = false,
				StartServerTimeStamp = TimeUtil.Instance.GetServerTimeStamp(),
				OnActionCallback = (string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification) =>
				{
					if (actionType == InputDistributeDefine.EActionType.Press)
					{
						ans.OnInteractTriggered(meshComp);
					}
				}
			};
			StateMap[meshComp] = value;
		}
		else
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] CreateState时发现旧状态残留，先清理", default(ReadOnlySpan<(string, object)>));
			CleanupAllInteractions(meshComp);
			value.IsListening = true;
			value.BoundActionNames.Clear();
			value.ExternalInteractIds.Clear();
			value.Owner = owner;
			value.IsGameplayOpened = false;
			value.StartServerTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		}
		return value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateOpenSimpleGameplay) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = ((TsBaseCharacter)(object)owner).CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || !characterActorComponent.IsAutonomousProxy)
		{
			return false;
		}
		if (PhotographModel.Instance.IsOpenPhotograph)
		{
			return false;
		}
		if ((object)owner != Global.BaseCharacter)
		{
			return false;
		}
		CreateState(meshComp, this, (TsBaseCharacter)(object)owner);
		ProcessInteractInfos(meshComp);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateOpenSimpleGameplay) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		AnsInstanceState state = GetState(meshComp);
		if (state == null)
		{
			return false;
		}
		if (state.IsGameplayOpened)
		{
			return true;
		}
		if (state.IsListening)
		{
			CleanupAllInteractions(meshComp);
		}
		state.IsListening = false;
		state.Owner = null;
		DeleteState(meshComp);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateOpenSimpleGameplay) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "开启休闲玩法ANS";
	}

	private void ProcessInteractInfos(USkeletalMeshComponent meshComp)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		AnsInstanceState state = GetState(meshComp);
		if (state == null)
		{
			return;
		}
		state.BoundActionNames = new List<string>();
		state.ExternalInteractIds = new List<int>();
		int num = InteractInfos?.Num() ?? 0;
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			SAnimNotifyInteractInfo sAnimNotifyInteractInfo = InteractInfos.Get(i);
			if (sAnimNotifyInteractInfo.IsShowInteractUi)
			{
				RegisterExternalInteractInfo(meshComp, sAnimNotifyInteractInfo);
			}
			else
			{
				BindInputActionFromInfo(meshComp, sAnimNotifyInteractInfo);
			}
		}
		if (state.ExternalInteractIds.Count > 0)
		{
			UniTaskExtensions.Forget<bool>(TsInteractionUtils.OpenInteractHintView());
		}
	}

	private void RegisterExternalInteractInfo(USkeletalMeshComponent meshComp, SAnimNotifyInteractInfo info)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		AnsInstanceState state = GetState(meshComp);
		if (state != null)
		{
			ExternalInteractInfo info2 = new ExternalInteractInfo
			{
				Text = (info.InteractText ?? ""),
				IconType = MapExternalInteractIcon(TEnumAsByte<EExternalInteractIcon>.op_Implicit(info.InteractIconType)),
				Callback = () =>
				{
					OnInteractTriggered(meshComp);
				}
			};
			int num = InteractionModel.Instance.RegisterExternalInteractInfo(info2);
			if (num >= 0)
			{
				state.ExternalInteractIds.Add(num);
			}
		}
	}

	private EInteractIcon MapExternalInteractIcon(EExternalInteractIcon ueIconType)
	{
		if (ueIconType != EExternalInteractIcon.Dialog)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 未知的外部交互图标类型，回退为 Dialog", new ReadOnlySpan<(string, object)>(("IconType", (object)ueIconType)));
			return (EInteractIcon)0;
		}
		return (EInteractIcon)0;
	}

	private void BindInputActionFromInfo(USkeletalMeshComponent meshComp, SAnimNotifyInteractInfo info)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AnsInstanceState state = GetState(meshComp);
		if (state != null && inputActionMap.TryGetValue(TEnumAsByte<EInputAction>.op_Implicit(info.InputAction), out string value))
		{
			InputDistributeController.Instance.BindAction(value, state.OnActionCallback);
			state.BoundActionNames.Add(value);
		}
	}

	private void CleanupAllInteractions(USkeletalMeshComponent meshComp)
	{
		UnBindInputActions(meshComp);
		UnregisterExternalInteractInfos(meshComp);
	}

	private void UnBindInputActions(USkeletalMeshComponent meshComp)
	{
		AnsInstanceState state = GetState(meshComp);
		if (state == null)
		{
			return;
		}
		foreach (string boundActionName in state.BoundActionNames)
		{
			InputDistributeController.Instance.UnBindAction(boundActionName, state.OnActionCallback);
		}
		state.BoundActionNames = new List<string>();
	}

	private void UnregisterExternalInteractInfos(USkeletalMeshComponent meshComp)
	{
		AnsInstanceState state = GetState(meshComp);
		if (state == null)
		{
			return;
		}
		InteractionModel instance = InteractionModel.Instance;
		foreach (int externalInteractId in state.ExternalInteractIds)
		{
			instance.UnregisterExternalInteractInfo(externalInteractId);
		}
		state.ExternalInteractIds = new List<int>();
		if (!instance.HasExternalInteractInfos() && instance.GetInteractEntityIds().Count <= 0)
		{
			TsInteractionUtils.CloseInteractHintView();
		}
	}

	public void OnInteractTriggered(USkeletalMeshComponent meshComp)
	{
		AnsInstanceState state = GetState(meshComp);
		if (state != null)
		{
			if (!state.IsListening)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 收到交互触发，但当前未处于监听状态", default(ReadOnlySpan<(string, object)>));
				return;
			}
			if (state.IsGameplayOpened)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 收到交互触发，但玩法已开启，防止重复触发", default(ReadOnlySpan<(string, object)>));
				return;
			}
			CleanupAllInteractions(meshComp);
			state.IsListening = false;
			state.IsGameplayOpened = true;
			OpenSimpleGameplay(meshComp);
		}
	}

	private void FinalizeGameplay(USkeletalMeshComponent meshComp)
	{
		AnsInstanceState state = GetState(meshComp);
		if (state != null)
		{
			state.Owner = null;
			state.IsGameplayOpened = false;
		}
		DeleteState(meshComp);
	}

	private void OpenSimpleGameplay(USkeletalMeshComponent meshComp)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!ansGameplayTypeMap.TryGetValue(GameplayType, out var value))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 未知的玩法类型", new ReadOnlySpan<(string, object)>(("GameplayType", (object)GameplayType)));
			FinalizeGameplay(meshComp);
		}
		else if ((int)value == 19)
		{
			OpenDaemonHackGameplay(meshComp);
		}
		else
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 暂不支持的玩法类型", new ReadOnlySpan<(string, object)>(("Type", (object)value)));
			FinalizeGameplay(meshComp);
		}
	}

	private void OpenDaemonHackGameplay(USkeletalMeshComponent meshComp)
	{
		TsInteractionUtils.RegisterOpenViewName(EUiViewName.GolemHackingGameView);
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("LucyIdle2Games");
		int configId = 0;
		configId = GolemHackingController.Instance.OpenGameplayView(new List<int>(intArrayConfig), (bool result) =>
		{
			OnGameplayResult(meshComp, result);
			GolemHackingController.Instance.OnUiGameplayFinish(configId);
		}, isMainLevel: false, (bool openResult, int _) =>
		{
			if (!openResult)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 打开玩法界面失败，可能是参数错误或其他原因", new ReadOnlySpan<(string, object)>(("ConfigId", (object)configId)));
				FinalizeGameplay(meshComp);
			}
			else
			{
				AudioSystem.Instance.PostEvent("play_vo_luxi_idle_idle02_minigame01");
				AnsInstanceState state = GetState(meshComp);
				if (state != null)
				{
					state.StartServerTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
				}
			}
		});
	}

	private void OnGameplayResult(USkeletalMeshComponent meshComp, bool success)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		int resultSkillId = GetResultSkillId(meshComp, success);
		if (resultSkillId <= 0)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)104, "[TsAnimNotifyStateOpenSimpleGameplay] 玩法结果无对应技能", new ReadOnlySpan<(string, object)>(("success", (object)success)));
			FinalizeGameplay(meshComp);
		}
		else
		{
			UniTaskExtensions.Forget(CastResultSkill(meshComp, resultSkillId));
		}
	}

	private int GetResultSkillId(USkeletalMeshComponent meshComp, bool success)
	{
		AnsInstanceState state = GetState(meshComp);
		if (state == null || state.Owner == null)
		{
			return -1;
		}
		for (int i = 0; i < SkillInfos.Num(); i++)
		{
			SGameplayResultSkillInfo skillInfo = SkillInfos.Get(i);
			if (CheckSkillCondition(state, success, skillInfo))
			{
				return skillInfo.SkillId;
			}
		}
		return -1;
	}

	private bool CheckSkillCondition(AnsInstanceState state, bool success, SGameplayResultSkillInfo skillInfo)
	{
		if (skillInfo.IsWinResult != success)
		{
			return false;
		}
		if (skillInfo.IsCheckStartTimeStamp)
		{
			double? startServerTimeStamp = state.StartServerTimeStamp;
			if ((TimeUtil.Instance.GetServerTimeStamp() - startServerTimeStamp.GetValueOrDefault()) * TimeUtil.Instance.Millisecond > (double)skillInfo.TimeStampDelta)
			{
				return false;
			}
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CCastResultSkill_003Ed__36))]
	private UniTask CastResultSkill(USkeletalMeshComponent meshComp, int skillId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCastResultSkill_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.meshComp = meshComp;
		obj.skillId = skillId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCastResultSkill_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateOpenSimpleGameplay.TsAnimNotifyStateOpenSimpleGameplay_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateOpenSimpleGameplay()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateOpenSimpleGameplay(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateOpenSimpleGameplay(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
