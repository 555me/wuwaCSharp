using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Qte;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte.SCommonQte")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQte : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte.SCommonQte";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Desc;

	internal static int __PropertyOffset_BaseConfig;

	private SCommonQte_Base? _BaseConfig;

	internal static int __PropertyOffset_ExtraConfig;

	private SCommonQte_Extra? _ExtraConfig;

	internal static int __PropertyOffset_AudioConfig;

	private SCommonQte_Audio? _AudioConfig;

	public unsafe string Desc
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Desc));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Desc), value);
		}
	}

	public SCommonQte_Base BaseConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BaseConfig ?? (_BaseConfig = new SCommonQte_Base(((UnrealObject)this).NativePtr + __PropertyOffset_BaseConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_Base.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BaseConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCommonQte_Extra ExtraConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ExtraConfig ?? (_ExtraConfig = new SCommonQte_Extra(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_Extra.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ExtraConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCommonQte_Audio AudioConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AudioConfig ?? (_AudioConfig = new SCommonQte_Audio(((UnrealObject)this).NativePtr + __PropertyOffset_AudioConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_Audio.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AudioConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte.SCommonQte", ref _ScriptStructPtr));
	}

	public SCommonQte()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQte(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQte(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte(Pointer, MemoryOwner);
	}
}
