using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components.SubComponents;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class PhantomArenaNpcMarkItemSelectHandle : MarkItemSelectHandle
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkSelectComponent> _003C_003Et__builder;

		public PhantomArenaNpcMarkItemSelectHandle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaNpcMarkItemSelectHandle phantomArenaNpcMarkItemSelectHandle = _003C_003E4__this;
			MarkSelectComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (MapModel.Instance.IsExtraUiMarkType(EMapType.WorldMap, EMarkType.PhantomArenaNpc))
						{
							if (phantomArenaNpcMarkItemSelectHandle.PhantomArenaSelectComponent == null)
							{
								val = (phantomArenaNpcMarkItemSelectHandle.ComponentInternal = (phantomArenaNpcMarkItemSelectHandle.PhantomArenaSelectComponent = new PhantomArenaNpcMarkSelectComponent())).CreateByPoolResourceIdAsync("UiItem_SoundRemnantArenaNpc_Select", phantomArenaNpcMarkItemSelectHandle.Context.MarkRootItem);
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__3>(ref val2, ref this);
									return;
								}
								goto IL_00b7;
							}
							phantomArenaNpcMarkItemSelectHandle.ComponentInternal = phantomArenaNpcMarkItemSelectHandle.PhantomArenaSelectComponent;
						}
						else
						{
							if (phantomArenaNpcMarkItemSelectHandle.NormalComponent == null)
							{
								val = (phantomArenaNpcMarkItemSelectHandle.ComponentInternal = (phantomArenaNpcMarkItemSelectHandle.NormalComponent = new MarkSelectComponent())).CreateByPoolResourceIdAsync("UiItem_MarkChoose_Prefab", phantomArenaNpcMarkItemSelectHandle.Context.MarkComponentContainer);
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__3>(ref val2, ref this);
									return;
								}
								goto IL_015f;
							}
							phantomArenaNpcMarkItemSelectHandle.ComponentInternal = phantomArenaNpcMarkItemSelectHandle.NormalComponent;
						}
						goto IL_0174;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00b7;
				IL_015f:
				val2.GetResult();
				goto IL_0174;
				IL_0174:
				componentInternal = phantomArenaNpcMarkItemSelectHandle.ComponentInternal;
				goto end_IL_000e;
				IL_00b7:
				val2.GetResult();
				goto IL_0174;
				end_IL_000e:;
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

	private MarkSelectComponent? NormalComponent;

	private PhantomArenaNpcMarkSelectComponent? PhantomArenaSelectComponent;

	public PhantomArenaNpcMarkItemSelectHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__3))]
	protected override UniTask<MarkSelectComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkSelectComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkSelectComponent GetOrCreateComponent()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (MapModel.Instance.IsExtraUiMarkType(EMapType.WorldMap, EMarkType.PhantomArenaNpc))
		{
			if (PhantomArenaSelectComponent == null)
			{
				UniTaskExtensions.ContinueWith<MarkSelectComponent>(LoadComponentAsync(), (Action<MarkSelectComponent>)((MarkSelectComponent _) =>
				{
					ApplyModified();
				}));
				return ComponentInternal;
			}
			ComponentInternal = PhantomArenaSelectComponent;
		}
		else
		{
			if (NormalComponent == null)
			{
				UniTaskExtensions.ContinueWith<MarkSelectComponent>(LoadComponentAsync(), (Action<MarkSelectComponent>)((MarkSelectComponent _) =>
				{
					ApplyModified();
				}));
				return ComponentInternal;
			}
			ComponentInternal = NormalComponent;
		}
		return ComponentInternal;
	}

	protected override void DestroyComponent()
	{
		if (NormalComponent != null)
		{
			NormalComponent.RecycleToPool();
			NormalComponent = null;
		}
		if (PhantomArenaSelectComponent != null)
		{
			PhantomArenaSelectComponent.RecycleToPool();
			PhantomArenaSelectComponent = null;
		}
		ComponentInternal = null;
	}

	protected override void OnApplyModified()
	{
		if (VisibleDirty)
		{
			MarkSelectComponent orCreateComponent = GetOrCreateComponent();
			if (IsComponentValid(orCreateComponent))
			{
				bool visible = Visible;
				CleanVisibleDirty();
				MarkItemComponentHandle<MarkSelectComponent>.SetComponentActive(orCreateComponent, visible);
			}
		}
	}
}
