using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleSkillTrickInputItem : UiPanelBase
{
	private enum ESkillInputComponent
	{
		Layout,
		InputItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTrickInputItem _003C_003E4__this;

		public List<IRoleSkillInputParam> param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillTrickInputItem roleSkillTrickInputItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleSkillTrickInputItem.Layout.RefreshByDataAsync(param);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__5>(ref val2, ref this);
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

	private GenericLayout<RoleSkillInputItem, IRoleSkillInputParam>? Layout;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
		Func<RoleSkillInputItem> gridProxyCreateFunction = InitRoleSkillInputItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Layout = new GenericLayout<RoleSkillInputItem, IRoleSkillInputParam>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private RoleSkillInputItem InitRoleSkillInputItem()
	{
		return new RoleSkillInputItem();
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__5))]
	public UniTask RefreshAsync(List<IRoleSkillInputParam> param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
