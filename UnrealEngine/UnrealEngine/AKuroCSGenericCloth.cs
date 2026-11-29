using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComputeShader.KuroCSGenericCloth")]
[UnrealStructLayout(1648, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1648)]
public class AKuroCSGenericCloth : AKuroBPActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComputeShader.KuroCSGenericCloth";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Root;

	internal static int __PropertyOffset_useExternalRT;

	internal static int __PropertyOffset_RenderTarget;

	internal static int __PropertyOffset_RenderTarget_N;

	internal static int __PropertyOffset_DisStiffness;

	internal static int __PropertyOffset_revertOrNot;

	internal static int __PropertyOffset_playerPos;

	internal static int __PropertyOffset_collisionR;

	internal static int __PropertyOffset_ParticleCount;

	internal static int __PropertyOffset_linkDis;

	internal static int __PropertyOffset_moveableDis;

	internal static int __PropertyOffset_substepCount;

	internal static int __PropertyOffset_accel_ext;

	internal static int __PropertyOffset_actorPos;

	internal static int __PropertyOffset_actorRotator;

	internal static int __PropertyOffset_bEnableCPURead;

	internal static int __PropertyOffset_XCount;

	internal static int __PropertyOffset_springK;

	internal static int __PropertyOffset_springC;

	internal static int __PropertyOffset_pushStrength;

	internal static int __PropertyOffset_forcePlayerCol;

	internal static int __PropertyOffset_lockXYZ;

	internal static int __PropertyOffset_deltaTime;

	internal static int __PropertyOffset_attackOrNot;

	internal static int __PropertyOffset_overlapOrNot;

	internal static int __PropertyOffset_useStaticCol;

	public unsafe USceneComponent? Root
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_Root));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Root), value);
		}
	}

	public unsafe bool useExternalRT
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_useExternalRT);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_useExternalRT) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? RenderTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_RenderTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderTarget), value);
		}
	}

	public unsafe UTextureRenderTarget2D? RenderTarget_N
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_RenderTarget_N));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderTarget_N), value);
		}
	}

	public unsafe float DisStiffness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DisStiffness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DisStiffness) = value;
		}
	}

	public unsafe int revertOrNot
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_revertOrNot);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_revertOrNot) = value;
		}
	}

	public unsafe FVector playerPos
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_playerPos);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_playerPos) = value;
		}
	}

	public unsafe float collisionR
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_collisionR);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_collisionR) = value;
		}
	}

	public unsafe int ParticleCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ParticleCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ParticleCount) = value;
		}
	}

	public unsafe float linkDis
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_linkDis);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_linkDis) = value;
		}
	}

	public unsafe float moveableDis
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_moveableDis);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_moveableDis) = value;
		}
	}

	public unsafe int substepCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_substepCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_substepCount) = value;
		}
	}

	public unsafe FVector accel_ext
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_accel_ext);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_accel_ext) = value;
		}
	}

	public unsafe FVector actorPos
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_actorPos);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_actorPos) = value;
		}
	}

	public unsafe FVector actorRotator
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_actorRotator);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_actorRotator) = value;
		}
	}

	public unsafe bool bEnableCPURead
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableCPURead);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableCPURead) = value;
		}
	}

	public unsafe int XCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_XCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_XCount) = value;
		}
	}

	public unsafe float springK
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_springK);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_springK) = value;
		}
	}

	public unsafe float springC
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_springC);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_springC) = value;
		}
	}

	public unsafe float pushStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_pushStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_pushStrength) = value;
		}
	}

	public unsafe int forcePlayerCol
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_forcePlayerCol);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_forcePlayerCol) = value;
		}
	}

	public unsafe int lockXYZ
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_lockXYZ);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_lockXYZ) = value;
		}
	}

	public unsafe float deltaTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_deltaTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_deltaTime) = value;
		}
	}

	public unsafe int attackOrNot
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_attackOrNot);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_attackOrNot) = value;
		}
	}

	public unsafe int overlapOrNot
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_overlapOrNot);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_overlapOrNot) = value;
		}
	}

	public unsafe int useStaticCol
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_useStaticCol);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_useStaticCol) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroCSGenericCloth()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroCSGenericCloth(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StopSimulation()
	{
		__StopSimulation_Internal(NativePtr);
	}

	public void StartSimulation()
	{
		__StartSimulation_Internal(NativePtr);
	}

	public void ReleaseShaderManager()
	{
		__ReleaseShaderManager_Internal(NativePtr);
	}

	public void InitShaderManager()
	{
		__InitShaderManager_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopSimulation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartSimulation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReleaseShaderManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitShaderManager_Internal(nint @this);

	static AKuroCSGenericCloth()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComputeShader.KuroCSGenericCloth");
	}

	protected AKuroCSGenericCloth(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
