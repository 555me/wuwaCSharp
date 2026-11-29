using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.HotPatch;
using CSharpScript.Launcher.InputDevice;
using CSharpScript.Launcher.PlayerInput;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Launcher/PlayerInput/TsHotPatchPanelConfig.TsHotPatchPanelConfig_C")]
public class TsHotPatchPanelConfig : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	private TInputAction InputAction;

	private TInputAxis InputAxis;

	private Dictionary<string, List<UUIItem>>? RegisterActionMap;

	private Dictionary<string, List<UUIScrollViewWithScrollbarComponent>>? RegisterAxisMap;

	private List<(string, UUITexture)>? TextureList;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Launcher/PlayerInput/TsHotPatchPanelConfig.TsHotPatchPanelConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ActionMap;

	private TMap<AActor, SHotPatchGamepad>? _ActionMap;

	private static int __PropertyOffset_AxisMap;

	private TMap<AActor, string>? _AxisMap;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<AActor, SHotPatchGamepad> ActionMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ActionMap ?? (_ActionMap = new TMap<AActor, SHotPatchGamepad>(((UnrealObject)this).NativePtr + __PropertyOffset_ActionMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<AActor, string> AxisMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AxisMap ?? (_AxisMap = new TMap<AActor, string>(((UnrealObject)this).NativePtr + __PropertyOffset_AxisMap, (UnrealObject)(object)this));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void AwakeBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsHotPatchPanelConfig) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AwakeBP"), StaticClass(), ref num, ref num2))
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
		InputAction = (bool bPress, string actionName) =>
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			List<UUIItem> list = RegisterActionMap[actionName];
			for (int i = 0; i < list.Count; i++)
			{
				UUIItem val = list[i];
				if (val.IsUIActiveInHierarchy())
				{
					AActor owner = ((UActorComponent)val).GetOwner();
					UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass())) : null);
					UUIButtonComponent val2 = (UUIButtonComponent)(object)((obj is UUIButtonComponent) ? obj : null);
					if (val2 == null || ((UUISelectableComponent)val2).GetSelfInteractive())
					{
						HotPatchEventSystem.Instance.SimulationPointerDownUp(val, bPress);
					}
				}
			}
		};
		InputAxis = (float value, string axisName) =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			List<UUIScrollViewWithScrollbarComponent> list = RegisterAxisMap[axisName];
			for (int i = 0; i < list.Count; i++)
			{
				UUIScrollViewWithScrollbarComponent val = list[i];
				if (((ULGUIBehaviour)val).RootUIComp.Get().IsUIActiveInHierarchy())
				{
					((UUIScrollViewComponent)val).SetVelocity(value * 800f);
				}
			}
		};
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnEnableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsHotPatchPanelConfig) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnEnableBP"), StaticClass(), ref num, ref num2))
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
		RegisterTextureMap();
		HotPatchInputManager.Instance.InsertPanelConfig(this);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnDisableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsHotPatchPanelConfig) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnDisableBP"), StaticClass(), ref num, ref num2))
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
		HotPatchInputManager.Instance.RemovePanelConfig(this);
		UnRegisterTextureMap();
	}

	private void RegisterTextureMap()
	{
		TextureList = new List<(string, UUITexture)>();
		for (int i = 0; i < ActionMap.Num(); i++)
		{
			AActor key = ActionMap.GetKey(i);
			SHotPatchGamepad sHotPatchGamepad = ActionMap.Get(key);
			if (!((UnrealScriptStructProxy)(object)sHotPatchGamepad == (UnrealScriptStructProxy)null) && sHotPatchGamepad.TextureActor != null && sHotPatchGamepad.TextureActor.UITexture != null)
			{
				TextureList.Add((sHotPatchGamepad.ActionName, sHotPatchGamepad.TextureActor.UITexture));
			}
		}
	}

	private void UnRegisterTextureMap()
	{
		TextureList = new List<(string, UUITexture)>();
	}

	private void RegisterAction()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		RegisterActionMap = new Dictionary<string, List<UUIItem>>();
		for (int i = 0; i < ActionMap.Num(); i++)
		{
			AActor key = ActionMap.GetKey(i);
			SHotPatchGamepad sHotPatchGamepad = ActionMap.Get(key);
			if ((UnrealScriptStructProxy)(object)sHotPatchGamepad == (UnrealScriptStructProxy)null)
			{
				continue;
			}
			UActorComponent componentByClass = key.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			UUIItem val = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
			if (val != null)
			{
				if (!RegisterActionMap.TryGetValue(sHotPatchGamepad.ActionName, out List<UUIItem> value))
				{
					value = new List<UUIItem>();
					RegisterActionMap[sHotPatchGamepad.ActionName] = value;
					HotPatchInputManager.Instance.RegisterInputAction(sHotPatchGamepad.ActionName, InputAction);
				}
				value.Add(val);
			}
		}
	}

	private void RegisterAxis()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		RegisterAxisMap = new Dictionary<string, List<UUIScrollViewWithScrollbarComponent>>();
		for (int i = 0; i < AxisMap.Num(); i++)
		{
			AActor key = AxisMap.GetKey(i);
			string text = AxisMap.Get(key);
			if (text == null)
			{
				continue;
			}
			UActorComponent componentByClass = key.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIScrollViewWithScrollbarComponent.StaticClass()));
			UUIScrollViewWithScrollbarComponent val = (UUIScrollViewWithScrollbarComponent)(object)((componentByClass is UUIScrollViewWithScrollbarComponent) ? componentByClass : null);
			if (val != null)
			{
				if (!RegisterAxisMap.TryGetValue(text, out List<UUIScrollViewWithScrollbarComponent> value))
				{
					value = new List<UUIScrollViewWithScrollbarComponent>();
					RegisterAxisMap[text] = value;
					HotPatchInputManager.Instance.RegisterInputAxis(text, InputAxis);
				}
				value.Add(val);
			}
		}
	}

	private void UnRegisterAction()
	{
		if (RegisterActionMap == null)
		{
			return;
		}
		foreach (string key in RegisterActionMap.Keys)
		{
			HotPatchInputManager.Instance.UnRegisterInputAction(key, InputAction);
		}
		RegisterActionMap.Clear();
	}

	private void UnRegisterAxis()
	{
		if (RegisterAxisMap == null)
		{
			return;
		}
		foreach (string key in RegisterAxisMap.Keys)
		{
			HotPatchInputManager.Instance.UnRegisterInputAxis(key, InputAxis);
		}
		RegisterAxisMap.Clear();
	}

	public void RegisterActionAndAxis()
	{
		RegisterAction();
		RegisterAxis();
	}

	public void UnRegisterActionAndAxis()
	{
		UnRegisterAction();
		UnRegisterAxis();
	}

	public void RefreshTexture()
	{
		for (int i = 0; i < TextureList.Count; i++)
		{
			(string, UUITexture) tuple = TextureList[i];
			if (!InputDevice.Instance.IsInGamepad())
			{
				((UUIItem)tuple.Item2).SetUIActive(false);
				continue;
			}
			UTexture textureByActionName = HotPatchInputManager.Instance.GetTextureByActionName(tuple.Item1);
			if (textureByActionName != null)
			{
				((UUIItem)tuple.Item2).SetUIActive(true);
				((UUITextureBase)tuple.Item2).SetTexture(textureByActionName);
				((UUITextureBase)tuple.Item2).SetSizeFromTexture();
			}
		}
	}

	public void HideTexture()
	{
		for (int i = 0; i < TextureList.Count; i++)
		{
			((UUIItem)TextureList[i].Item2).SetUIActive(false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Launcher/PlayerInput/TsHotPatchPanelConfig.TsHotPatchPanelConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsHotPatchPanelConfig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsHotPatchPanelConfig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsHotPatchPanelConfig(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_AwakeBP_Implementation()
	{
		AwakeBP_Implementation();
	}

	protected virtual void __CPPCALL_OnEnableBP_Implementation()
	{
		OnEnableBP_Implementation();
	}

	protected virtual void __CPPCALL_OnDisableBP_Implementation()
	{
		OnDisableBP_Implementation();
	}
}
