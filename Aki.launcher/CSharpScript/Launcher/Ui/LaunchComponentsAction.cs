using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Ui.HotFix;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Launcher.Ui;

public class LaunchComponentsAction
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0<TChildComponentAction> where TChildComponentAction : LaunchComponentsAction, new()
	{
		public TChildComponentAction componentAction;

		internal void _003CAttachElementAsyncFromPath_003Eb__0(AActor actor)
		{
			componentAction.SetRootActorLaunchComponentsAction(actor);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAttachElementAsyncFromPath_003Ed__31<TChildComponentAction> : IAsyncStateMachine where TChildComponentAction : LaunchComponentsAction, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TChildComponentAction> _003C_003Et__builder;

		public string path;

		public LaunchComponentsAction _003C_003E4__this;

		public int index;

		private _003C_003Ec__DisplayClass31_0<TChildComponentAction> _003C_003E8__1;

		private Awaiter<AActor> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LaunchComponentsAction launchComponentsAction = _003C_003E4__this;
			TChildComponentAction result;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass31_0<TChildComponentAction>();
					_003C_003E8__1.componentAction = new TChildComponentAction();
					val = LaunchUtil.LoadResourceAsync(path, (UObject?)(object)UObjectExtensions.GetWorld((UObject)(object)launchComponentsAction.RootActor), launchComponentsAction.RootActor.RootComponent, (AActor actor) =>
					{
						_003C_003E8__1.componentAction.SetRootActorLaunchComponentsAction(actor);
					}, "Launch.Ui").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CAttachElementAsyncFromPath_003Ed__31<TChildComponentAction>>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				launchComponentsAction.ElementMap[index] = _003C_003E8__1.componentAction;
				result = _003C_003E8__1.componentAction;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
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

	private bool IsClearData;

	protected UUIItem? RootItem;

	protected AActor? RootActor;

	private ULGUIComponentsRegistry? ComponentsRegistry;

	protected Dictionary<int, LaunchComponentsAction> ElementMap = new Dictionary<int, LaunchComponentsAction>();

	protected HotFixSequencePlayer? SequencePlayer;

	protected bool IsClear => IsClearData;

	protected virtual void OnStart()
	{
	}

	protected virtual void OnBeforeDestroy()
	{
	}

	public void SetRootActorLaunchComponentsAction(AActor actor)
	{
		InitRootActor(actor);
		InitSequencePlayer();
		CheckHasRegistry();
		OnStart();
	}

	private void InitRootActor(AActor actor)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		RootActor = actor;
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		RootItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
	}

	private void InitSequencePlayer()
	{
		SequencePlayer = new HotFixSequencePlayer(RootItem);
	}

	private void CheckHasRegistry()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = RootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass()));
		ComponentsRegistry = (ULGUIComponentsRegistry?)(object)((componentByClass is ULGUIComponentsRegistry) ? componentByClass : null);
		if (ComponentsRegistry != null)
		{
			ComponentsRegistry.TsClassName = GetType().Name;
		}
	}

	public TChildComponentAction GetElement<TChildComponentAction>(int index) where TChildComponentAction : LaunchComponentsAction
	{
		return (TChildComponentAction)ElementMap[index];
	}

	protected UUIItem? GetItem(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			return (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
		}
		return null;
	}

	protected UUITexture? GetTexture(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass()));
			return (UUITexture?)(object)((componentByClass is UUITexture) ? componentByClass : null);
		}
		return null;
	}

	protected UUIText? GetText(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()));
			return (UUIText?)(object)((componentByClass is UUIText) ? componentByClass : null);
		}
		return null;
	}

	protected UUISprite? GetSprite(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISprite.StaticClass()));
			return (UUISprite?)(object)((componentByClass is UUISprite) ? componentByClass : null);
		}
		return null;
	}

	protected UUIButtonComponent? GetButton(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
			return (UUIButtonComponent?)(object)((componentByClass is UUIButtonComponent) ? componentByClass : null);
		}
		return null;
	}

	protected UUIExtendToggle? GetExtendToggle(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
			return (UUIExtendToggle?)(object)((componentByClass is UUIExtendToggle) ? componentByClass : null);
		}
		return null;
	}

	protected UUILayoutBase? GetLayout(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
			return (UUILayoutBase?)(object)((componentByClass is UUILayoutBase) ? componentByClass : null);
		}
		return null;
	}

	protected UUIDynScrollViewComponent? GetUIDynScrollViewComponent(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDynScrollViewComponent.StaticClass()));
			return (UUIDynScrollViewComponent?)(object)((componentByClass is UUIDynScrollViewComponent) ? componentByClass : null);
		}
		return null;
	}

	protected UUIScrollViewWithScrollbarComponent? GetUiScrollViewWithScrollBar(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIScrollViewWithScrollbarComponent.StaticClass()));
			return (UUIScrollViewWithScrollbarComponent?)(object)((componentByClass is UUIScrollViewWithScrollbarComponent) ? componentByClass : null);
		}
		return null;
	}

	protected UUIScrollbarComponent? GetUiScrollbarComponent(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent != null)
		{
			UActorComponent componentByClass = actorFromRegistryComponent.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIScrollbarComponent.StaticClass()));
			return (UUIScrollbarComponent?)(object)((componentByClass is UUIScrollbarComponent) ? componentByClass : null);
		}
		return null;
	}

	private AActor? GetActorFromRegistryComponent(int index)
	{
		if (ComponentsRegistry == null || index >= ComponentsRegistry.Components.Num())
		{
			return null;
		}
		return ComponentsRegistry.Components.Get(index);
	}

	public void SetActive(bool visibility)
	{
		if (RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			return;
		}
		bool flag = RootItem.IsUIActiveSelf();
		RootItem.SetUIActive(visibility);
		if (flag != visibility)
		{
			if (visibility)
			{
				OnShow();
			}
			else
			{
				OnHide();
			}
		}
	}

	protected virtual void OnShow()
	{
	}

	protected virtual void OnHide()
	{
	}

	public UUIItem? GetRootItem()
	{
		return RootItem;
	}

	public TChildComponentAction? AttachElement<TChildComponentAction>(int index) where TChildComponentAction : LaunchComponentsAction, new()
	{
		AActor actorFromRegistryComponent = GetActorFromRegistryComponent(index);
		if (actorFromRegistryComponent == null)
		{
			return null;
		}
		TChildComponentAction val = new TChildComponentAction();
		val.SetRootActorLaunchComponentsAction(actorFromRegistryComponent);
		ElementMap[index] = val;
		return val;
	}

	[AsyncStateMachine(typeof(_003CAttachElementAsyncFromPath_003Ed__31<>))]
	public unsafe UniTask<TChildComponentAction> AttachElementAsyncFromPath<TChildComponentAction>(int index, string path) where TChildComponentAction : LaunchComponentsAction, new()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CAttachElementAsyncFromPath_003Ed__31<TChildComponentAction> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<TChildComponentAction>.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.path = path;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CAttachElementAsyncFromPath_003Ed__31<TChildComponentAction>>*)(&obj._003C_003Et__builder))->Start<_003CAttachElementAsyncFromPath_003Ed__31<TChildComponentAction>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool DestroyTemp()
	{
		if (IsClearData)
		{
			return false;
		}
		OnBeforeDestroy();
		ClearElementMap();
		ClearSequencePlayer();
		IsClearData = true;
		return true;
	}

	private void ClearElementMap()
	{
		foreach (KeyValuePair<int, LaunchComponentsAction> item in ElementMap)
		{
			item.Value.Destroy();
		}
		ElementMap.Clear();
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.ClearSequence();
	}

	public virtual void Destroy()
	{
		DestroyTemp();
		if (RootActor != null)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(RootActor, true);
		}
		RootActor = null;
		RootItem = null;
	}
}
