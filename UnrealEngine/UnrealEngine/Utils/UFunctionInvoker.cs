using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service.Flags;

namespace UnrealEngine.Utils;

public class UFunctionInvoker
{
	private bool TreatOutAsRef;

	private int ParamSize;

	private FName FunctionName;

	private TArray<FSharpherealReflectionPropertyTypeSimpleDefine>? ParameterTypes;

	private Type? ReturnType;

	public FName Function => FunctionName;

	public unsafe bool Bind(UClassStackOnlyPtr Class, FName InFunctionName, Type? InReturnType = null, bool InTreatOutAsRef = true)
	{
		if (FunctionName != FName.NAME_None)
		{
			return false;
		}
		nint uFunctionPtrForClass = UnrealReflectionUtils.GetUFunctionPtrForClass(Class, InFunctionName, out var ParamSize);
		if (uFunctionPtrForClass == 0)
		{
			return false;
		}
		TArray<FSharpherealReflectionPropertyTypeSimpleDefine> tArray = null;
		if (ParamSize != 0)
		{
			tArray = new TArray<FSharpherealReflectionPropertyTypeSimpleDefine>();
			if (!UnrealReflectionUtils.GetUFunctionReflection(uFunctionPtrForClass, tArray.ScriptArray))
			{
				return false;
			}
			if (tArray.Count == 0)
			{
				tArray = null;
			}
		}
		TreatOutAsRef = InTreatOutAsRef;
		FunctionName = InFunctionName;
		this.ParamSize = ParamSize;
		ParameterTypes = tArray;
		ReturnType = InReturnType;
		return true;
	}

	public UFunctionParam Invoke(UObject Object, bool SetRefOutParams, params Span<UFunctionParam> Args)
	{
		try
		{
			if (FunctionName == FName.NAME_None)
			{
				throw new Exception("UFunctionInvoker not bound");
			}
			nint uFunctionPtrAndSizeAndParamSize = UnrealReflectionUtils.GetUFunctionPtrAndSizeAndParamSize(Object.NativePtr, FunctionName, out var PropertySize, out var ParamSize);
			if (uFunctionPtrAndSizeAndParamSize == 0)
			{
				throw new Exception($"UFunction {FunctionName} not found on {Object}");
			}
			if (ParamSize != this.ParamSize)
			{
				throw new Exception($"UFunction {FunctionName} params layout mismatch: bound {this.ParamSize}, invoke {ParamSize}");
			}
			return InvokeImpl(Object.NativePtr, uFunctionPtrAndSizeAndParamSize, PropertySize, SetRefOutParams, Args);
		}
		catch (Exception exception)
		{
			return new UFunctionParam
			{
				Exception = exception
			};
		}
	}

	public UFunctionParam Invoke(UClassStackOnlyPtr StaticClass, bool SetRefOutParams, params Span<UFunctionParam> Args)
	{
		try
		{
			if (FunctionName == FName.NAME_None)
			{
				throw new Exception("UFunctionInvoker not bound");
			}
			nint defaultObject = UnrealReflectionUtils.GetDefaultObject(StaticClass);
			if (defaultObject == 0)
			{
				throw new Exception("CDO is null for " + StaticClass.GetName());
			}
			nint uFunctionPtrAndSizeAndParamSize = UnrealReflectionUtils.GetUFunctionPtrAndSizeAndParamSize(defaultObject, FunctionName, out var PropertySize, out var ParamSize);
			if (uFunctionPtrAndSizeAndParamSize == 0)
			{
				throw new Exception($"UFunction {FunctionName} not found on {StaticClass.GetName()}");
			}
			if (ParamSize != this.ParamSize)
			{
				throw new Exception($"UFunction {FunctionName} params layout mismatch: bound {this.ParamSize}, invoke {ParamSize}");
			}
			return InvokeImpl(defaultObject, uFunctionPtrAndSizeAndParamSize, PropertySize, SetRefOutParams, Args);
		}
		catch (Exception exception)
		{
			return new UFunctionParam
			{
				Exception = exception
			};
		}
	}

