using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class TreasureBoxDetectorItemRangeHandle : MarkItemComponentHandle<MarkDetectorRangeImageComponent>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkDetectorRangeImageComponent> _003C_003Et__builder;

		public TreasureBoxDetectorItemRangeHandle _003C_003E4__this;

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
			TreasureBoxDetectorItemRangeHandle treasureBoxDetectorItemRangeHandle = _003C_003E4__this;
			MarkDetectorRangeImageComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (treasureBoxDetectorItemRangeHandle.ComponentInternal != null)
					{
						goto IL_0095;
					}
					treasureBoxDetectorItemRangeHandle.ComponentInternal = new MarkDetectorRangeImageComponent();
					UniTask val = treasureBoxDetectorItemRangeHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_ProbeArea", treasureBoxDetectorItemRangeHandle.Context.MarkParentItem);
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
				componentInternal = treasureBoxDetectorItemRangeHandle.ComponentInternal;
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

	public TreasureBoxDetectorItemRangeHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__1))]
	protected override UniTask<MarkDetectorRangeImageComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkDetectorRangeImageComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkDetectorRangeImageComponent GetOrCreateComponent()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<MarkDetectorRangeImageComponent>(LoadComponentAsync(), (Action<MarkDetectorRangeImageComponent>)((MarkDetectorRangeImageComponent _) =>
			{
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				if (ComponentInternal != null)
				{
					MarkDetectorRangeImageComponent? componentInternal = ComponentInternal;
					Vector2D val = Vector2D.Create(Context.MarkItem.UiPosition.X, Context.MarkItem.UiPosition.Y);
					UUIItem? rootItem = componentInternal.GetRootItem();
					if (rootItem != null)
					{
						rootItem.SetAnchorOffset(val.ToUeVector2D(false));
					}
					float num = (float)ConfigCommonParamById.GetIntConfig("TreasureBoxDetectionMaxDistance").Value / 100f * 2f;
					((UUIItem)componentInternal.RangeImage).SetWidth(num);
					((UUIItem)componentInternal.RangeImage).SetHeight(num);
					UUIItem? rootItem2 = componentInternal.GetRootItem();
					if (rootItem2 != null)
					{
						rootItem2.SetHierarchyIndex(0);
					}
					ApplyModified();
				}
			}));
		}
		return ComponentInternal;
	}

	public void UpdateRangeScale()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (Visible)
		{
			MarkDetectorRangeImageComponent orCreateComponent = GetOrCreateComponent();
			orCreateComponent.SetRangeScale(1.0, 1.0, 1.0);
			Vector2D val = Vector2D.Create(Context.MarkItem.UiPosition.X, Context.MarkItem.UiPosition.Y);
			UUIItem? rootItem = orCreateComponent.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAnchorOffset(val.ToUeVector2D(false));
			}
		}
	}

	protected override void OnApplyModified()
	{
		if (VisibleDirty)
		{
			MarkDetectorRangeImageComponent orCreateComponent = GetOrCreateComponent();
			if (IsComponentValid(orCreateComponent))
			{
				bool visible = Visible;
				CleanVisibleDirty();
				UpdateRangeScale();
				MarkItemComponentHandle<MarkDetectorRangeImageComponent>.SetComponentActive(orCreateComponent, visible);
			}
		}
	}
}
