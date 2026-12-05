using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;

public class DangoBrawlMontageComponent : ActivityGameplayComponentBase<IDangoBrawlEntityData>
{
	private enum EMovePhase
	{
		None,
		Rising,
		Falling
	}

	private readonly Dictionary<EDangoBrawlMontageState, UAnimMontage> MontageMap = new Dictionary<EDangoBrawlMontageState, UAnimMontage>();

	private readonly Dictionary<EDangoBrawlMontageState, HashSet<TMontageEndedCallback>> EndCallbacks = new Dictionary<EDangoBrawlMontageState, HashSet<TMontageEndedCallback>>();

	private UAnimInstance? SubscribedAnimInstance;

	private UniTaskCompletionSource? LoadSource;

	private bool IsDisposed;

	private float JumpDurationMs;

	private float LandDurationMs;

	private EMovePhase MovePhase;

	private float MoveElapsedMs;

	private float MoveDurationMs;

	private double MoveFromZ;

	private double MoveToZ;

	private EDangoBrawlMontageState CurrentState;

	private bool IsTerminated;

	private bool IsTerminalFinished;

	private bool PendingVictory;

	private UAnimMontage? ChainAdvancedFrom;

	public override Type[] Dependencies => new Type[1] { typeof(DangoBrawlDataComponent) };

	private string SideTag
	{
		get
		{
			DangoBrawlDataComponent component = OwnerEntity.GetComponent<DangoBrawlDataComponent>();
			if (component == null)
			{
				return "?";
			}
			if (component.Data.Identity != EDangoBrawlSide.Self)
			{
				return "Opponent";
			}
			return "Self";
		}
	}

	public bool IsTerminalAnimFinished()
	{
		return IsTerminalFinished;
	}

	public bool IsPlayingDefeat()
	{
		return CurrentState == EDangoBrawlMontageState.Defeat;
	}

	public float GetJumpDurationMs()
	{
		return JumpDurationMs;
	}

	public float GetLandDurationMs()
	{
		return LandDurationMs;
	}

	protected override void OnInit()
	{
		SetNeedTick(value: true);
	}

	public void ResetTerminalState()
	{
		IsTerminated = false;
		IsTerminalFinished = false;
		PendingVictory = false;
		ChainAdvancedFrom = null;
		MovePhase = EMovePhase.None;
	}

