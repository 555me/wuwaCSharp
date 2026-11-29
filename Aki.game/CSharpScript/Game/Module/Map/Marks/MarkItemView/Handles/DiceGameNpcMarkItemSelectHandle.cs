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

public class DiceGameNpcMarkItemSelectHandle : MarkItemSelectHandle
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkSelectComponent> _003C_003Et__builder;

		public DiceGameNpcMarkItemSelectHandle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameNpcMarkItemSelectHandle diceGameNpcMarkItemSelectHandle = _003C_003E4__this;
			MarkSelectComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (IsDiceGameMap)
						{
							if (diceGameNpcMarkItemSelectHandle.DiceGameMapComponent == null)
							{
								diceGameNpcMarkItemSelectHandle.DiceGameMapComponent = new DiceGameNpcMarkSelectComponent();
								val = diceGameNpcMarkItemSelectHandle.DiceGameMapComponent.CreateByPoolResourceIdAsync("UiItem_DiceMapNpcSelect", diceGameNpcMarkItemSelectHandle.Context.MarkRootItem);
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__5>(ref val2, ref this);
									return;
								}
								goto IL_00a2;
							}
							goto IL_00a9;
						}
						if (diceGameNpcMarkItemSelectHandle.NormalComponent != null)
						{
							goto IL_013e;
						}
						diceGameNpcMarkItemSelectHandle.NormalComponent = new MarkSelectComponent();
						val = diceGameNpcMarkItemSelectHandle.NormalComponent.CreateByPoolResourceIdAsync("UiItem_MarkChoose_Prefab", diceGameNpcMarkItemSelectHandle.Context.MarkComponentContainer);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__5>(ref val2, ref this);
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
					goto IL_013e;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a2;
				IL_014a:
				componentInternal = diceGameNpcMarkItemSelectHandle.ComponentInternal;
				goto end_IL_000e;
				IL_00a2:
				val2.GetResult();
				goto IL_00a9;
				IL_00a9:
				diceGameNpcMarkItemSelectHandle.ComponentInternal = diceGameNpcMarkItemSelectHandle.DiceGameMapComponent;
				goto IL_014a;
				IL_013e:
				diceGameNpcMarkItemSelectHandle.ComponentInternal = diceGameNpcMarkItemSelectHandle.NormalComponent;
				goto IL_014a;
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

	private MarkSelectComponent? DiceGameMapComponent;

	private static bool IsDiceGameMap => MapModel.Instance?.IsExtraUiMarkType(EMapType.WorldMap, EMarkType.DiceGameNpc) ?? false;

	public DiceGameNpcMarkItemSelectHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__5))]
	protected override UniTask<MarkSelectComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkSelectComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkSelectComponent GetOrCreateComponent()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		MarkSelectComponent markSelectComponent = (IsDiceGameMap ? DiceGameMapComponent : NormalComponent);
		if (markSelectComponent == null)
		{
			UniTaskExtensions.ContinueWith<MarkSelectComponent>(LoadComponentAsync(), (Action<MarkSelectComponent>)((MarkSelectComponent _) =>
			{
				ApplyModified();
			}));
		}
		ComponentInternal = markSelectComponent;
		return ComponentInternal;
	}
}
