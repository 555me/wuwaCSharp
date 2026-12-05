using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.Giant;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/Giant/BP_GiantSystem.BP_GiantSystem_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_GiantSystem_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/Giant/BP_GiantSystem.BP_GiantSystem_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GiantActorClass;

	internal static int __PropertyOffset_GiantActorTransform;

	internal static int __PropertyOffset_SpecialBaseIdles;

	private TMap<int, FName>? _SpecialBaseIdles;

	internal static int __PropertyOffset_RestLoopAnimSwitchTime;

	internal static int __PropertyOffset_MainViewPicSwitchInterval;

	internal static int __PropertyOffset_InteractMarkId;

	internal static int __PropertyOffset_HelpId;

	internal static int __PropertyOffset_TipsKeyPreMainlineWholeLock;

	internal static int __PropertyOffset_TipsKeyHighQualityLock;

	internal static int __PropertyOffset_TipsKeyNoDeliverableItem;

	internal static int __PropertyOffset_TipsKeyEcoMaxLevel;

	internal static int __PropertyOffset_TipsKeyNodeLockedInteract;

	internal static int __PropertyOffset_TipsKeyNodePendingActivate;

	internal static int __PropertyOffset_TextKeyRewardTitleUpgrade;

	internal static int __PropertyOffset_TextKeyRewardTitleOffering;

	internal static int __PropertyOffset_TextKeyTraitTitleUpgrade;

	internal static int __PropertyOffset_TextKeyTraitTitleMax;

	internal static int __PropertyOffset_TextKeyGoBtnNormal;

	internal static int __PropertyOffset_TextKeyGoBtnActive;

	internal static int __PropertyOffset_TextKeyGiantTotalNodeAttitude0;

	internal static int __PropertyOffset_TextKeyGiantTotalNodeAssist0;

	internal static int __PropertyOffset_TextKeyCollectAutoSelect;

	internal static int __PropertyOffset_TextKeyCollectClearSelect;

	internal static int __PropertyOffset_TipsKeyGiantNodeAttitudeByStage;

	private TMap<int, FName>? _TipsKeyGiantNodeAttitudeByStage;

	public TSoftClassPtr<AActor> GiantActorClass
	{
		get
		{
			return new TSoftClassPtr<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_GiantActorClass, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GiantActorClass, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FTransformDouble GiantActorTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransformDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GiantActorTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GiantActorTransform), value);
		}
	}

	public TMap<int, FName> SpecialBaseIdles
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SpecialBaseIdles ?? (_SpecialBaseIdles = new TMap<int, FName>(((UnrealObject)this).NativePtr + __PropertyOffset_SpecialBaseIdles, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, FName>(SpecialBaseIdles, value);
		}
	}

	public unsafe float RestLoopAnimSwitchTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RestLoopAnimSwitchTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RestLoopAnimSwitchTime) = value;
		}
	}

	public unsafe float MainViewPicSwitchInterval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainViewPicSwitchInterval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainViewPicSwitchInterval) = value;
		}
	}

	public unsafe int InteractMarkId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractMarkId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractMarkId) = value;
		}
	}

	public unsafe int HelpId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HelpId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HelpId) = value;
		}
	}

	public unsafe FName TipsKeyPreMainlineWholeLock
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyPreMainlineWholeLock));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyPreMainlineWholeLock), value);
		}
	}

	public unsafe FName TipsKeyHighQualityLock
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyHighQualityLock));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyHighQualityLock), value);
		}
	}

	public unsafe FName TipsKeyNoDeliverableItem
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyNoDeliverableItem));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyNoDeliverableItem), value);
		}
	}

	public unsafe FName TipsKeyEcoMaxLevel
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyEcoMaxLevel));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyEcoMaxLevel), value);
		}
	}

	public unsafe FName TipsKeyNodeLockedInteract
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyNodeLockedInteract));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyNodeLockedInteract), value);
		}
	}

	public unsafe FName TipsKeyNodePendingActivate
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyNodePendingActivate));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyNodePendingActivate), value);
		}
	}

	public unsafe FName TextKeyRewardTitleUpgrade
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyRewardTitleUpgrade));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyRewardTitleUpgrade), value);
		}
	}

	public unsafe FName TextKeyRewardTitleOffering
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyRewardTitleOffering));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyRewardTitleOffering), value);
		}
	}

	public unsafe FName TextKeyTraitTitleUpgrade
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyTraitTitleUpgrade));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyTraitTitleUpgrade), value);
		}
	}

	public unsafe FName TextKeyTraitTitleMax
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyTraitTitleMax));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyTraitTitleMax), value);
		}
	}

	public unsafe FName TextKeyGoBtnNormal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyGoBtnNormal));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyGoBtnNormal), value);
		}
	}

	public unsafe FName TextKeyGoBtnActive
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyGoBtnActive));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyGoBtnActive), value);
		}
	}

	public unsafe FName TextKeyGiantTotalNodeAttitude0
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyGiantTotalNodeAttitude0));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyGiantTotalNodeAttitude0), value);
		}
	}

	public unsafe FName TextKeyGiantTotalNodeAssist0
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyGiantTotalNodeAssist0));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyGiantTotalNodeAssist0), value);
		}
	}

	public unsafe FName TextKeyCollectAutoSelect
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyCollectAutoSelect));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyCollectAutoSelect), value);
		}
	}

	public unsafe FName TextKeyCollectClearSelect
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyCollectClearSelect));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextKeyCollectClearSelect), value);
		}
	}

	public TMap<int, FName> TipsKeyGiantNodeAttitudeByStage
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TipsKeyGiantNodeAttitudeByStage ?? (_TipsKeyGiantNodeAttitudeByStage = new TMap<int, FName>(((UnrealObject)this).NativePtr + __PropertyOffset_TipsKeyGiantNodeAttitudeByStage, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, FName>(TipsKeyGiantNodeAttitudeByStage, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/Giant/BP_GiantSystem.BP_GiantSystem_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_GiantSystem_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_GiantSystem_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_GiantSystem_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
