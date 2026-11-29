using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.NPC.SimpleNpcFlow;
using CSharpScript.Game;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SimpleNpcFlowLogic : INpcIconFunction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddHeadView_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SimpleNpcFlowLogic _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SimpleNpcFlowLogic simpleNpcFlowLogic = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f0;
				}
				if (simpleNpcFlowLogic.IconComponent == null && NpcIconConfig.Instance != null && simpleNpcFlowLogic.Target?.Mesh != null)
				{
					float num2 = 1500f;
					if (simpleNpcFlowLogic.FlowComponent != null)
					{
						num2 = simpleNpcFlowLogic.FlowComponent.CheckRange.UpperBound.Value;
					}
					int num3 = 500;
					float num4 = num2 + (float)num3;
					simpleNpcFlowLogic.IconComponent = new NpcIconComponent(simpleNpcFlowLogic);
					simpleNpcFlowLogic.IconComponent.SetupCheckRange(num4 * num4);
					val = simpleNpcFlowLogic.IconComponent.AddNpcIconAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAddHeadView_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00f0;
				}
				goto end_IL_000e;
				IL_00f0:
				val.GetResult();
				simpleNpcFlowLogic.IconComponent.SetCharacterIconLocation();
				simpleNpcFlowLogic.IconComponent.SetHeadInfoNameState(bState: false);
				simpleNpcFlowLogic.IconComponent.HideDialogueText();
				end_IL_000e:;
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

	private const float STOP_MONTAGE_BLEND_OUT_TIME = 0.3f;

	private TsSimpleNpc? Target;

	private SimpleNpcFlowComponent_C? FlowComponent;

	private NpcIconComponent? IconComponent;

	private SimpleNpcMultiplyLogic? MultiplyLogic;

	private float TempMontageRemoveTime;

	private bool IsEnter;

	private string? MontageResPath;

	private float? MinCheckDistanceSquared;

	private float? MaxCheckDistanceSquared;

	private readonly Nullable SelfLocation;

	public SimpleNpcFlowLogic(TsSimpleNpc target)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Target = target;
		SelfLocation = ((AActor)target).D_K2_GetActorLocation();
	}

	public void StartFlowLogic()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		FlowComponent = ((AActor)Target).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(SimpleNpcFlowComponent_C.StaticClass())) as SimpleNpcFlowComponent_C;
		if (FlowComponent != null)
		{
			TArray<SimpleNpcFlowData> flowList = FlowComponent.FlowList;
			if (flowList != null && flowList.Num() > 0)
			{
				MultiplyLogic = new SimpleNpcMultiplyLogic(FlowComponent);
				InitTriggerRange();
				CheckFlowRangeLogic();
			}
		}
	}

	private void InitTriggerRange()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		FFloatRange checkRange = FlowComponent.CheckRange;
		MinCheckDistanceSquared = checkRange.LowerBound.Value * checkRange.LowerBound.Value;
		MaxCheckDistanceSquared = checkRange.UpperBound.Value * checkRange.UpperBound.Value;
	}

	[AsyncStateMachine(typeof(_003CAddHeadView_003Ed__14))]
	public UniTask AddHeadView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddHeadView_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddHeadView_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowDialog(string text, float removeSeconds)
	{
		IconComponent?.SetDialogueText(text, removeSeconds);
	}

	public void HideDialog()
	{
		IconComponent?.HideDialogueText();
	}

	public bool TryPlayMontage(string montagePath)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (Target.Mesh == null)
		{
			return false;
		}
		if (Target.Mesh.AnimationMode == TEnumAsByte<EAnimationMode>.op_Implicit((EAnimationMode)1))
		{
			return false;
		}
		UAnimInstance animInstance = Target.Mesh.AnimScriptInstance;
		if (animInstance == null)
		{
			return false;
		}
		string montageResPathByName = GetMontageResPathByName(montagePath);
		if (!string.IsNullOrEmpty(montageResPathByName))
		{
			ResourceSystem.Instance.LoadAsync<UAnimMontage>(montageResPathByName, (Action<UAnimMontage, string>)((UAnimMontage? montageAsset, string _) =>
			{
				if (ObjectUtils.IsValid((UObject)(object)montageAsset) && animInstance != null)
				{
					TempMontageRemoveTime = ((UAnimSequenceBase)montageAsset).SequenceLength;
					animInstance.Montage_Play(montageAsset, 1f, (EMontagePlayReturnType)0, 0f, true);
				}
			}), 100, "js_undefined");
		}
		return false;
	}

	private void InitMontageResPath()
	{
		if (!string.IsNullOrEmpty(MontageResPath))
		{
			return;
		}
		UAnimInstance animScriptInstance = Target.Mesh.AnimScriptInstance;
		if (animScriptInstance != null)
		{
			string pathName = UKismetSystemLibrary.GetPathName((UObject)(object)animScriptInstance);
			if (!string.IsNullOrEmpty(pathName))
			{
				string text = pathName.Substring(0, pathName.LastIndexOf("/"));
				text = text.Substring(0, text.LastIndexOf("/"));
				List<string> list = new List<string>();
				list.Add(text);
				list.Add("/Montage");
				MontageResPath = string.Join("", list);
			}
		}
	}

	private string? GetMontageResPathByName(string montageName)
	{
		if (string.IsNullOrEmpty(montageName) || montageName.Contains("/"))
		{
			return montageName;
		}
		InitMontageResPath();
		if (!string.IsNullOrEmpty(MontageResPath))
		{
			return $"{MontageResPath}/{montageName}.{montageName}";
		}
		return null;
	}

	public void Tick(float deltaSeconds)
	{
		if (TempMontageRemoveTime > 0f)
		{
			TempMontageRemoveTime -= deltaSeconds;
			if (TempMontageRemoveTime < 0f)
			{
				StopMontage();
			}
		}
		if (MultiplyLogic != null)
		{
			CheckFlowRangeLogic();
			MultiplyLogic.Tick(deltaSeconds);
		}
	}

	public void StopMontage()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		TempMontageRemoveTime = 0f;
		if (Target != null && Target.Mesh != null && !(Target.Mesh.AnimationMode == TEnumAsByte<EAnimationMode>.op_Implicit((EAnimationMode)1)))
		{
			UAnimInstance animScriptInstance = Target.Mesh.AnimScriptInstance;
			if (animScriptInstance != null && animScriptInstance.IsAnyMontagePlaying())
			{
				animScriptInstance.Montage_Stop(0.3f, (UAnimMontage)null);
			}
		}
	}

	private void CheckFlowRangeLogic()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return;
		}
		FVectorDouble actorLocation = baseCharacter.CharacterActorComponent.ActorLocation;
		FVectorDouble value = SelfLocation.Value;
		double num = FVectorDouble.DistSquared2D(ref actorLocation, ref value);
		if (num < (double?)MinCheckDistanceSquared)
		{
			if (!IsEnter)
			{
				if (!MultiplyLogic.IsPlaying && !Target.IsHiding)
				{
					MultiplyLogic.StartFlow();
				}
				else
				{
					MultiplyLogic.IsPause = false;
				}
			}
			IsEnter = true;
		}
		else if (num < (double?)MaxCheckDistanceSquared)
		{
			IsEnter = false;
			MultiplyLogic.IsPause = true;
		}
		else
		{
			IsEnter = false;
			MultiplyLogic.IsPause = true;
			if (MultiplyLogic.IsPlaying)
			{
				MultiplyLogic.StopFlow();
			}
		}
	}

	public void FilterFlowWorldState()
	{
		MultiplyLogic?.FilterFlowWorldState();
	}

	public void ForceStopFlow()
	{
		IsEnter = false;
		SimpleNpcMultiplyLogic? multiplyLogic = MultiplyLogic;
		if (multiplyLogic != null && multiplyLogic.IsPlaying)
		{
			MultiplyLogic.StopFlow();
		}
	}

	public void Dispose()
	{
		Target = null;
		FlowComponent = null;
		MultiplyLogic = null;
		IconComponent?.Destroy();
	}

	public Vector GetSelfLocation()
	{
		return Target.SelfLocationProxy;
	}

	public UPrimitiveComponent? GetAttachToMeshComponent()
	{
		return (UPrimitiveComponent?)(object)Target.Mesh;
	}

	public string GetAttachToSocketName()
	{
		return NpcIconConfig.Instance.GetNpcIconSocketName();
	}

	public void GetAttachToLocation(Vector outVec)
	{
		float capsuleHalfHeight = Target.CapsuleCollision.CapsuleHalfHeight;
		Vector selfLocationProxy = Target.SelfLocationProxy;
		outVec.Set(selfLocationProxy.X, selfLocationProxy.Y, selfLocationProxy.Z + (double)capsuleHalfHeight);
	}

	public double GetAddOffsetZ()
	{
		return 0.0;
	}

	public bool IsShowNameInfo()
	{
		return false;
	}

	public bool IsShowQuestInfo()
	{
		return false;
	}

	public bool IsShowPlayerInfo()
	{
		return false;
	}

	public bool CanTick(float deltaTime)
	{
		return true;
	}

	public bool IsInHeadItemShowRange(double disSquared, double maxShowRangeDisSquared, double minShowRangeDisSquared)
	{
		if (disSquared < maxShowRangeDisSquared)
		{
			return disSquared > minShowRangeDisSquared;
		}
		return false;
	}

	public float GetDialogWorldScale3D()
	{
		return 0.5f;
	}

	public bool TryGetHeadStateFollowData(HeadStateFollowData outData)
	{
		return false;
	}
}
