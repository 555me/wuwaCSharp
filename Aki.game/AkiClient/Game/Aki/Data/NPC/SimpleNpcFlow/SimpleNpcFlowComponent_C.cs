using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.NPC.SimpleNpcFlow;

[UnrealObjectPath("/Game/Aki/Data/NPC/SimpleNpcFlow/SimpleNpcFlowComponent.SimpleNpcFlowComponent_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SimpleNpcFlowComponent_C : UActorComponent, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/NPC/SimpleNpcFlow/SimpleNpcFlowComponent.SimpleNpcFlowComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NpcList;

	private TArray<TsSimpleNpc>? _NpcList;

	internal static int __PropertyOffset_FlowList;

	private TArray<SimpleNpcFlowData>? _FlowList;

	internal static int __PropertyOffset_CheckRange;

	public TArray<TsSimpleNpc> NpcList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NpcList ?? (_NpcList = new TArray<TsSimpleNpc>(((UnrealObject)this).NativePtr + __PropertyOffset_NpcList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TsSimpleNpc>(NpcList, value);
		}
	}

	public TArray<SimpleNpcFlowData> FlowList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FlowList ?? (_FlowList = new TArray<SimpleNpcFlowData>(((UnrealObject)this).NativePtr + __PropertyOffset_FlowList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SimpleNpcFlowData>(FlowList, value);
		}
	}

	public unsafe FFloatRange CheckRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckRange), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/NPC/SimpleNpcFlow/SimpleNpcFlowComponent.SimpleNpcFlowComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public SimpleNpcFlowComponent_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public SimpleNpcFlowComponent_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected SimpleNpcFlowComponent_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
