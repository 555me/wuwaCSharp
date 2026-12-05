using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeRoleMediumGridItem : GridProxyAbstract<RoleDataBase>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeRoleMediumGridItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeRoleMediumGridItem flagChallengeRoleMediumGridItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					flagChallengeRoleMediumGridItem.MediumItemGrid = new MediumItemGrid();
					flagChallengeRoleMediumGridItem.MediumItemGrid.BindOnExtendToggleStateChanged(flagChallengeRoleMediumGridItem.OnClickEvent);
					flagChallengeRoleMediumGridItem.MediumItemGrid.BindOnCanExecuteChange(flagChallengeRoleMediumGridItem.OnCanExecuteChangeEvent);
					UniTask val = flagChallengeRoleMediumGridItem.MediumItemGrid.CreateByActorAsync(((UActorComponent)flagChallengeRoleMediumGridItem.GetRootItem()).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private RoleDataBase? Data;

	private MediumItemGrid? MediumItemGrid;

	private Func<int, EToggleState, bool>? CanSelectRole;

	private Action<int, EToggleState>? OnSelectRole;

	public void SetCanSelectRole(Func<int, EToggleState, bool> callback)
	{
		CanSelectRole = callback;
	}

	public void SetOnSelectRole(Action<int, EToggleState> callback)
	{
		OnSelectRole = callback;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshView(data);
	}

	private void RefreshView(RoleDataBase data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		int dataId = data.GetDataId();
		RoleInfo roleConfig = data.GetRoleConfig();
		int roleSkinId = data.GetRoleSkinId();
		int roleIndex = RoleSelectModel.Instance.GetRoleIndex(dataId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = dataId;
		characterMediumItemGrid.SkinId = roleSkinId;
		characterMediumItemGrid.Index = ((roleIndex > 0) ? roleIndex : 0);
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.IsTrialRoleVisible = data.IsTrialRole();
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { data.GetLevelData().GetLevel() };
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		MediumItemGrid.Apply(parameters);
		bool bSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		MediumItemGrid.SetSelected(bSelected, bForce: true);
	}

	private bool OnCanExecuteChangeEvent(object? data, bool isForceSelected, EToggleState state)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return CanSelectRole?.Invoke((data as RoleDataBase).GetDataId(), state) ?? true;
	}

	private void OnClickEvent(MediumItemGridExtendCallback callback)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		OnSelectRole?.Invoke(Data.GetDataId(), callback.State);
	}
}
