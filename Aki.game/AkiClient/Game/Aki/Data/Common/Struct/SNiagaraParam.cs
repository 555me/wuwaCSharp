using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Common.Struct;

[UnrealObjectPath("/Game/Aki/Data/Common/Struct/SNiagaraParam.SNiagaraParam")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SNiagaraParam : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Common/Struct/SNiagaraParam.SNiagaraParam";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ID;

	internal static int __PropertyOffset_FloatParameters;

	private TMap<FName, FKuroCurveFloat>? _FloatParameters;

	internal static int __PropertyOffset_ColorParameters;

	private TMap<FName, FKuroCurveLinearColor>? _ColorParameters;

	internal static int __PropertyOffset_VectorParameters;

	private TMap<FName, FKuroCurveVector>? _VectorParameters;

	internal static int __PropertyOffset_StartTime;

	internal static int __PropertyOffset_LoopTime;

	internal static int __PropertyOffset_EndTime;

	internal static int __PropertyOffset_ManualLifeTime;

	public unsafe int ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID) = value;
		}
	}

	public TMap<FName, FKuroCurveFloat> FloatParameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FloatParameters ?? (_FloatParameters = new TMap<FName, FKuroCurveFloat>(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameters, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FKuroCurveFloat>(FloatParameters, value);
		}
	}

	public TMap<FName, FKuroCurveLinearColor> ColorParameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ColorParameters ?? (_ColorParameters = new TMap<FName, FKuroCurveLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_ColorParameters, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FKuroCurveLinearColor>(ColorParameters, value);
		}
	}

	public TMap<FName, FKuroCurveVector> VectorParameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _VectorParameters ?? (_VectorParameters = new TMap<FName, FKuroCurveVector>(((UnrealObject)this).NativePtr + __PropertyOffset_VectorParameters, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FKuroCurveVector>(VectorParameters, value);
		}
	}

	public unsafe float StartTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTime) = value;
		}
	}

	public unsafe float LoopTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTime) = value;
		}
	}

	public unsafe float EndTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndTime) = value;
		}
	}

	public unsafe float ManualLifeTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ManualLifeTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ManualLifeTime) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Common/Struct/SNiagaraParam.SNiagaraParam", ref _ScriptStructPtr));
	}

	public SNiagaraParam()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SNiagaraParam(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SNiagaraParam(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SNiagaraParam(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SNiagaraParam(Pointer, MemoryOwner);
	}
}
