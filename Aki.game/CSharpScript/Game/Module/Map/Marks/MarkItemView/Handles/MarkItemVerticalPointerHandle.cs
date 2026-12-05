using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemVerticalPointerHandle : MarkItemComponentHandle<MarkVerticalPointerComponent>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkVerticalPointerComponent> _003C_003Et__builder;

		public MarkItemVerticalPointerHandle _003C_003E4__this;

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
			MarkItemVerticalPointerHandle markItemVerticalPointerHandle = _003C_003E4__this;
			MarkVerticalPointerComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (markItemVerticalPointerHandle.ComponentInternal != null)
					{
						goto IL_0095;
					}
					markItemVerticalPointerHandle.ComponentInternal = new MarkVerticalPointerComponent();
					UniTask val = markItemVerticalPointerHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_MarkArrow_Prefab", markItemVerticalPointerHandle.Context.MarkRootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__6>(ref val2, ref this);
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
				componentInternal = markItemVerticalPointerHandle.ComponentInternal;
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

	private const float POINTER_RANGE = 2000f;

	private EVerticalPointerType _pointerTypeInner;

	private bool _pointerTypeDirtyInner;

	public MarkItemVerticalPointerHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	public void UpdateVerticalPointerType(Vector selfPosition, Vector playerPosition)
	{
		if (Context.MarkItem.EnableVerticalPointer)
		{
			EVerticalPointerType verticalPointerType = GetVerticalPointerType(selfPosition, playerPosition);
			if (_pointerTypeInner != verticalPointerType)
			{
				_pointerTypeInner = verticalPointerType;
				_pointerTypeDirtyInner = true;
			}
			SetVisible(verticalPointerType != EVerticalPointerType.None);
		}
		else
		{
			SetVisible(active: false);
		}
	}

	private EVerticalPointerType GetVerticalPointerType(Vector selfPosition, Vector playerPosition)
	{
		if (Context.MarkItem.MapType == EMapType.WorldMap)
		{
			return EVerticalPointerType.None;
		}
		double num = selfPosition.Z - playerPosition.Z;
		if (Math.Abs(num) < 2000.0)
		{
			return EVerticalPointerType.None;
		}
		if (num < 0.0)
		{
			return EVerticalPointerType.Up;
		}
		return EVerticalPointerType.Down;
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__6))]
	protected override UniTask<MarkVerticalPointerComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkVerticalPointerComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkVerticalPointerComponent GetOrCreateComponent()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<MarkVerticalPointerComponent>(LoadComponentAsync(), (Action<MarkVerticalPointerComponent>)((MarkVerticalPointerComponent _) =>
			{
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				if (ComponentInternal != null)
				{
					CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem markItem = Context.MarkItem;
					MarkVerticalPointerComponent? componentInternal = ComponentInternal;
					if (componentInternal != null)
					{
						UUIItem? rootItem = componentInternal.GetRootItem();
						if (rootItem != null)
						{
							FVectorDouble val = markItem.CornerScaleVector.ToUeVector(false);
							FVector val2 = FVectorDouble.op_Implicit(ref val);
							rootItem.SetUIRelativeScale3D(ref val2);
						}
					}
					ApplyModified();
				}
			}));
		}
		return ComponentInternal;
	}

	protected override void OnApplyModified()
	{
		if (VisibleDirty || _pointerTypeDirtyInner)
		{
			MarkVerticalPointerComponent orCreateComponent = GetOrCreateComponent();
			if (IsComponentValid(orCreateComponent))
			{
				bool visible = Visible;
				CleanVisibleDirty();
				_pointerTypeDirtyInner = false;
				orCreateComponent.SetPointerType(_pointerTypeInner);
				MarkItemComponentHandle<MarkVerticalPointerComponent>.SetComponentActive(orCreateComponent, visible);
			}
		}
	}

	public override void ResetVisibleState()
	{
		base.ResetVisibleState();
		_pointerTypeInner = EVerticalPointerType.None;
		_pointerTypeDirtyInner = false;
	}

	protected override void OnDispose()
	{
		DestroyComponent();
		base.OnDispose();
	}
}
