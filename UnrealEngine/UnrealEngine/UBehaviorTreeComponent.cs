#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BehaviorTreeComponent")]
[UnrealStructLayout(1088, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1088)]
public class UBehaviorTreeComponent : UBrainComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BehaviorTreeComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NodeInstances;

	private TArray<UBTNode>? _NodeInstances;

	internal static int __PropertyOffset_DefaultBehaviorTreeAsset;

	public TArray<UBTNode> NodeInstances
	{
		get
		{
			FastCheckIsValid();
			return _NodeInstances ?? (_NodeInstances = new TArray<UBTNode>(NativePtr + __PropertyOffset_NodeInstances, this));
		}
		set
		{
			NodeInstances.CopyAssign(value);
		}
	}

	public unsafe UBehaviorTree? DefaultBehaviorTreeAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBehaviorTree>((void**)(NativePtr + __PropertyOffset_DefaultBehaviorTreeAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultBehaviorTreeAsset), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBehaviorTreeComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBehaviorTreeComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetDynamicSubtree(FGameplayTag InjectTag, UBehaviorTree? BehaviorAsset)
	{
		__SetDynamicSubtree_Internal(NativePtr, InjectTag, BehaviorAsset?.NativePtr ?? IntPtr.Zero);
	}

	public float GetTagCooldownEndTime(FGameplayTag CooldownTag)
	{
		return __GetTagCooldownEndTime_Internal(NativePtr, CooldownTag);
	}

	public void AddCooldownTagDuration(FGameplayTag CooldownTag, float CooldownDuration, bool bAddToExistingDuration)
	{
		__AddCooldownTagDuration_Internal(NativePtr, CooldownTag, CooldownDuration, bAddToExistingDuration);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDynamicSubtree_Internal(nint @this, FGameplayTag InjectTag, nint BehaviorAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTagCooldownEndTime_Internal(nint @this, FGameplayTag CooldownTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddCooldownTagDuration_Internal(nint @this, FGameplayTag CooldownTag, float CooldownDuration, bool bAddToExistingDuration);

	static UBehaviorTreeComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BehaviorTreeComponent");
	}

	protected UBehaviorTreeComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
