using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemRangeHandle<T> : MarkItemComponentHandle<T> where T : MarkPanelBase, new()
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public MarkItemRangeHandle<T> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItemRangeHandle<T> markItemRangeHandle = _003C_003E4__this;
			T componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (markItemRangeHandle.ComponentInternal != null)
					{
						goto IL_00a2;
					}
					markItemRangeHandle.ComponentInternal = new T();
					UniTask val = markItemRangeHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_MarkArea_Prefab", markItemRangeHandle.Context.MarkComponentContainer);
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
				goto IL_00a2;
				IL_00a2:
				componentInternal = markItemRangeHandle.ComponentInternal;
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

	public MarkItemRangeHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(MarkItemRangeHandle<>._003CLoadComponentAsync_003Ed__1))]
	protected override UniTask<T> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override T GetOrCreateComponent()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<T>(LoadComponentAsync(), (Action<T>)((T _) =>
			{
				ApplyModified();
			}));
		}
		return ComponentInternal;
	}

	protected override void OnApplyModified()
	{
		if (VisibleDirty)
		{
			MarkRangeImageComponent markRangeImageComponent = GetOrCreateComponent() as MarkRangeImageComponent;
			if (IsComponentValid(markRangeImageComponent as T))
			{
				bool visible = Visible;
				CleanVisibleDirty();
				ResetRangeComponent(markRangeImageComponent);
				MarkItemComponentHandle<T>.SetComponentActive(markRangeImageComponent, visible);
			}
		}
	}

	private void ResetRangeComponent(MarkRangeImageComponent rangeComponent)
	{
		float num = Context.MarkItem.RangeSize * 2f;
		UUIItem? rangeArea = rangeComponent.RangeArea;
		if (rangeArea != null)
		{
			rangeArea.SetWidth(num);
		}
		UUIItem? rangeArea2 = rangeComponent.RangeArea;
		if (rangeArea2 != null)
		{
			rangeArea2.SetHeight(num);
		}
		UUITexture? rangeImage = rangeComponent.RangeImage;
		if (rangeImage != null)
		{
			((UUIItem)rangeImage).SetWidth(num);
		}
		UUITexture? rangeImage2 = rangeComponent.RangeImage;
		if (rangeImage2 != null)
		{
			((UUIItem)rangeImage2).SetHeight(num);
		}
		OnResetRangeComponent(rangeComponent);
	}

	protected virtual void OnResetRangeComponent(MarkRangeImageComponent rangeComponent)
	{
	}
}
