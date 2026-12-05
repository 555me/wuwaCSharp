using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCamera_Setting.SCamera_Setting")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCamera_Setting : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCamera_Setting.SCamera_Setting";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_Tag;

	internal static int __PropertyOffset_默认臂长;

	internal static int __PropertyOffset_默认臂长优先级;

	internal static int __PropertyOffset_最大臂长;

	internal static int __PropertyOffset_最大臂长优先级;

	internal static int __PropertyOffset_最小臂长;

	internal static int __PropertyOffset_最小臂长优先级;

	internal static int __PropertyOffset_叠加臂长;

	internal static int __PropertyOffset_镜头偏移;

	internal static int __PropertyOffset_镜头偏移优先级;

	internal static int __PropertyOffset_相机臂偏移;

	internal static int __PropertyOffset_相机臂偏移优先级;

	internal static int __PropertyOffset_进入状态相机延迟速度;

	internal static int __PropertyOffset_退出状态相机延迟速度;

	internal static int __PropertyOffset_相机延迟速度优先级;

	internal static int __PropertyOffset_最大延迟距离;

	internal static int __PropertyOffset_最大延迟距离优先级;

	internal static int __PropertyOffset_FOV;

	internal static int __PropertyOffset_FOV优先级;

	internal static int __PropertyOffset_FadeInTime;

	internal static int __PropertyOffset_FadeOutTime;

	internal static int __PropertyOffset_AutoCamera;

	internal static int __PropertyOffset_ModifyCamera;

	internal static int __PropertyOffset_AdjustCamera;

	internal static int __PropertyOffset_FocusCamera;

	internal static int __PropertyOffset_自动偏转最大角速度;

	internal static int __PropertyOffset_是否启用自动俯仰角修正;

	internal static int __PropertyOffset_自动俯仰角参数;

	private TArray<float>? _自动俯仰角参数;

	internal static int __PropertyOffset_自动俯仰角参数优先级;

	internal static int __PropertyOffset_锁定镜头偏角;

	internal static int __PropertyOffset_锁定镜头偏角优先级;

	internal static int __PropertyOffset_自动镜头额外臂水平偏移;

	internal static int __PropertyOffset_自动镜头额外臂水平偏移优先级;

	public unsafe TEnumAsByte<EFightCameraType> Type
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EFightCameraType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type), value);
		}
	}

	public unsafe FGameplayTag Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag), value);
		}
	}

	public unsafe float 默认臂长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认臂长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认臂长) = value;
		}
	}

	public unsafe float 默认臂长优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认臂长优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认臂长优先级) = value;
		}
	}

	public unsafe float 最大臂长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大臂长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大臂长) = value;
		}
	}

	public unsafe float 最大臂长优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大臂长优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大臂长优先级) = value;
		}
	}

	public unsafe float 最小臂长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小臂长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小臂长) = value;
		}
	}

	public unsafe float 最小臂长优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小臂长优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小臂长优先级) = value;
		}
	}

	public unsafe float 叠加臂长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_叠加臂长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_叠加臂长) = value;
		}
	}

	public unsafe FVector 镜头偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_镜头偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_镜头偏移), value);
		}
	}

	public unsafe float 镜头偏移优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_镜头偏移优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_镜头偏移优先级) = value;
		}
	}

	public unsafe FVector 相机臂偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机臂偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机臂偏移), value);
		}
	}

	public unsafe float 相机臂偏移优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机臂偏移优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机臂偏移优先级) = value;
		}
	}

	public unsafe float 进入状态相机延迟速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_进入状态相机延迟速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_进入状态相机延迟速度) = value;
		}
	}

	public unsafe float 退出状态相机延迟速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出状态相机延迟速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出状态相机延迟速度) = value;
		}
	}

	public unsafe float 相机延迟速度优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机延迟速度优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机延迟速度优先级) = value;
		}
	}

	public unsafe float 最大延迟距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大延迟距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大延迟距离) = value;
		}
	}

	public unsafe float 最大延迟距离优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大延迟距离优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大延迟距离优先级) = value;
		}
	}

	public unsafe float FOV
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FOV);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FOV) = value;
		}
	}

	public unsafe float FOV优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FOV优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FOV优先级) = value;
		}
	}

	public unsafe float FadeInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeInTime) = value;
		}
	}

	public unsafe float FadeOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeOutTime) = value;
		}
	}

	public unsafe bool AutoCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoCamera) = value;
		}
	}

	public unsafe bool ModifyCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyCamera) = value;
		}
	}

	public unsafe bool AdjustCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdjustCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdjustCamera) = value;
		}
	}

	public unsafe bool FocusCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocusCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocusCamera) = value;
		}
	}

	public unsafe float 自动偏转最大角速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动偏转最大角速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动偏转最大角速度) = value;
		}
	}

	public unsafe bool 是否启用自动俯仰角修正
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否启用自动俯仰角修正);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否启用自动俯仰角修正) = value;
		}
	}

	public TArray<float> 自动俯仰角参数
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _自动俯仰角参数 ?? (_自动俯仰角参数 = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_自动俯仰角参数, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(自动俯仰角参数, value);
		}
	}

	public unsafe float 自动俯仰角参数优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动俯仰角参数优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动俯仰角参数优先级) = value;
		}
	}

	public unsafe float 锁定镜头偏角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头偏角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头偏角) = value;
		}
	}

	public unsafe float 锁定镜头偏角优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头偏角优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头偏角优先级) = value;
		}
	}

	public unsafe float 自动镜头额外臂水平偏移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动镜头额外臂水平偏移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动镜头额外臂水平偏移) = value;
		}
	}

	public unsafe float 自动镜头额外臂水平偏移优先级
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动镜头额外臂水平偏移优先级);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动镜头额外臂水平偏移优先级) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCamera_Setting.SCamera_Setting", ref _ScriptStructPtr));
	}

	public SCamera_Setting()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCamera_Setting(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCamera_Setting(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCamera_Setting(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCamera_Setting(Pointer, MemoryOwner);
	}
}