	private unsafe UFunctionParam InvokeImpl(nint UObject, nint FunctionPtr, int PropertySize, bool SetRefOutParams, params Span<UFunctionParam> Args)
	{
		if (PropertySize == 0)
		{
			UnrealReflectionUtils.CallUFunction(UObject, FunctionPtr, null);
			return default;
		}
		bool flag = *(ushort*)(FunctionPtr + UObjectGlobals._o.UFunction_ReturnValueOffset) != ushort.MaxValue;
		Span<FSharpherealReflectionPropertyTypeSimpleDefine> span = ((ParameterTypes != null) ? ParameterTypes.AsSpan() : Span<FSharpherealReflectionPropertyTypeSimpleDefine>.Empty);
		int num = span.Length - (flag ? 1 : 0);
		if (Args.Length != num)
		{
			throw new Exception($"Argument count mismatch for {FunctionName}: Except:{num} Args:{Args.Length}");
		}
		byte* ptr = (byte*)(((long)stackalloc byte[(int)(uint)(PropertySize + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(FunctionPtr, ptr);
		bool flag2 = false;
		try
		{
			for (int i = 0; i < num; i++)
			{
				ref FSharpherealReflectionPropertyTypeSimpleDefine reference = ref span[i];
				if (reference.Mode != ESharpherealReflectionUFunctionParamMode.Out || TreatOutAsRef)
				{
					ref UFunctionParam arg = ref Args[i];
					if (SetRefOutParams && (reference.Mode == ESharpherealReflectionUFunctionParamMode.Ref || reference.Mode == ESharpherealReflectionUFunctionParamMode.Out))
					{
						flag2 = true;
					}
					byte* buf = ptr + (int)span[i].Offset;
					ArgToBuffer(span[i].TypeCode, ref arg, buf, FunctionPtr, i);
				}
				else if (SetRefOutParams)
				{
					flag2 = true;
				}
			}
			UnrealReflectionUtils.CallUFunction(UObject, FunctionPtr, ptr);
			EFunctionFlags eFunctionFlags = *(EFunctionFlags*)(FunctionPtr + UObjectGlobals._o.UFunction_FunctionFlags);
			if (flag2 && eFunctionFlags.HasFlag(EFunctionFlags.FUNC_HasOutParms))
			{
				for (int j = 0; j < num; j++)
				{
					ref FSharpherealReflectionPropertyTypeSimpleDefine reference2 = ref span[j];
					if (reference2.Mode == ESharpherealReflectionUFunctionParamMode.Ref || reference2.Mode == ESharpherealReflectionUFunctionParamMode.Out)
					{
						ref UFunctionParam arg2 = ref Args[j];
						byte* buf2 = ptr + (int)span[j].Offset;
						BufferToArg(span[j].TypeCode, ref arg2, buf2, FunctionPtr, j, null);
					}
				}
			}
			if (flag)
			{
				if (span.Length == 0)
				{
					throw new Exception($"UFunction {FunctionName} has a return value but no parameter reflection");
				}
				FSharpherealReflectionPropertyTypeSimpleDefine fSharpherealReflectionPropertyTypeSimpleDefine = span[span.Length - 1];
				byte* buf3 = ptr + (int)fSharpherealReflectionPropertyTypeSimpleDefine.Offset;
				UFunctionParam Arg = default;
				BufferToArg(fSharpherealReflectionPropertyTypeSimpleDefine.TypeCode, ref Arg, buf3, FunctionPtr, span.Length - 1, ReturnType);
				return Arg;
			}
			return default;
		}
		finally
		{
			UnrealReflectionUtils.DestroyStruct(FunctionPtr, ptr);
		}
	}

	private unsafe static void ArgToBuffer(ESharpherealReflectionTypeCode TypeCode, ref UFunctionParam Arg, byte* Buf, nint FunctionPtr, int Index)
	{
		if (Arg.TypeCode == ESharpherealReflectionTypeCode.Unsupported)
		{
			return;
		}
		switch (TypeCode)
		{
		case ESharpherealReflectionTypeCode.T_Bool:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Bool)
			{
				*Buf = (Arg.Bool ? ((byte)1) : ((byte)0));
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Sbyte:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Sbyte)
			{
				*Buf = (byte)Arg.I8;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Int)
			{
				*Buf = (byte)(sbyte)Arg.I32;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Byte:
		case ESharpherealReflectionTypeCode.T_EnumAsByte:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Byte || Arg.TypeCode == ESharpherealReflectionTypeCode.T_EnumAsByte)
			{
				*Buf = Arg.U8;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Int)
			{
				*Buf = (byte)Arg.I32;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Short:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Short)
			{
				*(short*)Buf = Arg.I16;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Int)
			{
				*(short*)Buf = (short)Arg.I32;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_UShort:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_UShort)
			{
				*(ushort*)Buf = Arg.U16;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Int)
			{
				*(ushort*)Buf = (ushort)Arg.I32;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Int:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Int)
			{
				*(int*)Buf = Arg.I32;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_UInt:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_UInt)
			{
				*(uint*)Buf = Arg.U32;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Int)
			{
				*(int*)Buf = Arg.I32;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Long:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Long)
			{
				*(long*)Buf = Arg.I64;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Int)
			{
				*(long*)Buf = Arg.I32;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_ULong:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_ULong)
			{
				*(ulong*)Buf = Arg.U64;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Int)
			{
				*(long*)Buf = Arg.I32;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Float:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Float)
			{
				*(float*)Buf = Arg.Float;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Double)
			{
				*(float*)Buf = (float)Arg.Double;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Double:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Double)
			{
				*(double*)Buf = Arg.Double;
				return;
			}
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Float)
			{
				*(double*)Buf = Arg.Float;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_String:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_String)
			{
				if (Arg.String != null)
				{
					*(FString*)Buf = FString.AllocTemp(Arg.String);
				}
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Name:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Name)
			{
				*(FName*)Buf = Arg.Name;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Text:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Text)
			{
				if (Arg.Text != null)
				{
					FText.NativeCopy(Buf, (void*)Arg.Text.NativePtr);
				}
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Struct:
			if (Arg.TypeCode != ESharpherealReflectionTypeCode.T_Struct)
			{
				break;
			}
			if (Arg.Struct != null)
			{
				if (Arg.Struct is UnrealScriptStructProxy unrealScriptStructProxy)
				{
					unrealScriptStructProxy.CopyTo((nint)Buf);
				}
				else if (Arg.Struct.GetType().IsValueType)
				{
					System.Runtime.InteropServices.Marshal.StructureToPtr((object)Arg.Struct, (nint)Buf, false);
				}
			}
			return;
		case ESharpherealReflectionTypeCode.T_UObject:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_UObject)
			{
				if (Arg.Object != null)
				{
					*(nint*)Buf = Arg.Object.NativePtr;
				}
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_WeakObject:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_WeakObject)
			{
				*(FWeakObjectPtr*)Buf = Arg.WeakObject;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_SoftObject:
		case ESharpherealReflectionTypeCode.T_SoftClass:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_SoftObject)
			{
				Arg.ProxyObject?.CopyTo((nint)Buf);
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Class:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Class)
			{
				*(nint*)Buf = Arg.ClassPtr;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Interface:
			if (Arg.TypeCode == ESharpherealReflectionTypeCode.T_Interface)
			{
				*(FScriptInterface*)Buf = Arg.Interface;
				return;
			}
			break;
		case ESharpherealReflectionTypeCode.T_Array:
		case ESharpherealReflectionTypeCode.T_Set:
		case ESharpherealReflectionTypeCode.T_Map:
		case ESharpherealReflectionTypeCode.T_Delegate:
		case ESharpherealReflectionTypeCode.T_MulticastInlineDelegate:
			if (TypeCode == Arg.TypeCode)
			{
				Arg.ProxyObject?.CopyTo((nint)Buf);
				return;
			}
			break;
		default:
			throw new Exception($"Unsupported UFunction TypeCode {TypeCode}");
		}
		throw new Exception($"Argument Type mismatch Except:{TypeCode} Input:{Arg.TypeCode}");
	}

	private unsafe static void BufferToArg(ESharpherealReflectionTypeCode TypeCode, ref UFunctionParam Arg, byte* Buf, nint FunctionPtr, int Index, Type? ReturnType)
	{
		Arg.TypeCode = TypeCode;
		switch (TypeCode)
		{
		case ESharpherealReflectionTypeCode.T_Bool:
			Arg.Bool = *Buf != 0;
			break;
		case ESharpherealReflectionTypeCode.T_Sbyte:
			Arg.I8 = (sbyte)(*Buf);
			break;
		case ESharpherealReflectionTypeCode.T_Byte:
		case ESharpherealReflectionTypeCode.T_EnumAsByte:
			Arg.U8 = *Buf;
			break;
		case ESharpherealReflectionTypeCode.T_Short:
			Arg.I16 = *(short*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_UShort:
			Arg.U16 = *(ushort*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_Int:
			Arg.I32 = *(int*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_UInt:
			Arg.U32 = *(uint*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_Long:
			Arg.I64 = *(long*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_ULong:
			Arg.U64 = *(ulong*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_Float:
			Arg.Float = *(float*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_Double:
			Arg.Double = *(double*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_String:
			Arg.String = ((FString*)Buf)->ToString();
			break;
		case ESharpherealReflectionTypeCode.T_Name:
			Arg.Name = *(FName*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_Text:
			Arg.Text = new FText((nint)Buf, bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
			break;
		case ESharpherealReflectionTypeCode.T_Struct:
			if (Arg.Struct != null)
			{
				if (Arg.Struct is UnrealScriptStructProxy unrealScriptStructProxy)
				{
					unrealScriptStructProxy.CopyAssign((nint)Buf);
					break;
				}
				Type type = Arg.Struct.GetType();
				if (type.IsValueType)
				{
					Arg.Struct = (IUnrealScriptStruct)RuntimeHelpers.Box(ref *Buf, type.TypeHandle);
				}
			}
			else if (ReturnType != null)
			{
				if (ReturnType.IsAssignableTo(typeof(UnrealScriptStructProxy)))
				{
					UnrealScriptStructProxy unrealScriptStructProxy2 = (UnrealScriptStructProxy)Activator.CreateInstance(ReturnType);
					unrealScriptStructProxy2.CopyAssign((nint)Buf);
					Arg.Struct = unrealScriptStructProxy2;
				}
				else if (ReturnType.IsValueType)
				{
					Arg.Struct = (IUnrealScriptStruct)RuntimeHelpers.Box(ref *Buf, ReturnType.TypeHandle);
				}
			}
			break;
		case ESharpherealReflectionTypeCode.T_UObject:
			Arg.Object = BuiltinUtils.GetOrCreateUObjectByNativePointer(*(nint*)Buf);
			break;
		case ESharpherealReflectionTypeCode.T_Class:
			Arg.ClassPtr = *(nint*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_WeakObject:
			Arg.WeakObject = *(FWeakObjectPtr*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_SoftObject:
		case ESharpherealReflectionTypeCode.T_SoftClass:
			Arg.TypeCode = ESharpherealReflectionTypeCode.T_SoftObject;
			if (Arg.ProxyObject != null)
			{
				Arg.ProxyObject.CopyAssign((nint)Buf);
			}
			else
			{
				Arg.ProxyObject = new FSoftObjectPtr((nint)Buf);
			}
			break;
		case ESharpherealReflectionTypeCode.T_Interface:
			Arg.Interface = *(FScriptInterface*)Buf;
			break;
		case ESharpherealReflectionTypeCode.T_Array:
		case ESharpherealReflectionTypeCode.T_Set:
		case ESharpherealReflectionTypeCode.T_Map:
		case ESharpherealReflectionTypeCode.T_Delegate:
		case ESharpherealReflectionTypeCode.T_MulticastInlineDelegate:
			if (Arg.ProxyObject != null)
			{
				Arg.ProxyObject.CopyAssign((nint)Buf);
			}
			else if (ReturnType != null)
			{
				Arg.ProxyObject = Activator.CreateInstance(ReturnType, (nint)Buf, false, true) as UnrealProxyObject;
			}
			break;
		default:
			throw new Exception($"Unsupported UFunction TypeCode {TypeCode}");
		}
	}
}
