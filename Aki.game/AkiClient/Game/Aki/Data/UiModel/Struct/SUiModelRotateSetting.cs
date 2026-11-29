using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiModel.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/UiModel/Struct/SUiModelRotateSetting.SUiModelRotateSetting")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SUiModelRotateSetting : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/UiModel/Struct/SUiModelRotateSetting.SUiModelRotateSetting";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_旋转中轴;

	internal static int __PropertyOffset_旋转偏移;

	internal static int __PropertyOffset_模型Yaw灵敏度系数;

	internal static int __PropertyOffset_模型Pitch灵敏度系数;

	internal static int __PropertyOffset_Yaw限制Min;

	internal static int __PropertyOffset_Yaw限制Max;

	internal static int __PropertyOffset_Pitch限制Min;

	internal static int __PropertyOffset_Pitch限制Max;

	internal static int __PropertyOffset_最小臂长;

	internal static int __PropertyOffset_最大臂长;

	internal static int __PropertyOffset_倍化手柄输入倍率;

	internal static int __PropertyOffset_移动端旋转输入倍率;

	public unsafe string 旋转中轴
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转中轴));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转中轴), value);
		}
	}

	public unsafe float 旋转偏移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转偏移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转偏移) = value;
		}
	}

	public unsafe float 模型Yaw灵敏度系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_模型Yaw灵敏度系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_模型Yaw灵敏度系数) = value;
		}
	}

	public unsafe float 模型Pitch灵敏度系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_模型Pitch灵敏度系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_模型Pitch灵敏度系数) = value;
		}
	}

	public unsafe float Yaw限制Min
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Yaw限制Min);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Yaw限制Min) = value;
		}
	}

	public unsafe float Yaw限制Max
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Yaw限制Max);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Yaw限制Max) = value;
		}
	}

	public unsafe float Pitch限制Min
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Pitch限制Min);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Pitch限制Min) = value;
		}
	}

	public unsafe float Pitch限制Max
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Pitch限制Max);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Pitch限制Max) = value;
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

	public unsafe float 倍化手柄输入倍率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_倍化手柄输入倍率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_倍化手柄输入倍率) = value;
		}
	}

	public unsafe float 移动端旋转输入倍率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动端旋转输入倍率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动端旋转输入倍率) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiModel/Struct/SUiModelRotateSetting.SUiModelRotateSetting", ref _ScriptStructPtr));
	}

	public SUiModelRotateSetting()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SUiModelRotateSetting(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SUiModelRotateSetting(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SUiModelRotateSetting(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SUiModelRotateSetting(Pointer, MemoryOwner);
	}
}
