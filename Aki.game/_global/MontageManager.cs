using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class MontageManager : IClear
{
	private const float MONTAGE_BLEND_TIME = 0.5f;

	private const int LOADING_ID = -2;

	private int HandleId = 1;

	private bool bSubscribed;

	private BaseAnimationComponent? AnimComp;

	private EntityHandle? EntityHandle;

	private EPerformGroup Group;

	private int LoadHandleId = -1;

	private float Duration;

	private IStopMontageParam? DelayStopParam;

	private Action<UAnimMontage?>? OnPlay;

	private Action<UAnimMontage?, bool>? OnEnd;

	private Action<UAnimMontage?, bool>? OnBlendOut;

	private UAnimMontage? CurrentMontage;

	private string? CurrentMontagePath;

	private bool NeedQueue;

	private UAnimMontage? LastMontage;

	private int? BlinkCurveOwnerHandleId;

	private readonly Queue<Action> CallbackQueue = new Queue<Action>(4);

	private int LoopCtrlHandleId;

	private bool LoopCtrlIsThreeSection;

	private int LoopCtrlRepeatTimes;

	private int LoopCtrlRepeatPlayed;

	private float LoopCtrlLastPos;

	private float LoopCtrlDurationMs;

	private float LoopCtrlElapsedMs;

	private bool LoopCtrlEnded;

	private UAnimInstance AnimInst => AnimComp.MainAnimInstance;

	public UAnimMontage? GetPlayingMontage()
	{
		return CurrentMontage;
	}

	public void Init(BaseAnimationComponent animComp, EPerformGroup group = EPerformGroup.DefaultGroup)
	{
		AnimComp = animComp;
		Group = group;
		EntityHandle = CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)animComp).Entity).Id);
	}

	public bool ClearObject()
	{
		Clear();
		return true;
	}

	public void Clear()
	{
		if (NeedQueue)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("pbDataId", EntityHandle?.PbDataId);
			instance.Error((ELogModule)190, (ELogAuthor)27, "[Montage] NeedQueue true when clear", new ReadOnlySpan<(string, object)>(in reference));
			NeedQueue = false;
		}
		UnsubscribeMontageEvents();
		if (AnimComp != null)
		{
			AnimComp.IgnoreMontageBlinkCurve = false;
		}
		AnimComp = null;
		EntityHandle = null;
		if (LoadHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandleId);
		}
		LoadHandleId = -1;
		Duration = 0f;
		CurrentMontage = null;
		CurrentMontagePath = null;
		OnPlay = null;
		OnEnd = null;
		OnBlendOut = null;
		BlinkCurveOwnerHandleId = null;
		ResetLoopControl();
		CallbackQueue.Clear();
	}

	public bool IsMontagePlaying(int? handleId = null)
	{
		if (handleId.HasValue)
		{
			return HandleId == handleId;
		}
		if (LoadHandleId == -1)
		{
			return ObjectUtils.IsValid((UObject)(object)CurrentMontage);
		}
		return true;
	}

	public int PlayMontage(IPlayMontageParam param)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (NeedQueue)
		{
			param.OnEndCallback?.Invoke(null, arg2: true);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("pbDataId", EntityHandle.PbDataId);
			buffer[1] = ("EntityId", ((ObjectBase)EntityHandle.Entity).Id);
			instance.Error((ELogModule)190, (ELogAuthor)27, "[Montage] 播放蒙太奇嵌套", (ReadOnlySpan<(string, object)>)buffer);
			return -1;
		}
		NeedQueue = true;
		float? currentTime = null;
		UAnimMontage inheritedMontage = null;
		if (CurrentMontage != null)
		{
			if (param.MontagePath == CurrentMontagePath || param.MontageAsset == CurrentMontage)
			{
				FName val = AnimInst.Montage_GetCurrentSection(CurrentMontage);
				inheritedMontage = CurrentMontage;
				if (param.InSectionToStartMontageAt.HasValue)
				{
					FName value = param.InSectionToStartMontageAt.Value;
					if (!value.IsNone())
					{
						object obj = param.InSectionToStartMontageAt;
						if (((object)val/*cast due to constrained. prefix*/).Equals(obj))
						{
							currentTime = AnimInst.Montage_GetPosition(CurrentMontage);
						}
						goto IL_01c5;
					}
				}
				if (!val.Equals(CharacterNameDefines.Instance.END_SECTION))
				{
					currentTime = AnimInst.Montage_GetPosition(CurrentMontage);
				}
			}
			goto IL_01c5;
		}
		goto IL_01d1;
		IL_01c5:
		LastMontage = CurrentMontage;
		goto IL_01d1;
		IL_01d1:
		ClearAndDoCallback();
		int handleId = HandleId;
		param.OnStartCallback?.Invoke(handleId, Group);
		OnEnd = param.OnEndCallback;
		OnPlay = param.OnPlayCallback;
		OnBlendOut = param.OnBlendOutCallback;
		if (StringUtils.IsEmpty(param.MontagePath) && !ObjectUtils.IsValid((UObject)(object)param.MontageAsset))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("ELogModule", (object)(ELogModule)190);
			buffer2[1] = ("ELogAuthor", (object)(ELogAuthor)27);
			buffer2[2] = ("pbDataId", EntityHandle.PbDataId);
			instance2.Error((ELogModule)190, (ELogAuthor)27, "[Montage] 实体播放蒙太奇路径和资产都为空", (ReadOnlySpan<(string, object)>)buffer2);
			ClearAndDoCallback();
			NeedQueue = false;
			while (!CallbackQueue.Empty)
			{
				CallbackQueue.Pop()?.Invoke();
			}
			return -1;
		}
		CurrentMontagePath = param.MontagePath ?? UKismetSystemLibrary.GetPathName((UObject)(object)param.MontageAsset);
		Action<UAnimMontage, string> action = (UAnimMontage? montage, string path) =>
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			LoadHandleId = -1;
			if (LastMontage != null)
			{
				AnimInst.Montage_Stop(0.5f, LastMontage);
			}
			if (montage == null || !ObjectUtils.IsValid((UObject)(object)montage) || !CheckMontage(montage))
			{
				ClearAndDoCallback();
			}
			else
			{
				CurrentMontage = montage;
				float? num = currentTime;
				if (!num.HasValue && param.InSectionToStartMontageAt.HasValue)
				{
					FName val2 = param.InSectionToStartMontageAt.Value;
					if (!val2.IsNone())
					{
						TArray<FCompositeSection> compositeSections = montage.CompositeSections;
						int num2 = compositeSections.Num();
						for (int i = 0; i < num2; i++)
						{
							FCompositeSection val3 = compositeSections.Get(i);
							val2 = val3.SectionName;
							object obj2 = param.InSectionToStartMontageAt;
							if (((object)val2/*cast due to constrained. prefix*/).Equals(obj2))
							{
								num = ((FAnimLinkableElement)val3).SegmentBeginTime;
								break;
							}
						}
						_ = num.HasValue;
					}
				}
				if (AnimInst.Montage_Play(CurrentMontage, 1f, (EMontagePlayReturnType)0, num.GetValueOrDefault(), param.KeepOtherMontage != true) > 0f)
				{
					UpdateDelayEndTimer(param.Duration, EStopMethod.WaitNextEndSection);
					if (param.LoopControl != null)
					{
						InitLoopControl(handleId, param.LoopControl);
					}
					else
					{
						UpdateLoopState(param.IsLoop);
					}
					if (inheritedMontage == null)
					{
						SubscribeMontageEvents();
					}
					SetBlinkCurveState(handleId, param.DisableBlinkCurve == true);
					OnPlay?.Invoke(CurrentMontage);
				}
				else
				{
					OnPlay?.Invoke(CurrentMontage);
					OnMontageStop(CurrentMontage, bInterrupted: true);
				}
			}
		};
		if (param.MontageAsset != null || inheritedMontage != null)
		{
			action(param.MontageAsset ?? inheritedMontage, string.Empty);
		}
		else
		{
			LoadHandleId = -2;
			int loadHandleId = ResourceSystem.Instance.LoadAsync<UAnimMontage>(param.MontagePath, action, 100, "js_undefined");
			if (LoadHandleId == -2)
			{
				LoadHandleId = loadHandleId;
			}
		}
		NeedQueue = false;
		while (!CallbackQueue.Empty)
		{
			CallbackQueue.Pop()?.Invoke();
		}
		if (handleId != HandleId)
		{
			return -1;
		}
		return handleId;
	}

	public void StopMontage(IStopMontageParam param)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		if ((param.HandleId.HasValue && HandleId != param.HandleId) || string.IsNullOrEmpty(CurrentMontagePath) || (param.Montage != null && (CurrentMontage != param.Montage || UKismetSystemLibrary.GetPathName((UObject)(object)param.Montage) != CurrentMontagePath)))
		{
			return;
		}
		float valueOrDefault = param.Delay.GetValueOrDefault();
		if (valueOrDefault > 0f)
		{
			UpdateDelayEndTimer(valueOrDefault, param.Method, valueOrDefault);
			return;
		}
		if (LoadHandleId != -1)
		{
			ClearAndDoCallback();
			return;
		}
		TArray<FCompositeSection> compositeSections = CurrentMontage.CompositeSections;
		int num = compositeSections.Num();
		bool flag = false;
		bool flag2 = false;
		FName sectionName;
		for (int i = 0; i < num; i++)
		{
			FCompositeSection val = compositeSections.Get(i);
			if (!flag2)
			{
				sectionName = val.SectionName;
				if (sectionName.Equals(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME))
				{
					flag2 = true;
				}
			}
			if (!flag)
			{
				sectionName = val.SectionName;
				if (sectionName.Equals(CharacterNameDefines.Instance.END_SECTION))
				{
					flag = true;
				}
			}
		}
		float num2 = param.BlendOutTime ?? 0.5f;
		switch (param.Method.GetValueOrDefault())
		{
		case EStopMethod.BlendOut:
			AnimInst.Montage_Stop(num2, CurrentMontage);
			break;
		case EStopMethod.WaitNextEndSection:
			if (!flag)
			{
				if (!flag2)
				{
					AnimInst.Montage_Stop(num2, CurrentMontage);
				}
				else
				{
					AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CharacterNameDefines.Instance.NULL_SECTION, CurrentMontage);
				}
			}
			else
			{
				AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.START_SECTION, CharacterNameDefines.Instance.END_SECTION, CurrentMontage);
				AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.END_SECTION, CurrentMontage);
			}
			break;
		case EStopMethod.WaitLoopToEnd:
			if (!flag)
			{
				AnimInst.Montage_Stop(num2, CurrentMontage);
			}
			else
			{
				AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.END_SECTION, CurrentMontage);
			}
			break;
		case EStopMethod.JumpToEndSection:
			if (!flag)
			{
				AnimInst.Montage_Stop(num2, CurrentMontage);
			}
			else
			{
				AnimInst.Montage_JumpToSection(CharacterNameDefines.Instance.END_SECTION, CurrentMontage);
			}
			break;
		case EStopMethod.FastOut:
		{
			if (!flag)
			{
				AnimInst.Montage_Stop(num2, CurrentMontage);
				break;
			}
			float num4 = AnimInst.Montage_GetPosition(CurrentMontage);
			float num5 = ((UAnimSequenceBase)CurrentMontage).SequenceLength - num4;
			float num6 = num2;
			if (num5 > num6)
			{
				float num7 = num5 / num6;
				AnimInst.Montage_SetPlayRate(CurrentMontage, num7);
			}
			AnimComp.MainAnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.END_SECTION, CurrentMontage);
			break;
		}
		case EStopMethod.BlendToEndSection:
		{
			if (!flag)
			{
				AnimInst.Montage_Stop(num2, CurrentMontage);
				break;
			}
			FName val2 = AnimInst.Montage_GetCurrentSection(CurrentMontage);
			if (val2.Equals(CharacterNameDefines.Instance.END_SECTION))
			{
				break;
			}
			AnimInst.Montage_Stop(num2, CurrentMontage);
			float? num3 = null;
			for (int j = 0; j < num; j++)
			{
				FCompositeSection val3 = compositeSections.Get(j);
				sectionName = val3.SectionName;
				if (sectionName.Equals(CharacterNameDefines.Instance.END_SECTION))
				{
					num3 = ((FAnimLinkableElement)val3).SegmentBeginTime;
					break;
				}
			}
			if (num3.HasValue)
			{
				AnimInst.Montage_Play(CurrentMontage, 1f, (EMontagePlayReturnType)0, num3.Value, false);
				AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.END_SECTION, CurrentMontage);
			}
			break;
		}
		}
		if (param.ImmediatelyCallback == true)
		{
			ClearAndDoCallback();
		}
	}

	public void ClearCallback(int? handleId = null)
	{
		if (!handleId.HasValue || HandleId == handleId)
		{
			OnPlay = null;
			OnEnd = null;
			OnBlendOut = null;
		}
	}

	public void DetachWithoutStop(bool bInterrupted = false)
	{
		if (CurrentMontage != null || !string.IsNullOrEmpty(CurrentMontagePath))
		{
			UnsubscribeMontageEvents();
			ClearAndDoCallback(bInterrupted);
		}
	}

	private void UpdateDelayEndTimer(float? duration = 0f, EStopMethod? method = EStopMethod.WaitNextEndSection, float? blendOutTime = null)
	{
		DelayStopParam = new IStopMontageParam
		{
			Method = method,
			BlendOutTime = blendOutTime
		};
		Duration = duration.GetValueOrDefault();
	}

	private void UpdateLoopState(bool? isLoop = null)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		if (!isLoop.HasValue)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < CurrentMontage.CompositeSections.Num(); i++)
		{
			FCompositeSection val = CurrentMontage.CompositeSections.Get(i);
			FName sectionName = val.SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.LOOP_SECTION))
			{
				flag = true;
				break;
			}
			sectionName = val.SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME))
			{
				flag2 = true;
				break;
			}
		}
		if (!flag && !flag2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("ELogModule", (object)(ELogModule)190);
			buffer[1] = ("ELogAuthor", (object)(ELogAuthor)27);
			buffer[2] = ("montage", CurrentMontage);
			buffer[3] = ("pbDataId", EntityHandle.PbDataId);
			instance.Error((ELogModule)190, (ELogAuthor)27, "[Montage] 蒙太奇片段不合法", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (isLoop == true)
		{
			if (flag)
			{
				AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.LOOP_SECTION, CurrentMontage);
			}
			else if (flag2)
			{
				AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CurrentMontage);
			}
		}
		else if (flag)
		{
			AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.END_SECTION, CurrentMontage);
		}
		else if (flag2)
		{
			AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CharacterNameDefines.Instance.NULL_SECTION, CurrentMontage);
		}
	}

	private void SubscribeMontageEvents()
	{
		if (!bSubscribed)
		{
			AnimInst.OnMontageEnded.Add((Action<UAnimMontage, bool>)OnMontageStop);
			AnimInst.OnMontageBlendingOut.Add((Action<UAnimMontage, bool>)OnMontageBlendingOut);
			bSubscribed = true;
		}
	}

	private void UnsubscribeMontageEvents()
	{
		if (bSubscribed)
		{
			if (AnimComp != null && AnimComp.MainAnimInstance != null)
			{
				AnimInst.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnMontageStop);
				AnimInst.OnMontageBlendingOut.Remove((Action<UAnimMontage, bool>)OnMontageBlendingOut);
			}
			bSubscribed = false;
		}
	}

	private void OnMontageStop(UAnimMontage? montage, bool bInterrupted)
	{
		if (!AnimInst.Montage_IsActive(montage) && montage == CurrentMontage)
		{
			UnsubscribeMontageEvents();
			ClearAndDoCallback(bInterrupted);
		}
	}

	private void OnMontageBlendingOut(UAnimMontage? montage, bool bInterrupted)
	{
		if (montage != CurrentMontage)
		{
			return;
		}
		Action<UAnimMontage?, bool> onBlendOutCallback = OnBlendOut;
		if (NeedQueue)
		{
			CallbackQueue.Push((Action)(() =>
			{
				onBlendOutCallback?.Invoke(montage, bInterrupted);
			}));
		}
		else
		{
			onBlendOutCallback?.Invoke(montage, bInterrupted);
		}
	}

	private void ClearAndDoCallback(bool bInterrupted = true)
	{
		int handleId = HandleId;
		HandleId++;
		if (LoadHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandleId);
		}
		UAnimMontage montage = CurrentMontage;
		bool num = CurrentMontage == null && string.IsNullOrEmpty(CurrentMontagePath);
		LoadHandleId = -1;
		Duration = 0f;
		ResetLoopControl();
		CurrentMontage = null;
		CurrentMontagePath = null;
		Action<UAnimMontage?> onPlayCallback = OnPlay;
		Action<UAnimMontage?, bool> onEndCallback = OnEnd;
		OnPlay = null;
		OnEnd = null;
		OnBlendOut = null;
		if (num)
		{
			return;
		}
		if (montage == null)
		{
			if (NeedQueue)
			{
				CallbackQueue.Push((Action)(() =>
				{
					onPlayCallback?.Invoke(null);
				}));
			}
			else
			{
				onPlayCallback?.Invoke(null);
			}
		}
		if (NeedQueue)
		{
			CallbackQueue.Push((Action)(() =>
			{
				TryResetBlinkCurveState(handleId);
				onEndCallback?.Invoke(montage, bInterrupted);
				EventSystem.Instance.EmitWithTarget(EntityHandle, EEventName.PerformMontageStop, handleId);
			}));
		}
		else
		{
			TryResetBlinkCurveState(handleId);
			onEndCallback?.Invoke(montage, bInterrupted);
			EventSystem.Instance.EmitWithTarget(EntityHandle, EEventName.PerformMontageStop, handleId);
		}
	}

	private void SetBlinkCurveState(int handleId, bool disable)
	{
		if (disable)
		{
			BlinkCurveOwnerHandleId = handleId;
			AnimComp.IgnoreMontageBlinkCurve = true;
		}
		else
		{
			BlinkCurveOwnerHandleId = null;
			AnimComp.IgnoreMontageBlinkCurve = false;
		}
	}

	private void TryResetBlinkCurveState(int handleId)
	{
		if (BlinkCurveOwnerHandleId == handleId)
		{
			BlinkCurveOwnerHandleId = null;
			AnimComp.IgnoreMontageBlinkCurve = false;
		}
	}

	private bool CheckMontage(UAnimMontage montage)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		string slotGroupName = PerformGroupHelper.GetSlotGroupName(Group);
		if (slotGroupName == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("group", Group);
			buffer[1] = ("pbDataId", EntityHandle.PbDataId);
			instance.Error((ELogModule)190, (ELogAuthor)27, "[Montage] 未知的PerformGroup", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		USkeleton val = AnimComp?.GetSkeleton();
		if (val == null)
		{
			return true;
		}
		HashSet<string> hashSet = new HashSet<string>();
		TArray<FAnimSlotGroup> slotGroups = val.SlotGroups;
		for (int i = 0; i < slotGroups.Num(); i++)
		{
			FAnimSlotGroup val2 = slotGroups.Get(i);
			if (((object)val2.GroupName/*cast due to constrained. prefix*/).ToString() == slotGroupName)
			{
				TArray<FName> slotNames = val2.SlotNames;
				for (int j = 0; j < slotNames.Num(); j++)
				{
					hashSet.Add(((object)slotNames.Get(j)/*cast due to constrained. prefix*/).ToString());
				}
				break;
			}
		}
		if (hashSet.Count == 0)
		{
			return true;
		}
		TArray<FSlotAnimationTrack> slotAnimTracks = montage.SlotAnimTracks;
		int num = slotAnimTracks.Num();
		for (int k = 0; k < num; k++)
		{
			FSlotAnimationTrack val3 = slotAnimTracks.Get(k);
			if (!hashSet.Contains(((object)val3.SlotName/*cast due to constrained. prefix*/).ToString()))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
				buffer2[0] = ("montage", montage);
				buffer2[1] = ("slot", val3.SlotName);
				buffer2[2] = ("group", Group);
				buffer2[3] = ("slotGroup", slotGroupName);
				buffer2[4] = ("pbDataId", EntityHandle.PbDataId);
				instance2.Error((ELogModule)190, (ELogAuthor)27, "[Montage] 蒙太奇Slot不属于目标SlotGroup", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
		}
		return true;
	}

	private void ScanSections(UAnimMontage montage, out bool hasLoop, out bool hasDefault)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		hasLoop = false;
		hasDefault = false;
		TArray<FCompositeSection> compositeSections = montage.CompositeSections;
		int num = compositeSections.Num();
		for (int i = 0; i < num; i++)
		{
			FName sectionName = compositeSections.Get(i).SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.LOOP_SECTION))
			{
				hasLoop = true;
				break;
			}
			if (sectionName.Equals(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME))
			{
				hasDefault = true;
				break;
			}
		}
	}

	private void ResetLoopControl()
	{
		LoopCtrlHandleId = 0;
		LoopCtrlIsThreeSection = false;
		LoopCtrlRepeatTimes = 0;
		LoopCtrlRepeatPlayed = 0;
		LoopCtrlLastPos = 0f;
		LoopCtrlDurationMs = 0f;
		LoopCtrlElapsedMs = 0f;
		LoopCtrlEnded = false;
	}

	private void InitLoopControl(int handleId, IMontageLoopControl control)
	{
		ResetLoopControl();
		ScanSections(CurrentMontage, out var hasLoop, out var hasDefault);
		int valueOrDefault = control.RepeatTimes.GetValueOrDefault();
		float valueOrDefault2 = control.LoopDurationSec.GetValueOrDefault();
		if (hasLoop)
		{
			if (valueOrDefault != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("montage", CurrentMontage);
				buffer[1] = ("repeatTimes", valueOrDefault);
				buffer[2] = ("pbDataId", EntityHandle?.PbDataId);
				instance.Error((ELogModule)190, (ELogAuthor)27, "[Montage] 三段式蒙太奇配置了RepeatTimes，按完整播一次处理", (ReadOnlySpan<(string, object)>)buffer);
				UpdateLoopState(false);
			}
			else if (valueOrDefault2 == 0f)
			{
				UpdateLoopState(false);
			}
			else
			{
				UpdateLoopState(true);
				if (valueOrDefault2 > 0f)
				{
					LoopCtrlHandleId = handleId;
					LoopCtrlIsThreeSection = true;
					LoopCtrlDurationMs = valueOrDefault2 * 1000f;
				}
			}
		}
		else if (hasDefault)
		{
			if (valueOrDefault2 != 0f)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("montage", CurrentMontage);
				buffer2[1] = ("loopDuration", valueOrDefault2);
				buffer2[2] = ("pbDataId", EntityHandle?.PbDataId);
				instance2.Error((ELogModule)190, (ELogAuthor)27, "[Montage] 单段式蒙太奇配置了LoopDuration，按播一次处理", (ReadOnlySpan<(string, object)>)buffer2);
				UpdateLoopState(false);
				return;
			}
			if (valueOrDefault == 0 || valueOrDefault == 1)
			{
				UpdateLoopState(false);
				return;
			}
			UpdateLoopState(true);
			if (valueOrDefault > 1)
			{
				LoopCtrlHandleId = handleId;
				LoopCtrlIsThreeSection = false;
				LoopCtrlRepeatTimes = valueOrDefault;
				LoopCtrlRepeatPlayed = 0;
				LoopCtrlLastPos = AnimInst.Montage_GetPosition(CurrentMontage);
			}
		}
		else
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("montage", CurrentMontage);
			buffer3[1] = ("pbDataId", EntityHandle?.PbDataId);
			instance3.Error((ELogModule)190, (ELogAuthor)27, "[Montage] 循环控制：蒙太奇既无Loop也无Default片段", (ReadOnlySpan<(string, object)>)buffer3);
		}
	}

	private void TickLoopControl(float delta)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (LoopCtrlHandleId == 0 || LoopCtrlEnded || LoopCtrlHandleId != HandleId || !ObjectUtils.IsValid((UObject)(object)CurrentMontage) || AnimComp?.MainAnimInstance == null)
		{
			return;
		}
		if (LoopCtrlIsThreeSection)
		{
			FName val = AnimInst.Montage_GetCurrentSection(CurrentMontage);
			if (val.Equals(CharacterNameDefines.Instance.LOOP_SECTION))
			{
				LoopCtrlElapsedMs += delta;
				if (LoopCtrlElapsedMs >= LoopCtrlDurationMs)
				{
					LoopCtrlEnded = true;
					StopMontage(new IStopMontageParam
					{
						HandleId = HandleId,
						Method = EStopMethod.BlendToEndSection
					});
				}
			}
		}
		else
		{
			float num = AnimInst.Montage_GetPosition(CurrentMontage);
			if (num + 0.0001f < LoopCtrlLastPos)
			{
				LoopCtrlRepeatPlayed++;
			}
			LoopCtrlLastPos = num;
			if (LoopCtrlRepeatPlayed + 1 >= LoopCtrlRepeatTimes)
			{
				LoopCtrlEnded = true;
				AnimInst.Montage_SetNextSection(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CharacterNameDefines.Instance.NULL_SECTION, CurrentMontage);
			}
		}
	}

	public void OnTick(float delta)
	{
		TickLoopControl(delta);
		if (!(Duration <= 0f))
		{
			Duration -= delta;
			if (Duration <= 0f)
			{
				StopMontage(DelayStopParam);
				DelayStopParam = null;
				Duration = 0f;
			}
		}
	}

	public float GetRemainDuration(int id)
	{
		if (HandleId != id)
		{
			return 0f;
		}
		return Duration;
	}

	public UAnimMontage? GetCurrentMontage()
	{
		if (!ObjectUtils.IsValid((UObject)(object)CurrentMontage))
		{
			return null;
		}
		return CurrentMontage;
	}

	public string? GetCurrentMontagePath()
	{
		if (!string.IsNullOrEmpty(CurrentMontagePath))
		{
			return CurrentMontagePath;
		}
		if (CurrentMontage != null)
		{
			return UKismetSystemLibrary.GetPathName((UObject)(object)CurrentMontage);
		}
		return null;
	}
}
