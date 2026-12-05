using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateHideBattleUi.TsAnimNotifyStateHideBattleUi_C")]
public class TsAnimNotifyStateHideBattleUi : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private static readonly int[] PlayerInputLimitTagList;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateHideBattleUi.TsAnimNotifyStateHideBattleUi_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_需要额外显示的ui类型;

	private TArray<EBattleUIChild>? _需要额外显示的ui类型;

	private static int __PropertyOffset_IsHiding;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<EBattleUIChild> 需要额外显示的ui类型
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _需要额外显示的ui类型 ?? (_需要额外显示的ui类型 = new TArray<EBattleUIChild>(((UnrealObject)this).NativePtr + __PropertyOffset_需要额外显示的ui类型, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<EBattleUIChild>(需要额外显示的ui类型, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsHiding
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHiding);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHiding) = value;
		}
	}

	static TsAnimNotifyStateHideBattleUi()
	{
		PlayerInputLimitTagList = new int[12]
		{
			GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止移动"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止跳跃"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攀爬"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止闪避"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象1"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象2"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止锁定目标"],
			GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止瞄准开镜"]
		};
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateHideBattleUi) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		if (IsHiding)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MeshComp", (meshComp != null) ? ((UnrealUObject)meshComp).GetName() : null);
			buffer[1] = ("Animation", (animation != null) ? ((UnrealUObject)animation).GetName() : null);
			instance.Error((ELogModule)35, (ELogAuthor)36, "[TsAnimNotifyStateHideBattleUi]重复隐藏战斗UI", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter)
		{
			CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
			if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || !characterActorComponent.IsAutonomousProxy)
			{
				return false;
			}
			IsHiding = true;
			List<EBattleUiChild> list = new List<EBattleUiChild>();
			if (需要额外显示的ui类型 != null)
			{
				int num = 需要额外显示的ui类型.Num();
				list.EnsureCapacity(num);
				for (int i = 0; i < num; i++)
				{
					list.Add((EBattleUiChild)需要额外显示的ui类型.Get(i));
				}
			}
			BattleUiModel.Instance.ChildViewData?.HideBattleView(EBattleUiVisibleReason.ANS, list);
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent != null)
			{
				int[] playerInputLimitTagList = PlayerInputLimitTagList;
				foreach (int value in playerInputLimitTagList)
				{
					baseTagComponent.AddTag(value);
				}
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("MeshComp", (meshComp != null) ? ((UnrealUObject)meshComp).GetName() : null);
			buffer2[1] = ("Animation", (animation != null) ? ((UnrealUObject)animation).GetName() : null);
			instance2.Warn((ELogModule)35, (ELogAuthor)36, "[TsAnimNotifyStateHideBattleUi]开始隐藏战斗UI", (ReadOnlySpan<(string, object)>)buffer2);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateHideBattleUi) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		if (!IsHiding)
		{
			return false;
		}
		IsHiding = false;
		if (((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter tsBaseCharacter)
		{
			CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid && characterActorComponent.IsAutonomousProxy)
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				BaseTagComponent baseTagComponent = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
				if (baseTagComponent != null)
				{
					int[] playerInputLimitTagList = PlayerInputLimitTagList;
					foreach (int value in playerInputLimitTagList)
					{
						baseTagComponent.RemoveTag(value);
					}
				}
			}
		}
		BattleUiModel.Instance.ChildViewData?.ShowBattleView(EBattleUiVisibleReason.ANS);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("MeshComp", (meshComp != null) ? ((UnrealUObject)meshComp).GetName() : null);
		buffer[1] = ("Animation", (animation != null) ? ((UnrealUObject)animation).GetName() : null);
		instance.Warn((ELogModule)35, (ELogAuthor)36, "[TsAnimNotifyStateHideBattleUi]结束隐藏战斗UI", (ReadOnlySpan<(string, object)>)buffer);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateHideBattleUi) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "隐藏战斗UI";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateHideBattleUi.TsAnimNotifyStateHideBattleUi_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateHideBattleUi()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateHideBattleUi(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateHideBattleUi(nint NativeObjectPtr)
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
