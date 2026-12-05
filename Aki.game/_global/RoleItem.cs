using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleItem : LoopScrollSmallItemGrid<RoleBrief>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleItem _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleItem roleItem = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_ItemBNoneRole");
					val = roleItem.LoadPrefabAsync(resourcePath, roleItem.GetRootItem()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003COnCreateAsync_003Ed__1>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				AUIBaseActor val2 = (AUIBaseActor)(object)((result is AUIBaseActor) ? result : null);
				roleItem.NoneRoleUi = ((val2 != null) ? val2.GetUIItem() : null);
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

	private UUIItem? NoneRoleUi;

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__1))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefresh(RoleBrief data, bool isSelected, int gridIndex)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int roleId = data.RoleId;
		if (roleId <= 0)
		{
			ApplyEmptyWithoutAddSmallItemGrid(new EmptySmallItemGrid());
			UUIItem? noneRoleUi = NoneRoleUi;
			if (noneRoleUi != null)
			{
				noneRoleUi.SetUIActive(true);
			}
			return;
		}
		UUIItem? noneRoleUi2 = NoneRoleUi;
		if (noneRoleUi2 != null)
		{
			noneRoleUi2.SetUIActive(false);
		}
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
		{
			Data = data,
			ElementId = value.ElementId,
			ItemConfigId = value.Id,
			QualityId = value.QualityId
		};
		Apply(parameters);
	}
}
