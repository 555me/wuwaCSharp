using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using CSharpScript.Game.Module.Morale.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemChildIconHandle : MarkItemComponentHandle<MarkChildIconComponent>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkChildIconComponent> _003C_003Et__builder;

		public MarkItemChildIconHandle _003C_003E4__this;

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
			MarkItemChildIconHandle markItemChildIconHandle = _003C_003E4__this;
			MarkChildIconComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (markItemChildIconHandle.ComponentInternal != null)
					{
						goto IL_0095;
					}
					markItemChildIconHandle.ComponentInternal = new MarkChildIconComponent();
					UniTask val = markItemChildIconHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_MarkChildNode_Prefab", markItemChildIconHandle.Context.MarkComponentContainer);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__2>(ref val2, ref this);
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
				componentInternal = markItemChildIconHandle.ComponentInternal;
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

	public MarkItemChildIconHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	protected override void OnUpdate()
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem markItem = Context.MarkItem;
		if (markItem.ShowSecondaryUiMultiMapIcon())
		{
			SetVisible(active: true);
			markItem.ChildIconPath = UiResourceConfig.Instance.GetResourcePath(markItem.IsSelectThisFloor ? "SP_MarkMultiMapSelect" : "SP_MarkMultiMap");
			return;
		}
		IMarkConfig config = markItem.Config;
		if (config != null)
		{
			EMarkRelativeSubType? relativeSubType = config.RelativeSubType;
			if (relativeSubType.HasValue && relativeSubType == EMarkRelativeSubType.MoraleFlag)
			{
				MoraleAreaFlagData? flagDataByMarkId = MoraleModel.Instance.GetFlagDataByMarkId(config.MarkId);
				if (flagDataByMarkId != null && flagDataByMarkId.HasBoxCanGet())
				{
					SetVisible(active: true);
					markItem.ChildIconPath = UiResourceConfig.Instance.GetResourcePath("SP_MarkGift");
					return;
				}
			}
		}
		SetVisible(active: false);
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__2))]
	protected override UniTask<MarkChildIconComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkChildIconComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkChildIconComponent GetOrCreateComponent()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<MarkChildIconComponent>(LoadComponentAsync(), (Action<MarkChildIconComponent>)((MarkChildIconComponent _) =>
			{
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				MarkChildIconComponent? componentInternal = ComponentInternal;
				if (componentInternal != null)
				{
					UUIItem? rootItem = componentInternal.GetRootItem();
					if (rootItem != null)
					{
						FVectorDouble val = Context.MarkItem.CornerScaleVector.ToUeVector(false);
						FVector val2 = FVectorDouble.op_Implicit(ref val);
						rootItem.SetUIRelativeScale3D(ref val2);
					}
				}
				ApplyModified();
			}));
		}
		return ComponentInternal;
	}

	protected override void OnSetVisible(bool active)
	{
		Context.MarkItem.ShowChildIcon = active;
	}

	protected override void OnApplyModified()
	{
		if (!Visible && !VisibleDirty)
		{
			return;
		}
		MarkChildIconComponent orCreateComponent = GetOrCreateComponent();
		if (IsComponentValid(orCreateComponent))
		{
			if (Visible)
			{
				orCreateComponent.Icon = Context.MarkItem.ChildIconPath;
			}
			if (VisibleDirty)
			{
				bool visible = Visible;
				CleanVisibleDirty();
				MarkItemComponentHandle<MarkChildIconComponent>.SetComponentActive(orCreateComponent, visible);
			}
		}
	}
}
