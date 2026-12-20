using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FullScreenEffectView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FullScreenEffectView _003C_003E4__this;

		public int priority;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FullScreenEffectView fullScreenEffectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					FullScreenEffectView fullScreenEffectView2 = _003C_003E4__this;
					UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
					fullScreenEffectView.HandleId = LguiPrefabManager.Instance.LoadPrefabByResourceIdAsync(fullScreenEffectView.Path, UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop), (AActor? actor, string _, ELguiLoadResultType _1) =>
					{
						fullScreenEffectView2.SetRootActor(actor);
						customPromise.TrySetResult();
					}, "js_undefined", (EResourceLoadPriority)100);
					fullScreenEffectView.Priority = priority;
					fullScreenEffectView.Path = path;
					UniTask task = customPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__9>(ref val, ref this);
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

	protected UUIItem? RootItem;

	protected AActor? RootActor;

	public int Priority;

	public string Path = string.Empty;

	private bool Visibility = true;

	private TimerHandle? NiagaraComponentDelayId;

	private readonly HashSet<int> NiagaraSet = new HashSet<int>();

	private int HandleId;

	private const int DELAY_TIME = 100;

	[AsyncStateMachine(typeof(_003CInit_003Ed__9))]
	public UniTask Init(string path, int priority)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.priority = priority;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetEffectVisibility(bool visibility, bool eventControl)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if (eventControl)
		{
			if (visibility)
			{
				NiagaraComponentDelayId = TimerSystem.Instance.Delay((TTimerAction)BindEffectEven, 100f, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				UnBindEffectEvent();
			}
		}
		if (Visibility != visibility)
		{
			RootItem.SetIsUIActive(visibility);
			Visibility = visibility;
		}
	}

	private void SetRootActor(AActor actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		UUIItem rootItem = (UUIItem)actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		RootActor = actor;
		RootItem = rootItem;
	}

	public static int Compare(FullScreenEffectView a, FullScreenEffectView b)
	{
		return b.Priority - a.Priority;
	}

	public void Destroy()
	{
		LguiPrefabManager.Instance.CancelAsyncLoad(HandleId);
		NiagaraSet.Clear();
		ActorSystem.Instance.Put("FullScreenEffectView.Destroy", RootActor, (TClearFunction)null);
	}

	private void BindEffectEven(float _)
	{
		NiagaraSet.Clear();
	}

	private void UnBindEffectEvent()
	{
		if (TimerSystem.Instance.Has(NiagaraComponentDelayId))
		{
			TimerSystem.Instance.Remove(NiagaraComponentDelayId);
		}
		NiagaraSet.Clear();
		NiagaraComponentDelayId = null;
	}

	public void DeActive()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(RootActor, TSubclassOf<UActorComponent>.op_Implicit(UUINiagara.StaticClass()), false);
		for (int i = 0; i < componentsInChildren.Num(); i++)
		{
			UUINiagara val = (UUINiagara)componentsInChildren.Get(i);
			if (val != null)
			{
				val.DeactivateSystem();
			}
		}
	}

	public bool IsEffectPlay()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(RootActor, TSubclassOf<UActorComponent>.op_Implicit(UUINiagara.StaticClass()), false);
		for (int i = 0; i < componentsInChildren.Num(); i++)
		{
			if ((int)(UUINiagara)componentsInChildren.Get(i) != 0)
			{
				return true;
			}
		}
		return false;
	}
}
