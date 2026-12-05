using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.UiNavigation;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiNavigation/TsUiHotKeyActorComponent.TsUiHotKeyActorComponent_C")]
public class TsUiHotKeyActorComponent : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRegisterHotKeyItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TsUiHotKeyActorComponent _003C_003E4__this;

		private Awaiter<HotKeyItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TsUiHotKeyActorComponent tsUiHotKeyActorComponent = _003C_003E4__this;
			try
			{
				Awaiter<HotKeyItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				tsUiHotKeyActorComponent.UiHotKeyState = EUiHotKeyState.Starting;
				AActor owner = ((UActorComponent)tsUiHotKeyActorComponent).GetOwner();
				if (owner != null)
				{
					val = HotKeyItemFactory.CreateHotKeyItem(owner, tsUiHotKeyActorComponent.Mode, tsUiHotKeyActorComponent.Index).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotKeyItem>, _003CRegisterHotKeyItem_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				HotKeyItem result = val.GetResult();
				tsUiHotKeyActorComponent.HotKeyItem = result;
				tsUiHotKeyActorComponent.UiHotKeyState = EUiHotKeyState.Start;
				if (tsUiHotKeyActorComponent.HotKeyItem != null)
				{
					tsUiHotKeyActorComponent.RegisterAllHotKeyComponent();
					tsUiHotKeyActorComponent.PanelConfig = UiNavigationLogic.FindUiNavigationPanelConfig(((UActorComponent)tsUiHotKeyActorComponent).GetOwner());
					if (tsUiHotKeyActorComponent.PanelConfig != null)
					{
						tsUiHotKeyActorComponent.PanelConfig.AddHotKeyItem(tsUiHotKeyActorComponent.HotKeyItem);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStart_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TsUiHotKeyActorComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TsUiHotKeyActorComponent tsUiHotKeyActorComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = tsUiHotKeyActorComponent.RegisterHotKeyItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public HotKeyItem? HotKeyItem;

	public TsUiNavigationPanelConfig? PanelConfig;

	private EUiHotKeyState UiHotKeyState;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiNavigation/TsUiHotKeyActorComponent.TsUiHotKeyActorComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Mode;

	private static int __PropertyOffset_Index;

	private static int __PropertyOffset_IsUsePool;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string Mode
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mode));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mode), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Index
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Index);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Index) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsUsePool
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUsePool);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUsePool) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void AwakeBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiHotKeyActorComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AwakeBP"), StaticClass(), ref num, ref num2))
		{
			AwakeBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void AwakeBP_Implementation()
	{
		UiHotKeyState = EUiHotKeyState.Awake;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void StartBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiHotKeyActorComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StartBP"), StaticClass(), ref num, ref num2))
		{
			StartBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void StartBP_Implementation()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.GameInstance != null)
		{
			if (Index <= 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				ref(string, object) reference = ref buffer[0];
				UUIItem val = ((ULGUIBehaviour)this).RootUIComp.Get();
				reference = ("Path", UiNavigationUtil.GetFullPathOfActor((val != null) ? ((UActorComponent)val).GetOwner() : null));
				buffer[1] = ("Index", Index);
				instance.Warn((ELogModule)149, (ELogAuthor)10, "当前配置的热键id是无效的,无法执行TsUiHotKeyActorComponent逻辑", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				Start();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__16))]
	private UniTask Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStart_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStart_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnEnableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiHotKeyActorComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnEnableBP"), StaticClass(), ref num, ref num2))
		{
			OnEnableBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnEnableBP_Implementation()
	{
		if (HotKeyItem != null)
		{
			RegisterAllHotKeyComponent();
			TryResetPanelConfig();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnDisableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiHotKeyActorComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnDisableBP"), StaticClass(), ref num, ref num2))
		{
			OnDisableBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnDisableBP_Implementation()
	{
		if (HotKeyItem != null)
		{
			UnRegisterAllHotKeyComponent();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnPreDestroyBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiHotKeyActorComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnPreDestroyBP"), StaticClass(), ref num, ref num2))
		{
			OnPreDestroyBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnPreDestroyBP_Implementation()
	{
		UnRegisterHotKeyItem();
		UiHotKeyState = EUiHotKeyState.Destroy;
	}

	[AsyncStateMachine(typeof(_003CRegisterHotKeyItem_003Ed__23))]
	private UniTask RegisterHotKeyItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRegisterHotKeyItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRegisterHotKeyItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryResetPanelConfig()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUsePool || UiHotKeyState < EUiHotKeyState.Start || HotKeyItem == null)
		{
			return;
		}
		TsUiNavigationPanelConfig? panelConfig = PanelConfig;
		if (panelConfig != null && ((UnrealObject)panelConfig).IsValid())
		{
			TsUiNavigationPanelConfig? panelConfig2 = PanelConfig;
			if (panelConfig2 != null)
			{
				UUIItem val = ((ULGUIBehaviour)panelConfig2).RootUIComp.Get();
				if (((val != null) ? new bool?(((UnrealObject)val).IsValid()) : ((bool?)null)) == true)
				{
					return;
				}
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("GroupName", Index);
		ref(string, object) reference = ref buffer[1];
		UUIItem val2 = ((ULGUIBehaviour)this).RootUIComp.Get();
		reference = ("Name", (val2 != null) ? val2.displayName : null);
		instance.Info((ELogModule)149, (ELogAuthor)10, "可能存在从对象池获取的情况[UiHotKeyActorComponent]", (ReadOnlySpan<(string, object)>)buffer);
		PanelConfig = UiNavigationLogic.FindUiNavigationPanelConfig(((UActorComponent)this).GetOwner());
		if (PanelConfig != null)
		{
			PanelConfig.AddHotKeyItem(HotKeyItem);
		}
	}

	private void UnRegisterHotKeyItem()
	{
		if (HotKeyItem != null)
		{
			UnRegisterAllHotKeyComponent();
			HotKeyItem.Clear();
			if (PanelConfig != null)
			{
				PanelConfig.DeleteKeyItem(HotKeyItem);
			}
		}
	}

	private void RegisterAllHotKeyComponent()
	{
		if (UiHotKeyState < EUiHotKeyState.Start || UiHotKeyState == EUiHotKeyState.Register)
		{
			return;
		}
		UiHotKeyState = EUiHotKeyState.Register;
		foreach (HotKeyComponent item in HotKeyItem.GetHotKeyComponentArray())
		{
			if (item != null)
			{
				RegisterHotKeyComponent(item);
			}
		}
	}

	private void UnRegisterAllHotKeyComponent()
	{
		if (UiHotKeyState != EUiHotKeyState.Register)
		{
			return;
		}
		UiHotKeyState = EUiHotKeyState.UnRegister;
		foreach (HotKeyComponent item in HotKeyItem.GetHotKeyComponentArray())
		{
			if (item != null)
			{
				UnRegisterHotKeyComponent(item);
			}
		}
	}

	private void RegisterHotKeyComponent(HotKeyComponent hotKeyComponent)
	{
		hotKeyComponent.RegisterMe();
		UiNavigationLogic.BindHotKeyComponentAction(hotKeyComponent, bAdd: true);
		UiNavigationLogic.BindHotKeyComponentAxis(hotKeyComponent, bAdd: true);
	}

	private void UnRegisterHotKeyComponent(HotKeyComponent hotKeyComponent)
	{
		hotKeyComponent.UnRegisterMe();
		UiNavigationLogic.BindHotKeyComponentAction(hotKeyComponent, bAdd: false);
		UiNavigationLogic.BindHotKeyComponentAxis(hotKeyComponent, bAdd: false);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiNavigation/TsUiHotKeyActorComponent.TsUiHotKeyActorComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiHotKeyActorComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiHotKeyActorComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiHotKeyActorComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_AwakeBP_Implementation()
	{
		AwakeBP_Implementation();
	}

	protected virtual void __CPPCALL_StartBP_Implementation()
	{
		StartBP_Implementation();
	}

	protected virtual void __CPPCALL_OnEnableBP_Implementation()
	{
		OnEnableBP_Implementation();
	}

	protected virtual void __CPPCALL_OnDisableBP_Implementation()
	{
		OnDisableBP_Implementation();
	}

	protected virtual void __CPPCALL_OnPreDestroyBP_Implementation()
	{
		OnPreDestroyBP_Implementation();
	}
}
