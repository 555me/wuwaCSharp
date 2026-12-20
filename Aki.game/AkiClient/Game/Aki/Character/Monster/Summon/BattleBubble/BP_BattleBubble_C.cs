using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Monster.Summon.BattleBubble;

[UnrealObjectPath("/Game/Aki/Character/Monster/Summon/BattleBubble/BP_BattleBubble.BP_BattleBubble_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_BattleBubble_C : __TsBaseCharacter_InheritProxy, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/Character/Monster/Summon/BattleBubble/BP_BattleBubble.BP_BattleBubble_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CameraIgnoreChangeMaxTime;

	internal static int __PropertyOffset_CameraLeaveToleranceDistance;

	public unsafe float CameraIgnoreChangeMaxTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraIgnoreChangeMaxTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraIgnoreChangeMaxTime) = value;
		}
	}

	public unsafe float CameraLeaveToleranceDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLeaveToleranceDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLeaveToleranceDistance) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Monster/Summon/BattleBubble/BP_BattleBubble.BP_BattleBubble_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_BattleBubble_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_BattleBubble_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_BattleBubble_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
