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

public class RedNameMonsterMarkItemSelectHandle : MarkItemSelectHandle
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkSelectComponent> _003C_003Et__builder;

		public RedNameMonsterMarkItemSelectHandle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMarkItemSelectHandle redNameMonsterMarkItemSelectHandle = _003C_003E4__this;
			MarkSelectComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (IsRedNameMonsterExtraUi())
						{
							if (redNameMonsterMarkItemSelectHandle.ExtraUiComponent == null)
							{
								val = (redNameMonsterMarkItemSelectHandle.ComponentInternal = (redNameMonsterMarkItemSelectHandle.ExtraUiComponent = new RedNameMonsterMarkSelectComponent())).CreateByPoolResourceIdAsync("UiItem_HongmingMarkChoose", redNameMonsterMarkItemSelectHandle.Context.MarkRootItem);
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__3>(ref val2, ref this);
									return;
								}
								goto IL_00ac;
							}
							redNameMonsterMarkItemSelectHandle.ComponentInternal = redNameMonsterMarkItemSelectHandle.ExtraUiComponent;
						}
						else
						{
							if (redNameMonsterMarkItemSelectHandle.NormalComponent == null)
							{
								val = (redNameMonsterMarkItemSelectHandle.ComponentInternal = (redNameMonsterMarkItemSelectHandle.NormalComponent = new MarkSelectComponent())).CreateByPoolResourceIdAsync("UiItem_MarkChoose_Prefab", redNameMonsterMarkItemSelectHandle.Context.MarkComponentContainer);
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__3>(ref val2, ref this);
									return;
								}
								goto IL_0154;
							}
							redNameMonsterMarkItemSelectHandle.ComponentInternal = redNameMonsterMarkItemSelectHandle.NormalComponent;
						}
						goto IL_0169;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0154;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00ac;
				IL_0154:
				val2.GetResult();
				goto IL_0169;
				IL_0169:
				componentInternal = redNameMonsterMarkItemSelectHandle.ComponentInternal;
				goto end_IL_000e;
				IL_00ac:
				val2.GetResult();
				goto IL_0169;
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

	private RedNameMonsterMarkSelectComponent? ExtraUiComponent;

	public RedNameMonsterMarkItemSelectHandle(IMarkItemComponentContext context)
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
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (IsRedNameMonsterExtraUi())
		{
			if (ExtraUiComponent == null)
			{
				UniTaskExtensions.ContinueWith<MarkSelectComponent>(LoadComponentAsync(), (Action<MarkSelectComponent>)((MarkSelectComponent _) =>
				{
					ApplyModified();
				}));
				return ComponentInternal;
			}
			ComponentInternal = ExtraUiComponent;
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
		if (ExtraUiComponent != null)
		{
			ExtraUiComponent.RecycleToPool();
			ExtraUiComponent = null;
		}
		ComponentInternal = null;
	}

	private static bool IsRedNameMonsterExtraUi()
	{
		return MapModel.Instance?.IsExtraUiMarkType(EMapType.WorldMap, EMarkType.RedNameMonster) ?? false;
	}
}
