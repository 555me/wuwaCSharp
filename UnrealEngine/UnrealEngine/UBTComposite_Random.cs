#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAI.BTComposite_Random")]
[UnrealStructLayout(216, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 216)]
public class UBTComposite_Random : UBTCompositeNode, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAI.BTComposite_Random";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Weights;

	private TArray<int>? _Weights;

	internal static int __PropertyOffset_WeightIncrements;

	private TArray<int>? _WeightIncrements;

	internal static int __PropertyOffset_ResetTime;

	internal static int __PropertyOffset_Key;

	public TArray<int> Weights
	{
		get
		{
			FastCheckIsValid();
			return _Weights ?? (_Weights = new TArray<int>(NativePtr + __PropertyOffset_Weights, this));
		}
		set
		{
			Weights.CopyAssign(value);
		}
	}

	public TArray<int> WeightIncrements
	{
		get
		{
			FastCheckIsValid();
			return _WeightIncrements ?? (_WeightIncrements = new TArray<int>(NativePtr + __PropertyOffset_WeightIncrements, this));
		}
		set
		{
			WeightIncrements.CopyAssign(value);
		}
	}

	public unsafe float ResetTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ResetTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ResetTime) = value;
		}
	}

	public unsafe FName Key
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Key);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Key) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBTComposite_Random()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBTComposite_Random(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBTComposite_Random()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAI.BTComposite_Random");
	}

	protected UBTComposite_Random(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