	public UniTask LoadAsync()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		if (IsDisposed)
		{
			Log.Instance.Error((ELogModule)345, (ELogAuthor)78, "DangoBrawlMontageComponent 已 End，禁止 LoadAsync", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}
		if (LoadSource != null)
		{
			return LoadSource.Task;
		}
		DangoBrawlDataComponent dangoBrawlDataComponent = OwnerEntity.CheckGetComponent<DangoBrawlDataComponent>();
		if (dangoBrawlDataComponent == null)
		{
			return UniTask.CompletedTask;
		}
		int dangoId = dangoBrawlDataComponent.Data.DangoId;
		bool flag = dangoBrawlDataComponent.Data.Identity == EDangoBrawlSide.Self;
		string value = "";
		string value2 = "";
		string value3 = "";
		string value4 = "";
		string value5 = "";
		string value6 = "";
		if (flag)
		{
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(dangoId);
			if (roleConfigById.HasValue)
			{
				DangoBrawlRole value7 = roleConfigById.Value;
				value = value7.MontageIdle;
				value7 = roleConfigById.Value;
				value2 = value7.MontageAttack;
				value7 = roleConfigById.Value;
				value3 = value7.MontageAttackLoop;
				value7 = roleConfigById.Value;
				value4 = value7.MontageAttackEnd;
				value7 = roleConfigById.Value;
				value5 = value7.MontageSuccess;
				value7 = roleConfigById.Value;
				value6 = value7.MontageFail;
			}
		}
		else
		{
			Nullable opponentConfigById = DangoBrawlConfig.Instance.GetOpponentConfigById(dangoId);
			if (opponentConfigById.HasValue)
			{
				DangoBrawlOpponent value8 = opponentConfigById.Value;
				value = value8.MontageIdle;
				value8 = opponentConfigById.Value;
				value2 = value8.MontageAttack;
				value8 = opponentConfigById.Value;
				value3 = value8.MontageAttackLoop;
				value8 = opponentConfigById.Value;
				value4 = value8.MontageAttackEnd;
				value8 = opponentConfigById.Value;
				value5 = value8.MontageSuccess;
				value8 = opponentConfigById.Value;
				value6 = value8.MontageFail;
			}
		}
		Dictionary<EDangoBrawlMontageState, string> dictionary = new Dictionary<EDangoBrawlMontageState, string>
		{
			[EDangoBrawlMontageState.Idle] = value,
			[EDangoBrawlMontageState.AttackStart] = value2,
			[EDangoBrawlMontageState.AttackLoop] = value3,
			[EDangoBrawlMontageState.AttackEnd] = value4,
			[EDangoBrawlMontageState.Victory] = value5,
			[EDangoBrawlMontageState.Defeat] = value6
		};
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		LoadSource = tcs;
		List<KeyValuePair<EDangoBrawlMontageState, string>> list = new List<KeyValuePair<EDangoBrawlMontageState, string>>();
		foreach (KeyValuePair<EDangoBrawlMontageState, string> item in dictionary)
		{
			if (!string.IsNullOrEmpty(item.Value))
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			tcs.TrySetResult();
			return tcs.Task;
		}
		int remaining = list.Count;
		foreach (KeyValuePair<EDangoBrawlMontageState, string> item2 in list)
		{
			EDangoBrawlMontageState state = item2.Key;
			string path = item2.Value;
			ResourceSystem.Instance.LoadAsync<UAnimMontage>(path, (Action<UAnimMontage, string>)((UAnimMontage? montage, string _) =>
			{
				if (IsDisposed)
				{
					remaining--;
					if (remaining == 0)
					{
						tcs.TrySetResult();
					}
				}
				else
				{
					if (montage == null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("state", state);
						buffer[1] = ("path", path);
						instance.Error((ELogModule)345, (ELogAuthor)78, "DangoBrawlMontageComponent 加载蒙太奇失败", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						MontageMap[state] = montage;
						if (state == EDangoBrawlMontageState.AttackStart)
						{
							JumpDurationMs = ((UAnimSequenceBase)montage).GetPlayLength() * 1000f;
						}
						else if (state == EDangoBrawlMontageState.AttackEnd)
						{
							LandDurationMs = ((UAnimSequenceBase)montage).GetPlayLength() * 1000f;
						}
					}
					remaining--;
					if (remaining == 0)
					{
						tcs.TrySetResult();
					}
				}
			}), 100, "js_undefined");
		}
		return tcs.Task;
	}

	public void PlayMontage(EDangoBrawlMontageState state)
	{
		if (IsTerminated)
		{
			return;
		}
		UAnimInstance animInstance = GetAnimInstance();
		if (animInstance == null)
		{
			return;
		}
		if (!MontageMap.TryGetValue(state, out UAnimMontage value))
		{
			Log.Instance.Error((ELogModule)345, (ELogAuthor)78, "DangoBrawlMontageComponent 播放失败：未加载该状态的蒙太奇", new ReadOnlySpan<(string, object)>(("state", (object)state)));
			return;
		}
		if (state == EDangoBrawlMontageState.AttackStart)
		{
			ChainAdvancedFrom = null;
		}
		CurrentState = state;
		TrySubscribeMontageEnded(animInstance);
		animInstance.Montage_Play(value, 1f, (EMontagePlayReturnType)0, 0f, true);
		switch (state)
		{
		case EDangoBrawlMontageState.AttackStart:
			StartRising();
			break;
		case EDangoBrawlMontageState.AttackEnd:
			StartFalling();
			break;
		}
	}

	public void PlayDefeat()
	{
		if (IsTerminated)
		{
			return;
		}
		IsTerminated = true;
		UAnimInstance animInstance = GetAnimInstance();
		if (animInstance != null)
		{
			if (MontageMap.TryGetValue(EDangoBrawlMontageState.Defeat, out UAnimMontage value))
			{
				CurrentState = EDangoBrawlMontageState.Defeat;
				TrySubscribeMontageEnded(animInstance);
				animInstance.Montage_Play(value, 1f, (EMontagePlayReturnType)0, 0f, true);
			}
			StartFallingProportional();
		}
	}

	public void PlayVictorySequence()
	{
		if (!IsTerminated)
		{
			switch (CurrentState)
			{
			case EDangoBrawlMontageState.Idle:
				PlayVictory();
				break;
			case EDangoBrawlMontageState.AttackEnd:
				PlayVictory();
				break;
			case EDangoBrawlMontageState.AttackLoop:
				PendingVictory = true;
				PlayMontage(EDangoBrawlMontageState.AttackEnd);
				break;
			default:
				PendingVictory = true;
				break;
			}
		}
	}

	private void PlayVictory()
	{
		if (!IsTerminated)
		{
			IsTerminated = true;
			UAnimInstance animInstance = GetAnimInstance();
			if (animInstance != null && MontageMap.TryGetValue(EDangoBrawlMontageState.Victory, out UAnimMontage value))
			{
				CurrentState = EDangoBrawlMontageState.Victory;
				TrySubscribeMontageEnded(animInstance);
				animInstance.Montage_Play(value, 1f, (EMontagePlayReturnType)0, 0f, true);
				PostRoundWinAudio();
			}
		}
	}

	private void PostRoundWinAudio()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlDataComponent component = OwnerEntity.GetComponent<DangoBrawlDataComponent>();
		if (component == null)
		{
			return;
		}
		bool flag = component.Data.Identity == EDangoBrawlSide.Self;
		int dangoId = component.Data.DangoId;
		object obj;
		if (!flag)
		{
			Nullable opponentConfigById = DangoBrawlConfig.Instance.GetOpponentConfigById(dangoId);
			if (!opponentConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlOpponent valueOrDefault = opponentConfigById.GetValueOrDefault();
				obj = valueOrDefault.AudioRoundWin;
			}
		}
		else
		{
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(dangoId);
			if (!roleConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlRole valueOrDefault2 = roleConfigById.GetValueOrDefault();
				obj = valueOrDefault2.AudioRoundWin;
			}
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			ACharacter val = OwnerEntity.GetComponent<DangoBrawlActorComponent>()?.SpawnedActor;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				AudioSystem.Instance.PostEvent(text, (AActor)(object)val, (Nullable)null);
			}
		}
	}

	public void PauseMontage()
	{
		DangoBrawlActorComponent? component = OwnerEntity.GetComponent<DangoBrawlActorComponent>();
		if (component != null && component.IsAnimationReady)
		{
			UAnimInstance? animInstance = GetAnimInstance();
			if (animInstance != null)
			{
				animInstance.Montage_Pause((UAnimMontage)null);
			}
		}
	}

	public void ResumeMontage()
	{
		DangoBrawlActorComponent? component = OwnerEntity.GetComponent<DangoBrawlActorComponent>();
		if (component != null && component.IsAnimationReady)
		{
			UAnimInstance animInstance = GetAnimInstance();
			if (animInstance != null && MontageMap.TryGetValue(CurrentState, out UAnimMontage value))
			{
				animInstance.Montage_Resume(value);
			}
		}
	}

	private void StartRising()
	{
		DangoBrawlActorComponent component = OwnerEntity.GetComponent<DangoBrawlActorComponent>();
		if (component != null)
		{
			double bornLocationZ = component.GetBornLocationZ();
			float dangoJumpHeight = DangoBrawlConfig.Instance.GetDangoJumpHeight();
			MovePhase = EMovePhase.Rising;
			MoveElapsedMs = 0f;
			MoveDurationMs = JumpDurationMs;
			MoveFromZ = bornLocationZ;
			MoveToZ = bornLocationZ + (double)dangoJumpHeight;
		}
	}

	private void StartFalling()
	{
		DangoBrawlActorComponent component = OwnerEntity.GetComponent<DangoBrawlActorComponent>();
		if (component != null)
		{
			double bornLocationZ = component.GetBornLocationZ();
			MovePhase = EMovePhase.Falling;
			MoveElapsedMs = 0f;
			MoveDurationMs = LandDurationMs;
			MoveFromZ = component.GetActorLocationZ();
			MoveToZ = bornLocationZ;
		}
	}

	private void StartFallingProportional()
	{
		DangoBrawlActorComponent component = OwnerEntity.GetComponent<DangoBrawlActorComponent>();
		if (component == null)
		{
			return;
		}
		double bornLocationZ = component.GetBornLocationZ();
		double actorLocationZ = component.GetActorLocationZ();
		float dangoJumpHeight = DangoBrawlConfig.Instance.GetDangoJumpHeight();
		double num = actorLocationZ - bornLocationZ;
		if (num <= 0.0 || dangoJumpHeight <= 0f)
		{
			MovePhase = EMovePhase.None;
			return;
		}
		double num2 = num / (double)dangoJumpHeight;
		if (num2 > 1.0)
		{
			num2 = 1.0;
		}
		MovePhase = EMovePhase.Falling;
		MoveElapsedMs = 0f;
		MoveDurationMs = (float)((double)LandDurationMs * num2);
		MoveFromZ = actorLocationZ;
		MoveToZ = bornLocationZ;
	}

	protected override void OnTick(float deltaTime)
	{
		if (MovePhase == EMovePhase.None)
		{
			return;
		}
		DangoBrawlActorComponent component = OwnerEntity.GetComponent<DangoBrawlActorComponent>();
		if (component == null)
		{
			MovePhase = EMovePhase.None;
			return;
		}
		MoveElapsedMs += deltaTime;
		float num = ((MoveDurationMs > 0f) ? (MoveElapsedMs / MoveDurationMs) : 1f);
		if (num >= 1f)
		{
			num = 1f;
		}
		double actorLocationZ = MoveFromZ + (MoveToZ - MoveFromZ) * (double)num;
		component.SetActorLocationZ(actorLocationZ);
		if (num >= 1f)
		{
			MovePhase = EMovePhase.None;
		}
	}

	public void AddEndedListener(EDangoBrawlMontageState state, TMontageEndedCallback callback)
	{
		if (!EndCallbacks.TryGetValue(state, out HashSet<TMontageEndedCallback> value))
		{
			value = new HashSet<TMontageEndedCallback>();
			EndCallbacks[state] = value;
		}
		value.Add(callback);
	}

	public void RemoveEndedListener(EDangoBrawlMontageState state, TMontageEndedCallback callback)
	{
		if (EndCallbacks.TryGetValue(state, out HashSet<TMontageEndedCallback> value))
		{
			value.Remove(callback);
		}
	}

	protected override void OnEnd()
	{
		IsDisposed = true;
		if (SubscribedAnimInstance != null)
		{
			SubscribedAnimInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnAnyMontageEnded);
			SubscribedAnimInstance.OnMontageBlendingOut.Remove((Action<UAnimMontage, bool>)OnAnyMontageBlendingOut);
			SubscribedAnimInstance = null;
		}
		MontageMap.Clear();
		EndCallbacks.Clear();
		JumpDurationMs = 0f;
		LandDurationMs = 0f;
		MovePhase = EMovePhase.None;
		IsTerminated = false;
		IsTerminalFinished = false;
		PendingVictory = false;
		ChainAdvancedFrom = null;
		CurrentState = EDangoBrawlMontageState.Idle;
	}

	private UAnimInstance? GetAnimInstance()
	{
		return OwnerEntity.GetComponent<DangoBrawlActorComponent>()?.GetAnimInstance();
	}

	private void TrySubscribeMontageEnded(UAnimInstance animInstance)
	{
		if (SubscribedAnimInstance != animInstance)
		{
			if (SubscribedAnimInstance != null)
			{
				SubscribedAnimInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnAnyMontageEnded);
				SubscribedAnimInstance.OnMontageBlendingOut.Remove((Action<UAnimMontage, bool>)OnAnyMontageBlendingOut);
			}
			animInstance.OnMontageEnded.Add((Action<UAnimMontage, bool>)OnAnyMontageEnded);
			animInstance.OnMontageBlendingOut.Add((Action<UAnimMontage, bool>)OnAnyMontageBlendingOut);
			SubscribedAnimInstance = animInstance;
		}
	}

	private EDangoBrawlMontageState? ResolveState(UAnimMontage? montage)
	{
		if (montage == null)
		{
			return null;
		}
		foreach (KeyValuePair<EDangoBrawlMontageState, UAnimMontage> item in MontageMap)
		{
			if (item.Value == montage)
			{
				return item.Key;
			}
		}
		return null;
	}

	private bool TryAdvanceChain(UAnimMontage montage, EDangoBrawlMontageState endedState, bool interrupted)
	{
		if (IsTerminated || ChainAdvancedFrom == montage)
		{
			return false;
		}
		if (PendingVictory)
		{
			switch (endedState)
			{
			case EDangoBrawlMontageState.AttackStart:
				ChainAdvancedFrom = montage;
				PlayMontage(EDangoBrawlMontageState.AttackEnd);
				return true;
			case EDangoBrawlMontageState.AttackLoop:
			case EDangoBrawlMontageState.AttackEnd:
				ChainAdvancedFrom = montage;
				PlayVictory();
				return true;
			}
		}
		else if (!interrupted && endedState == EDangoBrawlMontageState.AttackStart)
		{
			ChainAdvancedFrom = montage;
			PlayMontage(EDangoBrawlMontageState.AttackLoop);
			return true;
		}
		return false;
	}

	private void OnAnyMontageBlendingOut(UAnimMontage? montage, bool interrupted)
	{
		if (!((montage == null) | interrupted))
		{
			EDangoBrawlMontageState? eDangoBrawlMontageState = ResolveState(montage);
			if (eDangoBrawlMontageState.HasValue)
			{
				TryAdvanceChain(montage, eDangoBrawlMontageState.Value, interrupted);
			}
		}
	}

	private void OnAnyMontageEnded(UAnimMontage? montage, bool interrupted)
	{
		if (montage == null)
		{
			return;
		}
		EDangoBrawlMontageState? eDangoBrawlMontageState = ResolveState(montage);
		if (!eDangoBrawlMontageState.HasValue)
		{
			return;
		}
		if (eDangoBrawlMontageState.Value == EDangoBrawlMontageState.Victory || eDangoBrawlMontageState.Value == EDangoBrawlMontageState.Defeat)
		{
			IsTerminalFinished = true;
		}
		TryAdvanceChain(montage, eDangoBrawlMontageState.Value, interrupted);
		if (!EndCallbacks.TryGetValue(eDangoBrawlMontageState.Value, out HashSet<TMontageEndedCallback> value))
		{
			return;
		}
		foreach (TMontageEndedCallback item in value)
		{
			item(interrupted);
		}
	}
}
