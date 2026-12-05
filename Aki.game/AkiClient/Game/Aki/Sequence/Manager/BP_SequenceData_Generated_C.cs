using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Manager;

[UnrealObjectPath("/Game/Aki/Sequence/Manager/BP_SequenceData_Generated.BP_SequenceData_Generated_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SequenceData_Generated_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Sequence/Manager/BP_SequenceData_Generated.BP_SequenceData_Generated_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KeyFrames;

	private TArray<SSequencesKeyFrames>? _KeyFrames;

	internal static int __PropertyOffset_FinalPos;

	private TArray<FTransform>? _FinalPos;

	internal static int __PropertyOffset_BindingBP;

	private TArray<TSubclassOf<AActor>>? _BindingBP;

	internal static int __PropertyOffset_IsFadeEnd;

	private TArray<bool>? _IsFadeEnd;

	internal static int __PropertyOffset_BlendInTag;

	internal static int __PropertyOffset_BlendInTags;

	private TArray<FName>? _BlendInTags;

	internal static int __PropertyOffset_BlendOutTag;

	internal static int __PropertyOffset_BlendOutTags;

	private TArray<FName>? _BlendOutTags;

	internal static int __PropertyOffset_PreloadUiArray;

	private TArray<string>? _PreloadUiArray;

	internal static int __PropertyOffset_IsCustomizedFinalPos;

	internal static int __PropertyOffset_MalePlayerBP;

	internal static int __PropertyOffset_FemalePlayerBP;

	internal static int __PropertyOffset_MaleMesh;

	internal static int __PropertyOffset_FemaleMesh;

	internal static int __PropertyOffset_QteId;

	private TArray<int>? _QteId;

	internal static int __PropertyOffset_ActorRefs;

	private TArray<FSoftObjectPath>? _ActorRefs;

	internal static int __PropertyOffset_PreStreamSeqIndices;

	private TArray<int>? _PreStreamSeqIndices;

	internal static int __PropertyOffset_PreStreamFrames;

	private TArray<int>? _PreStreamFrames;

	internal static int __PropertyOffset_PreStreamLocations;

	private TArray<FVector>? _PreStreamLocations;

	public TArray<SSequencesKeyFrames> KeyFrames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _KeyFrames ?? (_KeyFrames = new TArray<SSequencesKeyFrames>(((UnrealObject)this).NativePtr + __PropertyOffset_KeyFrames, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSequencesKeyFrames>(KeyFrames, value);
		}
	}

	public TArray<FTransform> FinalPos
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FinalPos ?? (_FinalPos = new TArray<FTransform>(((UnrealObject)this).NativePtr + __PropertyOffset_FinalPos, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FTransform>(FinalPos, value);
		}
	}

	public TArray<TSubclassOf<AActor>> BindingBP
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BindingBP ?? (_BindingBP = new TArray<TSubclassOf<AActor>>(((UnrealObject)this).NativePtr + __PropertyOffset_BindingBP, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSubclassOf<AActor>>(BindingBP, value);
		}
	}

	public TArray<bool> IsFadeEnd
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _IsFadeEnd ?? (_IsFadeEnd = new TArray<bool>(((UnrealObject)this).NativePtr + __PropertyOffset_IsFadeEnd, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<bool>(IsFadeEnd, value);
		}
	}

	public unsafe FName BlendInTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTag), value);
		}
	}

	public TArray<FName> BlendInTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BlendInTags ?? (_BlendInTags = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTags, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(BlendInTags, value);
		}
	}

	public unsafe FName BlendOutTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTag), value);
		}
	}

	public TArray<FName> BlendOutTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BlendOutTags ?? (_BlendOutTags = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTags, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(BlendOutTags, value);
		}
	}

	public TArray<string> PreloadUiArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PreloadUiArray ?? (_PreloadUiArray = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_PreloadUiArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(PreloadUiArray, value);
		}
	}

	public unsafe bool IsCustomizedFinalPos
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCustomizedFinalPos);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCustomizedFinalPos) = value;
		}
	}

	public TSoftClassPtr<AActor> MalePlayerBP
	{
		get
		{
			return new TSoftClassPtr<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_MalePlayerBP, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MalePlayerBP, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<AActor> FemalePlayerBP
	{
		get
		{
			return new TSoftClassPtr<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_FemalePlayerBP, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_FemalePlayerBP, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<USkeletalMesh> MaleMesh
	{
		get
		{
			return new TSoftObjectPtr<USkeletalMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_MaleMesh, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MaleMesh, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<USkeletalMesh> FemaleMesh
	{
		get
		{
			return new TSoftObjectPtr<USkeletalMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_FemaleMesh, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_FemaleMesh, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TArray<int> QteId
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _QteId ?? (_QteId = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_QteId, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(QteId, value);
		}
	}

	public TArray<FSoftObjectPath> ActorRefs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ActorRefs ?? (_ActorRefs = new TArray<FSoftObjectPath>(((UnrealObject)this).NativePtr + __PropertyOffset_ActorRefs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FSoftObjectPath>(ActorRefs, value);
		}
	}

	public TArray<int> PreStreamSeqIndices
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PreStreamSeqIndices ?? (_PreStreamSeqIndices = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_PreStreamSeqIndices, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(PreStreamSeqIndices, value);
		}
	}

	public TArray<int> PreStreamFrames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PreStreamFrames ?? (_PreStreamFrames = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_PreStreamFrames, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(PreStreamFrames, value);
		}
	}

	public TArray<FVector> PreStreamLocations
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PreStreamLocations ?? (_PreStreamLocations = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_PreStreamLocations, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(PreStreamLocations, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Manager/BP_SequenceData_Generated.BP_SequenceData_Generated_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SequenceData_Generated_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SequenceData_Generated_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SequenceData_Generated_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
