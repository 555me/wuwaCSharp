using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class EnrichmentAreaItemRangeHandle : MarkItemRangeHandle<MarkBlueRangeImageComponent>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkBlueRangeImageComponent> _003C_003Et__builder;

		public EnrichmentAreaItemRangeHandle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EnrichmentAreaItemRangeHandle enrichmentAreaItemRangeHandle = _003C_003E4__this;
			MarkBlueRangeImageComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (enrichmentAreaItemRangeHandle.ComponentInternal != null)
					{
						goto IL_0095;
					}
					enrichmentAreaItemRangeHandle.ComponentInternal = new MarkBlueRangeImageComponent();
					UniTask val = enrichmentAreaItemRangeHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_ProbeArea", enrichmentAreaItemRangeHandle.Context.MarkParentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__1>(ref val2, ref this);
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
				goto IL_0095;
				IL_0095:
				componentInternal = enrichmentAreaItemRangeHandle.ComponentInternal;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(componentInternal);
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

	public EnrichmentAreaItemRangeHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__1))]
	protected override UniTask<MarkBlueRangeImageComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkBlueRangeImageComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkBlueRangeImageComponent GetOrCreateComponent()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<MarkBlueRangeImageComponent>(LoadComponentAsync(), (Action<MarkBlueRangeImageComponent>)((MarkBlueRangeImageComponent _) =>
			{
				ApplyModified();
			}));
		}
		return ComponentInternal;
	}

	protected override void OnResetRangeComponent(MarkRangeImageComponent rangeComponent)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		EMarkType markType = Context.MarkItem.MarkType;
		EventSystem.Instance.Emit(EEventName.TakeMarkComponentExitContainer, markType, EMarkPriorityType.OthersLevel);
		UUIItem val = ComponentInternal?.GetRootItem();
		if (val != null)
		{
			EventSystem.Instance.Emit<UUIItem, EMarkType, EMarkPriorityType>(EEventName.TakeMarkComponentEnterContainer, val, markType, EMarkPriorityType.OthersLevel);
		}
		base.OnResetRangeComponent(rangeComponent);
		Vector2D val2 = Vector2D.Create(Context.MarkItem.UiPosition.X, Context.MarkItem.UiPosition.Y);
		UUIItem? rootItem = rangeComponent.GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(val2.ToUeVector2D(false));
		}
	}

	protected override void DestroyComponent()
	{
		if (ComponentInternal != null)
		{
			ComponentInternal.RecycleToPool();
			EventSystem.Instance.Emit(EEventName.TakeMarkComponentExitContainer, Context.MarkItem.MarkType, EMarkPriorityType.OthersLevel);
			ComponentInternal = null;
		}
	}
}
