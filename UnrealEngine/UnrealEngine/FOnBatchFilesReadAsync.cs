using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnBatchFilesReadAsync : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnBatchFilesReadAsync_ScriptDelegate(in TArray<FReadFileData>? LoadedFiles, in TArray<string>? ReadFailedFiles);

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FOnBatchFilesReadAsync_DelegateParams
	{
		[FieldOffset(0)]
		public byte LoadedFiles;

		[FieldOffset(16)]
		public byte ReadFailedFiles;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroEditorRuntime.OnBatchFilesReadAsync__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroEditorRuntime.OnBatchFilesReadAsync__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnBatchFilesReadAsync()
	{
	}

	public FOnBatchFilesReadAsync(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnBatchFilesReadAsync(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnBatchFilesReadAsync_ScriptDelegate) ?? ((FOnBatchFilesReadAsync_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnBatchFilesReadAsync_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnBatchFilesReadAsync_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in TArray<FReadFileData>? LoadedFiles, in TArray<string>? ReadFailedFiles)
	{
		__FOnBatchFilesReadAsync_DelegateParams* ptr = (__FOnBatchFilesReadAsync_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<FReadFileData>? obj = LoadedFiles;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->LoadedFiles));
		}
		TArray<string>? obj2 = ReadFailedFiles;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->ReadFailedFiles));
		}
		ExecuteInternal(ptr);
		LoadedFiles?.MoveAssign((nint)(&ptr->LoadedFiles));
		ReadFailedFiles?.MoveAssign((nint)(&ptr->ReadFailedFiles));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnBatchFilesReadAsync_ScriptDelegate obj = (target as FOnBatchFilesReadAsync_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FReadFileData> LoadedFiles = new TArray<FReadFileData>((nint)(&((__FOnBatchFilesReadAsync_DelegateParams*)__Parameters)->LoadedFiles), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		TArray<string> ReadFailedFiles = new TArray<string>((nint)(&((__FOnBatchFilesReadAsync_DelegateParams*)__Parameters)->ReadFailedFiles), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in LoadedFiles, in ReadFailedFiles);
		LoadedFiles?.CopyTo((nint)(&((__FOnBatchFilesReadAsync_DelegateParams*)__Parameters)->LoadedFiles));
		ReadFailedFiles?.CopyTo((nint)(&((__FOnBatchFilesReadAsync_DelegateParams*)__Parameters)->ReadFailedFiles));
	}
}
