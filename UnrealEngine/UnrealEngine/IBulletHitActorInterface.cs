using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayInterface.BulletHitActorInterface")]
public interface IBulletHitActorInterface : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnBulletHit_FunctionParams
	{
		[FieldOffset(0)]
		public int BulletEntityId;

		[FieldOffset(8)]
		public FVectorDouble HitPoint;
	}

	const string __ObjectPath = "/Script/KuroGameplayInterface.BulletHitActorInterface";

	int InterfaceOffset();

	[SkipLocalsInit]
	unsafe void OnBulletHit(int BulletEntityId, in FVectorDouble HitPoint)
	{
		__OnBulletHit_FunctionParams* ptr = (__OnBulletHit_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IBulletHitActorInterface_ReflectionImplementationFields.__OnBulletHit_NativeFunctionPtr, ptr);
		ptr->BulletEntityId = BulletEntityId;
		ptr->HitPoint = HitPoint;
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, IBulletHitActorInterface_ReflectionImplementationFields.__OnBulletHit_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	protected unsafe void OnBulletHit_Implementation(int BulletEntityId, in FVectorDouble HitPoint)
	{
		__OnBulletHit_FunctionParams* ptr = (__OnBulletHit_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IBulletHitActorInterface_ReflectionImplementationFields.__OnBulletHit_NativeFunctionPtr, ptr);
		ptr->BulletEntityId = BulletEntityId;
		ptr->HitPoint = HitPoint;
		UnrealReflectionUtils.CallUFunction(NativePtr, IBulletHitActorInterface_ReflectionImplementationFields.__OnBulletHit_NativeFunctionPtr, ptr);
	}
}
