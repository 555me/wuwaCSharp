using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/AudioVisualization/AudioVisualizationInstanceBase.AudioVisualizationInstanceBase_C")]
public class AudioVisualizationInstanceBase : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __CallBackInternal_FunctionParams
	{
		[FieldOffset(0)]
		public nint callbackInfo;

		[FieldOffset(8)]
		public byte callbackType;

		[FieldOffset(16)]
		public FString state;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiC3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiCs3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiD3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiDs3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiE3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiF3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiFs3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiG3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiGs3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiA3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiAs3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiB3On_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiC3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiCs3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiD3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiDs3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiE3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiF3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiFs3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiG3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiGs3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiA3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiAs3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __MidiB3Off_FunctionParams
	{
		[FieldOffset(0)]
		public byte velocity;
	}

	public Action<AudioVisualizationInstanceBase>? ActorEndPlayCallback;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/AudioVisualization/AudioVisualizationInstanceBase.AudioVisualizationInstanceBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	private static int __PropertyOffset_Identifier;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string Identifier
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Identifier));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Identifier), value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	public override void ReceiveEndPlay(EEndPlayReason endPlayReason)
	{
		ActorEndPlayCallback?.Invoke(this);
	}

	public void Start()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("名称", this);
		buffer[1] = ("标识符", Identifier);
		instance.Info((ELogModule)34, (ELogAuthor)26, "音频可视化实例开始", (ReadOnlySpan<(string, object)>)buffer);
		StartInternal();
	}

	public void End()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("名称", this);
		buffer[1] = ("标识符", Identifier);
		instance.Info((ELogModule)34, (ELogAuthor)26, "音频可视化实例结束", (ReadOnlySpan<(string, object)>)buffer);
		EndInternal();
	}

	public void CallBack(UAkCallbackInfo? callbackInfo, EAkCallbackType callbackType, string state)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (callbackInfo is UAkMusicSyncCallbackInfo)
		{
			MidiBpm();
		}
		UAkMIDIEventCallbackInfo val = (UAkMIDIEventCallbackInfo)(object)((callbackInfo is UAkMIDIEventCallbackInfo) ? callbackInfo : null);
		if (val != null)
		{
			EAkMidiEventType type = val.GetType();
			if ((int)type != 128)
			{
				if ((int)type == 144)
				{
					TriggerMidiNoteOn(val);
				}
			}
			else
			{
				TriggerMidiNoteOff(val);
			}
		}
		CallBackInternal(callbackInfo, callbackType, state);
	}

	private void TriggerMidiNoteOn(UAkMIDIEventCallbackInfo callbackInfo)
	{
		FAkMidiNoteOnOff val = null;
		if (callbackInfo.GetNoteOn(ref val) && !((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			byte velocity = val.Velocity;
			switch (val.Note)
			{
			case 60:
				MidiC3On(velocity);
				break;
			case 61:
				MidiCs3On(velocity);
				break;
			case 62:
				MidiD3On(velocity);
				break;
			case 63:
				MidiDs3On(velocity);
				break;
			case 64:
				MidiE3On(velocity);
				break;
			case 65:
				MidiF3On(velocity);
				break;
			case 66:
				MidiFs3On(velocity);
				break;
			case 67:
				MidiG3On(velocity);
				break;
			case 68:
				MidiGs3On(velocity);
				break;
			case 69:
				MidiA3On(velocity);
				break;
			case 70:
				MidiAs3On(velocity);
				break;
			case 71:
				MidiB3On(velocity);
				break;
			}
		}
	}

	private void TriggerMidiNoteOff(UAkMIDIEventCallbackInfo callbackInfo)
	{
		FAkMidiNoteOnOff val = null;
		if (callbackInfo.GetNoteOff(ref val) && !((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			byte velocity = val.Velocity;
			switch (val.Note)
			{
			case 60:
				MidiC3Off(velocity);
				break;
			case 61:
				MidiCs3Off(velocity);
				break;
			case 62:
				MidiD3Off(velocity);
				break;
			case 63:
				MidiDs3Off(velocity);
				break;
			case 64:
				MidiE3Off(velocity);
				break;
			case 65:
				MidiF3Off(velocity);
				break;
			case 66:
				MidiFs3Off(velocity);
				break;
			case 67:
				MidiG3Off(velocity);
				break;
			case 68:
				MidiGs3Off(velocity);
				break;
			case 69:
				MidiA3Off(velocity);
				break;
			case 70:
				MidiAs3Off(velocity);
				break;
			case 71:
				MidiB3Off(velocity);
				break;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void StartInternal()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StartInternal"), StaticClass(), ref num, ref num2))
		{
			StartInternal_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void StartInternal_Implementation()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void EndInternal()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("EndInternal"), StaticClass(), ref num, ref num2))
		{
			EndInternal_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void EndInternal_Implementation()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void CallBackInternal(UAkCallbackInfo? callbackInfo, EAkCallbackType callbackType, string state)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected I4, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("CallBackInternal"), StaticClass(), ref num, ref num2))
		{
			CallBackInternal_Implementation(callbackInfo, callbackType, state);
			return;
		}
		__CallBackInternal_FunctionParams* ptr = (__CallBackInternal_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->callbackInfo = ((callbackInfo != null) ? ((UnrealObject)callbackInfo).NativePtr : 0);
		ptr->callbackType = (byte)(int)callbackType;
		FString.CopyFrom((void*)(&ptr->state), state);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void CallBackInternal_Implementation(UAkCallbackInfo? callbackInfo, EAkCallbackType callbackType, string state)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiBpm()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiBpm"), StaticClass(), ref num, ref num2))
		{
			MidiBpm_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void MidiBpm_Implementation()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiC3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiC3On"), StaticClass(), ref num, ref num2))
		{
			MidiC3On_Implementation(velocity);
			return;
		}
		__MidiC3On_FunctionParams* ptr = (__MidiC3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiC3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiCs3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiCs3On"), StaticClass(), ref num, ref num2))
		{
			MidiCs3On_Implementation(velocity);
			return;
		}
		__MidiCs3On_FunctionParams* ptr = (__MidiCs3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiCs3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiD3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiD3On"), StaticClass(), ref num, ref num2))
		{
			MidiD3On_Implementation(velocity);
			return;
		}
		__MidiD3On_FunctionParams* ptr = (__MidiD3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiD3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiDs3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiDs3On"), StaticClass(), ref num, ref num2))
		{
			MidiDs3On_Implementation(velocity);
			return;
		}
		__MidiDs3On_FunctionParams* ptr = (__MidiDs3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiDs3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiE3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiE3On"), StaticClass(), ref num, ref num2))
		{
			MidiE3On_Implementation(velocity);
			return;
		}
		__MidiE3On_FunctionParams* ptr = (__MidiE3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiE3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiF3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiF3On"), StaticClass(), ref num, ref num2))
		{
			MidiF3On_Implementation(velocity);
			return;
		}
		__MidiF3On_FunctionParams* ptr = (__MidiF3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiF3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiFs3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiFs3On"), StaticClass(), ref num, ref num2))
		{
			MidiFs3On_Implementation(velocity);
			return;
		}
		__MidiFs3On_FunctionParams* ptr = (__MidiFs3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiFs3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiG3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiG3On"), StaticClass(), ref num, ref num2))
		{
			MidiG3On_Implementation(velocity);
			return;
		}
		__MidiG3On_FunctionParams* ptr = (__MidiG3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiG3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiGs3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiGs3On"), StaticClass(), ref num, ref num2))
		{
			MidiGs3On_Implementation(velocity);
			return;
		}
		__MidiGs3On_FunctionParams* ptr = (__MidiGs3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiGs3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiA3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiA3On"), StaticClass(), ref num, ref num2))
		{
			MidiA3On_Implementation(velocity);
			return;
		}
		__MidiA3On_FunctionParams* ptr = (__MidiA3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiA3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiAs3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiAs3On"), StaticClass(), ref num, ref num2))
		{
			MidiAs3On_Implementation(velocity);
			return;
		}
		__MidiAs3On_FunctionParams* ptr = (__MidiAs3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiAs3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiB3On(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiB3On"), StaticClass(), ref num, ref num2))
		{
			MidiB3On_Implementation(velocity);
			return;
		}
		__MidiB3On_FunctionParams* ptr = (__MidiB3On_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiB3On_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiC3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiC3Off"), StaticClass(), ref num, ref num2))
		{
			MidiC3Off_Implementation(velocity);
			return;
		}
		__MidiC3Off_FunctionParams* ptr = (__MidiC3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiC3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiCs3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiCs3Off"), StaticClass(), ref num, ref num2))
		{
			MidiCs3Off_Implementation(velocity);
			return;
		}
		__MidiCs3Off_FunctionParams* ptr = (__MidiCs3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiCs3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiD3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiD3Off"), StaticClass(), ref num, ref num2))
		{
			MidiD3Off_Implementation(velocity);
			return;
		}
		__MidiD3Off_FunctionParams* ptr = (__MidiD3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiD3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiDs3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiDs3Off"), StaticClass(), ref num, ref num2))
		{
			MidiDs3Off_Implementation(velocity);
			return;
		}
		__MidiDs3Off_FunctionParams* ptr = (__MidiDs3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiDs3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiE3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiE3Off"), StaticClass(), ref num, ref num2))
		{
			MidiE3Off_Implementation(velocity);
			return;
		}
		__MidiE3Off_FunctionParams* ptr = (__MidiE3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiE3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiF3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiF3Off"), StaticClass(), ref num, ref num2))
		{
			MidiF3Off_Implementation(velocity);
			return;
		}
		__MidiF3Off_FunctionParams* ptr = (__MidiF3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiF3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiFs3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiFs3Off"), StaticClass(), ref num, ref num2))
		{
			MidiFs3Off_Implementation(velocity);
			return;
		}
		__MidiFs3Off_FunctionParams* ptr = (__MidiFs3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiFs3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiG3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiG3Off"), StaticClass(), ref num, ref num2))
		{
			MidiG3Off_Implementation(velocity);
			return;
		}
		__MidiG3Off_FunctionParams* ptr = (__MidiG3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiG3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiGs3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiGs3Off"), StaticClass(), ref num, ref num2))
		{
			MidiGs3Off_Implementation(velocity);
			return;
		}
		__MidiGs3Off_FunctionParams* ptr = (__MidiGs3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiGs3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiA3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiA3Off"), StaticClass(), ref num, ref num2))
		{
			MidiA3Off_Implementation(velocity);
			return;
		}
		__MidiA3Off_FunctionParams* ptr = (__MidiA3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiA3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiAs3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiAs3Off"), StaticClass(), ref num, ref num2))
		{
			MidiAs3Off_Implementation(velocity);
			return;
		}
		__MidiAs3Off_FunctionParams* ptr = (__MidiAs3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiAs3Off_Implementation(byte velocity)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MidiB3Off(byte velocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AudioVisualizationInstanceBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MidiB3Off"), StaticClass(), ref num, ref num2))
		{
			MidiB3Off_Implementation(velocity);
			return;
		}
		__MidiB3Off_FunctionParams* ptr = (__MidiB3Off_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->velocity = velocity;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MidiB3Off_Implementation(byte velocity)
	{
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/AudioVisualization/AudioVisualizationInstanceBase.AudioVisualizationInstanceBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public AudioVisualizationInstanceBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public AudioVisualizationInstanceBase(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected AudioVisualizationInstanceBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_StartInternal_Implementation()
	{
		StartInternal_Implementation();
	}

	protected virtual void __CPPCALL_EndInternal_Implementation()
	{
		EndInternal_Implementation();
	}

	protected unsafe virtual void __CPPCALL_CallBackInternal_Implementation(__CallBackInternal_FunctionParams* __Params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UAkCallbackInfo orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkCallbackInfo>(__Params->callbackInfo);
		EAkCallbackType callbackType = (EAkCallbackType)__Params->callbackType;
		string state = FString.ToString((void*)(&__Params->state));
		CallBackInternal_Implementation(orCreateUObjectByNativePointer, callbackType, state);
	}

	protected virtual void __CPPCALL_MidiBpm_Implementation()
	{
		MidiBpm_Implementation();
	}

	protected unsafe virtual void __CPPCALL_MidiC3On_Implementation(__MidiC3On_FunctionParams* __Params)
	{
		MidiC3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiCs3On_Implementation(__MidiCs3On_FunctionParams* __Params)
	{
		MidiCs3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiD3On_Implementation(__MidiD3On_FunctionParams* __Params)
	{
		MidiD3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiDs3On_Implementation(__MidiDs3On_FunctionParams* __Params)
	{
		MidiDs3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiE3On_Implementation(__MidiE3On_FunctionParams* __Params)
	{
		MidiE3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiF3On_Implementation(__MidiF3On_FunctionParams* __Params)
	{
		MidiF3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiFs3On_Implementation(__MidiFs3On_FunctionParams* __Params)
	{
		MidiFs3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiG3On_Implementation(__MidiG3On_FunctionParams* __Params)
	{
		MidiG3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiGs3On_Implementation(__MidiGs3On_FunctionParams* __Params)
	{
		MidiGs3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiA3On_Implementation(__MidiA3On_FunctionParams* __Params)
	{
		MidiA3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiAs3On_Implementation(__MidiAs3On_FunctionParams* __Params)
	{
		MidiAs3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiB3On_Implementation(__MidiB3On_FunctionParams* __Params)
	{
		MidiB3On_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiC3Off_Implementation(__MidiC3Off_FunctionParams* __Params)
	{
		MidiC3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiCs3Off_Implementation(__MidiCs3Off_FunctionParams* __Params)
	{
		MidiCs3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiD3Off_Implementation(__MidiD3Off_FunctionParams* __Params)
	{
		MidiD3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiDs3Off_Implementation(__MidiDs3Off_FunctionParams* __Params)
	{
		MidiDs3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiE3Off_Implementation(__MidiE3Off_FunctionParams* __Params)
	{
		MidiE3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiF3Off_Implementation(__MidiF3Off_FunctionParams* __Params)
	{
		MidiF3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiFs3Off_Implementation(__MidiFs3Off_FunctionParams* __Params)
	{
		MidiFs3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiG3Off_Implementation(__MidiG3Off_FunctionParams* __Params)
	{
		MidiG3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiGs3Off_Implementation(__MidiGs3Off_FunctionParams* __Params)
	{
		MidiGs3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiA3Off_Implementation(__MidiA3Off_FunctionParams* __Params)
	{
		MidiA3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiAs3Off_Implementation(__MidiAs3Off_FunctionParams* __Params)
	{
		MidiAs3Off_Implementation(__Params->velocity);
	}

	protected unsafe virtual void __CPPCALL_MidiB3Off_Implementation(__MidiB3Off_FunctionParams* __Params)
	{
		MidiB3Off_Implementation(__Params->velocity);
	}
}
