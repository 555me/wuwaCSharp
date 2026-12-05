using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.Tetris;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/Tetris/Bp_Tetris.Bp_Tetris_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class Bp_Tetris_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/Tetris/Bp_Tetris.Bp_Tetris_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultBoardSize;

	internal static int __PropertyOffset_CubeSize;

	internal static int __PropertyOffset_CubeControlTime;

	internal static int __PropertyOffset_EndlessModeSpeedUpInterval;

	internal static int __PropertyOffset_SingleControlTimeReduce;

	internal static int __PropertyOffset_MinCubeControlTime;

	internal static int __PropertyOffset_SpawnNextTetrominoInterval;

	internal static int __PropertyOffset_PrepareAreaMinY;

	internal static int __PropertyOffset_PrepareAreaMaxY;

	internal static int __PropertyOffset_ScoreRule;

	private TMap<int, int>? _ScoreRule;

	internal static int __PropertyOffset_NormalModeLineClearEffect;

	internal static int __PropertyOffset_NormalModeTetrominoLockEffect;

	internal static int __PropertyOffset_NormalModeTetrominoSpawnEffect;

	internal static int __PropertyOffset_NormalModeTetrominoMoveTrailEffect;

	internal static int __PropertyOffset_NormalModeAreaLoopEffect;

	internal static int __PropertyOffset_NormalModeAreaLoopEffect2;

	internal static int __PropertyOffset_NormalModeMinoDestroyEffect;

	internal static int __PropertyOffset_MainLineModeTetrominoSpawnEffect;

	internal static int __PropertyOffset_MainLineModeTetrominoMoveTrailEffect;

	internal static int __PropertyOffset_MainLineModeTetrominoLockEffect;

	internal static int __PropertyOffset_MainLineModeLineClearEffect;

	internal static int __PropertyOffset_MainLineModeMinoDestroyEffect;

	internal static int __PropertyOffset_NormalModeFailEffect;

	internal static int __PropertyOffset_MainLineModeFailEffect;

	internal static int __PropertyOffset_NormalModePlayerOutlineEffect;

	internal static int __PropertyOffset_MainLineModePlayerOutlineEffect;

	internal static int __PropertyOffset_NormalModePlayerDeadEffect;

	internal static int __PropertyOffset_AudioGameSpeedUp;

	internal static int __PropertyOffset_AudioTetrominoStartFall;

	internal static int __PropertyOffset_AudioGameFail;

	internal static int __PropertyOffset_AudioGameSuccess;

	internal static int __PropertyOffset_AudioGameRestart;

	internal static int __PropertyOffset_AudioTetrominoRotate;

	internal static int __PropertyOffset_AudioAimingMove;

	public unsafe FVector2D DefaultBoardSize
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultBoardSize));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultBoardSize), value);
		}
	}

	public unsafe float CubeSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CubeSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CubeSize) = value;
		}
	}

	public unsafe float CubeControlTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CubeControlTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CubeControlTime) = value;
		}
	}

	public unsafe float EndlessModeSpeedUpInterval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndlessModeSpeedUpInterval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndlessModeSpeedUpInterval) = value;
		}
	}

	public unsafe float SingleControlTimeReduce
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SingleControlTimeReduce);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SingleControlTimeReduce) = value;
		}
	}

	public unsafe float MinCubeControlTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinCubeControlTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinCubeControlTime) = value;
		}
	}

	public unsafe float SpawnNextTetrominoInterval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpawnNextTetrominoInterval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpawnNextTetrominoInterval) = value;
		}
	}

	public unsafe float PrepareAreaMinY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepareAreaMinY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepareAreaMinY) = value;
		}
	}

	public unsafe float PrepareAreaMaxY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepareAreaMaxY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepareAreaMaxY) = value;
		}
	}

	public TMap<int, int> ScoreRule
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ScoreRule ?? (_ScoreRule = new TMap<int, int>(((UnrealObject)this).NativePtr + __PropertyOffset_ScoreRule, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, int>(ScoreRule, value);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> NormalModeLineClearEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeLineClearEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeLineClearEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> NormalModeTetrominoLockEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeTetrominoLockEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeTetrominoLockEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> NormalModeTetrominoSpawnEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeTetrominoSpawnEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeTetrominoSpawnEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> NormalModeTetrominoMoveTrailEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeTetrominoMoveTrailEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeTetrominoMoveTrailEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> NormalModeAreaLoopEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeAreaLoopEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeAreaLoopEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> NormalModeAreaLoopEffect2
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeAreaLoopEffect2, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeAreaLoopEffect2, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ItemMaterialControllerActorData> NormalModeMinoDestroyEffect
	{
		get
		{
			return new TSoftObjectPtr<ItemMaterialControllerActorData>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeMinoDestroyEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeMinoDestroyEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> MainLineModeTetrominoSpawnEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeTetrominoSpawnEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeTetrominoSpawnEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> MainLineModeTetrominoMoveTrailEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeTetrominoMoveTrailEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeTetrominoMoveTrailEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> MainLineModeTetrominoLockEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeTetrominoLockEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeTetrominoLockEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> MainLineModeLineClearEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeLineClearEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeLineClearEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ItemMaterialControllerActorData> MainLineModeMinoDestroyEffect
	{
		get
		{
			return new TSoftObjectPtr<ItemMaterialControllerActorData>(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeMinoDestroyEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeMinoDestroyEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> NormalModeFailEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeFailEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModeFailEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> MainLineModeFailEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeFailEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModeFailEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<PD_CharacterControllerData_C> NormalModePlayerOutlineEffect
	{
		get
		{
			return new TSoftObjectPtr<PD_CharacterControllerData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModePlayerOutlineEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModePlayerOutlineEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<PD_CharacterControllerData_C> MainLineModePlayerOutlineEffect
	{
		get
		{
			return new TSoftObjectPtr<PD_CharacterControllerData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModePlayerOutlineEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainLineModePlayerOutlineEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<PD_CharacterControllerData_C> NormalModePlayerDeadEffect
	{
		get
		{
			return new TSoftObjectPtr<PD_CharacterControllerData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModePlayerDeadEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NormalModePlayerDeadEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe string AudioGameSpeedUp
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioGameSpeedUp));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioGameSpeedUp), value);
		}
	}

	public unsafe string AudioTetrominoStartFall
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioTetrominoStartFall));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioTetrominoStartFall), value);
		}
	}

	public unsafe string AudioGameFail
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioGameFail));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioGameFail), value);
		}
	}

	public unsafe string AudioGameSuccess
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioGameSuccess));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioGameSuccess), value);
		}
	}

	public unsafe string AudioGameRestart
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioGameRestart));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioGameRestart), value);
		}
	}

	public unsafe string AudioTetrominoRotate
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioTetrominoRotate));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioTetrominoRotate), value);
		}
	}

	public unsafe string AudioAimingMove
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioAimingMove));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioAimingMove), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/Tetris/Bp_Tetris.Bp_Tetris_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public Bp_Tetris_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public Bp_Tetris_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected Bp_Tetris_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
