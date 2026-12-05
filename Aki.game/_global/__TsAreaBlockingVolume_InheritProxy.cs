using UnrealEngine;
using UnrealEngine.Utils;

public class __TsAreaBlockingVolume_InheritProxy : TsAreaBlockingVolume
{
	public __TsAreaBlockingVolume_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsAreaBlockingVolume.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsAreaBlockingVolume_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_NotifyEnterArea_Implementation()
	{
		NotifyEnterArea_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveHit_Implementation(__ReceiveHit_FunctionParams* __Params)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UPrimitiveComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__ReceiveHit_FunctionParams)__Params).MyComp);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__ReceiveHit_FunctionParams)__Params).Other);
		UPrimitiveComponent orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__ReceiveHit_FunctionParams)__Params).OtherComp);
		FHitResult hit = new FHitResult((nint)(&((__ReceiveHit_FunctionParams)__Params).Hit), true, true);
		ReceiveHit_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, orCreateUObjectByNativePointer3, ((__ReceiveHit_FunctionParams)__Params).bSelfMoved, ((__ReceiveHit_FunctionParams)__Params).HitLocation, ((__ReceiveHit_FunctionParams)__Params).HitNormal, ((__ReceiveHit_FunctionParams)__Params).NormalImpulse, in hit);
	}
}
