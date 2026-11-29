using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateConcomitantInherit.TsAnimNotifyStateConcomitantInherit_C")]
public class TsAnimNotifyStateConcomitantInherit : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateConcomitantInherit.TsAnimNotifyStateConcomitantInherit_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_技能打断;

	private static int __PropertyOffset_受击打断;

	private static int __PropertyOffset_其他打断;

	private static int __PropertyOffset_技能Id;

	private TArray<long>? _技能Id;

	private static int __PropertyOffset_开始特效;

	private static int __PropertyOffset_结束特效;

	private static int __PropertyOffset_持续时间类型;

	private static int __PropertyOffset_持续时间;

	private static int __PropertyOffset_伴生物编号;

	private static int __PropertyOffset_BuffId;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 技能打断
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能打断);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能打断) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 受击打断
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击打断);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击打断) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 其他打断
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_其他打断);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_其他打断) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<long> 技能Id
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _技能Id ?? (_技能Id = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_技能Id, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe long 开始特效
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_开始特效);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_开始特效) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe long 结束特效
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_结束特效);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_结束特效) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EConcomitantDurationType 持续时间类型
	{
		get
		{
			return *(EConcomitantDurationType*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间类型);
		}
		set
		{
			*(EConcomitantDurationType*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间类型) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 持续时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int 伴生物编号
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_伴生物编号);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_伴生物编号) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe long BuffId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffId) = value;
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateConcomitantInherit) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter)
		{
			object obj;
			if (tsBaseCharacter == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
				obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			}
			Entity val = (Entity)obj;
			if (val == null)
			{
				return false;
			}
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, val, "TsAnimNotifyStateConcomitantInherit K2_NotifyBegin", default(ReadOnlySpan<(string, object)>));
			long? num = val.GetComponent<CreatureDataComponent>()?.GetSummonerId();
			if (num.HasValue && num.Value != 0L)
			{
				return false;
			}
			CharacterFollowComponent component = val.GetComponent<CharacterFollowComponent>();
			long? preMessage = val.GetComponent<CharacterBuffComponent>()?.CreateAnimNotifyContent(((UnrealUObject)animation).GetName(), ((UKuroAnimNotifyState)this).exportIndex);
			List<long> list = new List<long>();
			if (list != null)
			{
				for (int i = 0; i < 技能Id.Num(); i++)
				{
					list.Add(技能Id.Get(i));
				}
			}
			component?.ListenConcomitantInherit(new IConcomitantInheritContext
			{
				SkillInterrupt = 技能打断,
				HitInterrupt = 受击打断,
				OtherInterrupt = 其他打断,
				NewSkillIds = list,
				SkillId = null,
				ConcomitantDurationType = 持续时间类型,
				Duration = 持续时间,
				StartCue = 开始特效,
				EndCue = 结束特效,
				SummonIndex = 伴生物编号,
				BuffId = BuffId,
				PreMessage = preMessage
			});
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateConcomitantInherit) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		Entity val = null;
		if (owner is TsBaseCharacter tsBaseCharacter)
		{
			object obj;
			if (tsBaseCharacter == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
				obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			}
			val = (Entity)obj;
		}
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, val, "TsAnimNotifyStateConcomitantInherit K2_NotifyEnd", default(ReadOnlySpan<(string, object)>));
		long? num = ((val == null) ? ((long?)null) : val.GetComponent<CreatureDataComponent>()?.GetSummonerId());
		if (!num.HasValue || num.Value == 0L)
		{
			((val != null) ? val.GetComponent<CharacterFollowComponent>() : null)?.RemoveListenConcomitantInherit();
		}
		else if (持续时间类型 == EConcomitantDurationType.帧事件结束时消失)
		{
			WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(num.Value)?.Entity;
			((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterFollowComponent>() : null)?.EndConcomitantInherit(伴生物编号);
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateConcomitantInherit) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "技能打断时召唤伴生物继承技能";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateConcomitantInherit.TsAnimNotifyStateConcomitantInherit_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateConcomitantInherit()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateConcomitantInherit(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateConcomitantInherit(nint NativeObjectPtr)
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
