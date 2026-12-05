using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.SceneViedoPlay;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/SceneViedoPlay/PDA_MediaPlayDataAsset.PDA_MediaPlayDataAsset_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_MediaPlayDataAsset_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/SceneViedoPlay/PDA_MediaPlayDataAsset.PDA_MediaPlayDataAsset_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_MaterialIndex;

	internal static int __PropertyOffset_MediaSource;

	internal static int __PropertyOffset_AkEvent;

	internal static int __PropertyOffset_MediaSource_Male;

	internal static int __PropertyOffset_MediaSource_Female;

	public unsafe UStaticMesh? StaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int MaterialIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialIndex) = value;
		}
	}

	public unsafe UMediaSource? MediaSource
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaSource>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaSource));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaSource), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkAudioEvent? AkEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AkEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AkEvent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaSource? MediaSource_Male
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaSource>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaSource_Male));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaSource_Male), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaSource? MediaSource_Female
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaSource>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaSource_Female));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaSource_Female), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/SceneViedoPlay/PDA_MediaPlayDataAsset.PDA_MediaPlayDataAsset_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_MediaPlayDataAsset_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_MediaPlayDataAsset_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_MediaPlayDataAsset_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
