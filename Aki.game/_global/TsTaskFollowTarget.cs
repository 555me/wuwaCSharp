using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowTarget.TsTaskFollowTarget_C")]
public class TsTaskFollowTarget : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPath_FunctionParams
	{
		[FieldOffset(0)]
		public nint ownerController;

		[FieldOffset(8)]
		public nint controlledPawn;
	}

	private const float NAVIGATION_COMPLETE_DISTANCE = 10f;

	private CharacterActorComponent? Source;

	private List<Vector>? NavigationPath;

	private double NavigationEndTime;

	private bool FoundPath;

	private int CurrentNavigationIndex;

	protected double BeginTime;

	protected bool IsHas;

	private bool IsInitTsVariables;

	private float TsAngle;

	private float TsLength;

	private float TsSpeed;

	private float TsStandSpeed;

	private float TsRadius;

	private float TsNavigationRadius;

	private double TsMaxNavigationMillisecond;

	private string TsFollowPointName = "";

	private bool TsIsShowCube;

	private List<FGameplayTag>? TsTags;

	private float TsWaitTime;

	private string TsBeginTimeName = "";

	private string TsIsHasName = "";

	private bool TsIsInTag;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowTarget.TsTaskFollowTarget_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Angle;

	private static int __PropertyOffset_Length;

	private static int __PropertyOffset_Speed;

	private static int __PropertyOffset_StandSpeed;

	private static int __PropertyOffset_Radius;

	private static int __PropertyOffset_NavigationRadius;

	private static int __PropertyOffset_MaxNavigationMillisecond;

	private static int __PropertyOffset_FollowPointName;

	private static int __PropertyOffset_IsShowCube;

	private static int __PropertyOffset_Tags;

	private TArray<FGameplayTag>? _Tags;

	private static int __PropertyOffset_WaitTimeName;

	private static int __PropertyOffset_WaitTime;

	private static int __PropertyOffset_BeginTimeName;

	private static int __PropertyOffset_IsHasName;

	private static int __PropertyOffset_IsInTag;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Angle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Length
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Length);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Length) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Speed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float StandSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Radius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float NavigationRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxNavigationMillisecond
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxNavigationMillisecond);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxNavigationMillisecond) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string FollowPointName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowPointName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowPointName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsShowCube
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowCube);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowCube) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FGameplayTag> Tags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Tags ?? (_Tags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_Tags, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(Tags, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string WaitTimeName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitTimeName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitTimeName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float WaitTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BeginTimeName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginTimeName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginTimeName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string IsHasName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHasName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHasName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsInTag
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInTag);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInTag) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsAngle = Angle;
			TsLength = Length;
			TsSpeed = Speed;
			TsStandSpeed = StandSpeed;
			TsRadius = Radius;
			TsNavigationRadius = NavigationRadius;
			TsMaxNavigationMillisecond = MaxNavigationMillisecond;
			TsFollowPointName = FollowPointName;
			TsIsShowCube = IsShowCube;
			TsTags = new List<FGameplayTag>();
			int i = 0;
			for (int count = Tags.Count; i < count; i++)
			{
				TsTags.Add(Tags.Get(i));
			}
			TsWaitTime = WaitTime;
			TsBeginTimeName = BeginTimeName;
			TsIsHasName = IsHasName;
			TsIsInTag = IsInTag;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskFollowTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveExecuteAI_Implementation(ownerController, controlledPawn);
			return;
		}
		__ReceiveExecuteAI_FunctionParams* ptr = (__ReceiveExecuteAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveExecuteAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveExecuteAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveExecuteAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		InitTsVariables();
		GetPath(ownerController, controlledPawn);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskFollowTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveTickAI_Implementation(ownerController, controlledPawn, deltaSeconds);
			return;
		}
		__ReceiveTickAI_FunctionParams* ptr = (__ReceiveTickAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTickAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTickAI_Implementation(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		DelayDie(ownerController);
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (((EntityComponent)charActorComp).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ZeroVectorProxy));
			OnClear();
			return;
		}
		GetPath(ownerController, controlledPawn);
		if (!FoundPath)
		{
			return;
		}
		if (Time.Instance.WorldTime > NavigationEndTime)
		{
			Finish(bSuccess: false);
			return;
		}
		Vector val = Vector.Create((IVector)(object)NavigationPath[CurrentNavigationIndex]);
		val.Subtraction(charActorComp.ActorLocationProxy, val);
		val.Z = 0.0;
		double num = val.Size();
		TsBaseCharacter obj = charActorComp.Owner as TsBaseCharacter;
		float? num2;
		if (obj == null)
		{
			num2 = null;
		}
		else
		{
			UPawnMovementComponent movementComponent = ((APawn)obj).GetMovementComponent();
			if (movementComponent == null)
			{
				num2 = null;
			}
			else
			{
				FVector velocity = ((UMovementComponent)movementComponent).Velocity;
				num2 = velocity.Size();
			}
		}
		float? num3 = num2;
		float valueOrDefault = num3.GetValueOrDefault();
		float num4 = ((TsSpeed != 0f) ? TsSpeed : 1f) * ((float)Math.PI / 180f);
		float num5 = valueOrDefault / num4 + 10f;
		if (num < (double)num5)
		{
			CurrentNavigationIndex++;
			if (CurrentNavigationIndex == NavigationPath.Count)
			{
				Finish(bSuccess: true);
				return;
			}
		}
		val.DivisionEqual(num);
		charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(val), clearGravityDirect: true);
		AiControllerLibrary.TurnToDirect(charActorComp, val, TsSpeed);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void GetPath(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskFollowTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetPath"), StaticClass(), ref num, ref num2))
		{
			GetPath_Implementation(ownerController, controlledPawn);
			return;
		}
		__GetPath_FunctionParams* ptr = (__GetPath_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->ownerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		ptr->controlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void GetPath_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		UClassStackOnlyPtr val;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		CreatureDataComponent creatureDataComponent = ((EntityComponent)charActorComp).Entity.CheckGetComponent<CreatureDataComponent>();
		int entityId = CreatureModel.Instance.GetEntityId(creatureDataComponent.GetSummonerId());
		if (entityId != 0)
		{
			Source = CharacterController.Instance.GetCharacterActorComponentById(entityId);
			Vector val2 = Vector.Create();
			Source.ActorForwardProxy.RotateAngleAxis((double)TsAngle, Vector.UpVectorProxy, val2);
			val2.Normalize(0.0001);
			val2.Multiply((double)TsLength, val2);
			val2.Addition(Source.ActorLocationProxy, val2);
			int num = 5;
			int num2 = 156;
			if (TsIsShowCube)
			{
				FVectorDouble val3 = val2.ToUeVector(false);
				DrawCube(new FTransformDouble(ref val3), num, num2);
			}
			double num3 = Vector.DistSquared(val2, charActorComp.ActorLocationProxy);
			if (TsIsShowCube)
			{
				num2 = 0;
				FVectorDouble val3 = charActorComp.ActorLocation;
				DrawCube(new FTransformDouble(ref val3), num, 0f);
			}
			if (num3 > (double)(TsNavigationRadius * TsNavigationRadius) || ((EntityComponent)charActorComp).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.行走"]))
			{
				if (NavigationPath == null)
				{
					NavigationPath = new List<Vector>();
				}
				NavigationPath.Clear();
				if (num3 <= (double)(TsRadius * TsRadius))
				{
					BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, "FollowIsCanInput", value: true);
					((EntityComponent)charActorComp).Entity.CheckGetComponent<CharacterUnifiedStateComponent>().SetMoveState(ECharMoveState.Stand);
					OnClear();
					return;
				}
				FoundPath = AiControllerLibrary.NavigationFindPath((UObject)(object)ownerController, charActorComp.ActorLocation, val2.ToUeVector(false), NavigationPath);
				if (NavigationPath.Count > 0)
				{
					BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsFollowPointName, (float)NavigationPath[NavigationPath.Count - 1].X, (float)NavigationPath[NavigationPath.Count - 1].Y, (float)NavigationPath[NavigationPath.Count - 1].Z);
				}
				CurrentNavigationIndex = 1;
				NavigationEndTime = Time.Instance.WorldTime + TsMaxNavigationMillisecond;
				((EntityComponent)charActorComp).Entity.CheckGetComponent<CharacterUnifiedStateComponent>().SetMoveState(ECharMoveState.Walk);
				BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, "FollowIsCanInput", value: false);
			}
			if (num3 <= (double)(TsRadius * TsRadius) && ((EntityComponent)charActorComp).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.站立"]))
			{
				AiControllerLibrary.TurnToDirect(charActorComp, Source.ActorForwardProxy, TsStandSpeed);
			}
		}
		else
		{
			Log instance2 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference2 = ("Type", val.GetName());
			instance2.Error((ELogModule)27, (ELogAuthor)23, "没有召唤Source对象 或者没有setRole", new ReadOnlySpan<(string, object)>(in reference2));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
	}

	private bool DelayDie(AAIController? ownerController)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (!(ownerController is TsAiController tsAiController))
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)23, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		CharacterActorComponent charActorComp = tsAiController.AiController.CharActorComp;
		if (charActorComp == null)
		{
			return false;
		}
		CreatureDataComponent creatureDataComponent = ((EntityComponent)charActorComp).Entity.CheckGetComponent<CreatureDataComponent>();
		int entityId = CreatureModel.Instance.GetEntityId(creatureDataComponent.GetSummonerId());
		IsHas = BlackboardController.Instance.GetBooleanValueByEntity(((ObjectBase)((EntityComponent)tsAiController.AiController.CharAiDesignComp).Entity).Id, TsIsHasName) == true;
		if (Source == null && entityId != 0)
		{
			Source = CharacterController.Instance.GetCharacterActorComponentById(entityId);
		}
		if (Source == null)
		{
			return false;
		}
		bool flag = false;
		foreach (FGameplayTag tsTag in TsTags)
		{
			bool flag2 = ((EntityComponent)Source).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagExtensions.TagId(tsTag));
			if ((TsIsInTag & flag2) || (!TsIsInTag && !flag2))
			{
				if (!IsHas)
				{
					BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)((EntityComponent)tsAiController.AiController.CharAiDesignComp).Entity).Id, TsBeginTimeName, (int)Time.Instance.WorldTime);
					BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)tsAiController.AiController.CharAiDesignComp).Entity).Id, TsIsHasName, value: true);
					IsHas = true;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)tsAiController.AiController.CharAiDesignComp).Entity).Id, TsIsHasName, value: false);
			return false;
		}
		int? num = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)((EntityComponent)tsAiController.AiController.CharAiDesignComp).Entity).Id, TsBeginTimeName);
		num = (int)(Time.Instance.WorldTime - (double?)((num != 0) ? num : new int?(0))).Value;
		if ((float?)num >= TsWaitTime)
		{
			if (entityId != 0 && CharacterController.Instance.GetCharacterActorComponentById(entityId) != null)
			{
				EventSystem.Instance.Emit(EEventName.OnClearFollowData, ((ObjectBase)((EntityComponent)tsAiController.AiController.CharAiDesignComp).Entity).Id);
			}
			return true;
		}
		return false;
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			AiControllerLibrary.ClearInput(tsAiController);
		}
		NavigationPath = null;
		Source = null;
		FoundPath = false;
	}

	protected void DrawCube(Nullable transform, float duration, float colorValue)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (transform.HasValue)
		{
			FTransformDouble value = transform.Value;
			FLinearColor val = new FLinearColor(colorValue, colorValue, colorValue, colorValue);
			FVectorDouble location = value.GetLocation();
			FVector val2 = new FVector(10f, 10f, 10f);
			FVectorDouble val3 = new FVectorDouble((double)val2.X * 0.5, (double)val2.Y * 0.5, (double)val2.Z * 0.5);
			FRotator val4 = value.Rotator();
			float num = 30f;
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, location, val3, val, val4, duration, num);
			FVectorDouble val5 = UKismetMathLibrary.D_TransformLocation(ref value, new FVectorDouble(0.5, 0.5, 0.5));
			FVectorDouble val6 = UKismetMathLibrary.D_TransformLocation(ref value, new FVectorDouble(-0.5, -0.5, -0.5));
			float num2 = 15f;
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val5, val6, val, duration, num2);
			FVectorDouble val7 = UKismetMathLibrary.D_TransformLocation(ref value, new FVectorDouble(0.5, -0.5, 0.5));
			FVectorDouble val8 = UKismetMathLibrary.D_TransformLocation(ref value, new FVectorDouble(-0.5, 0.5, 0.5));
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val7, val8, val, duration, num2);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowTarget.TsTaskFollowTarget_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFollowTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFollowTarget(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFollowTarget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe virtual void __CPPCALL_GetPath_Implementation(__GetPath_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(__Params->ownerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__Params->controlledPawn);
		GetPath_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
