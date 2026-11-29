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

internal class RoleGrid : GridProxyAbstract<RoleGridContentData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshMediumItemGrid_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleGrid _003C_003E4__this;

		public RoleGridContentData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleGrid roleGrid = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (roleGrid.LoadPromise == null)
						{
							roleGrid.LoadPromise = new CustomPromise();
							roleGrid.MediumItemGrid = new MediumItemGrid();
							val = roleGrid.MediumItemGrid.CreateByActorAsync(((UActorComponent)roleGrid.GetRootItem()).GetOwner());
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMediumItemGrid_003Ed__4>(ref val2, ref this);
								return;
							}
							goto IL_00a6;
						}
						val = roleGrid.LoadPromise.Promise;
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMediumItemGrid_003Ed__4>(ref val2, ref this);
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
					goto IL_0121;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a6;
				IL_00a6:
				val2.GetResult();
				roleGrid.LoadPromise.SetResult();
				goto IL_0121;
				IL_0121:
				roleGrid.MediumItemGrid.SetActive(visibility: true);
				if (data.Data != null && data.Data.GetRole() != null)
				{
					RoleDataBase role = data.Data.GetRole();
					RoleLevelData levelData = role.GetLevelData();
					int dataId = role.GetDataId();
					bool value = role.IsTrialRole();
					bool isHighlight = data.Data.GetIsHighlight();
					bool isRecommend = data.Data.GetIsRecommend();
					int num2 = Array.IndexOf(data.CurrentSelectedRoleList, dataId);
					bool isLock = data.Data.GetIsLock();
					bool isDisable = data.Data.GetIsDisable();
					int num3 = -1;
					if (data.CurrentTagBranchId != -1)
					{
						num3 = RoleModel.Instance.GetRoleBranchIndexById(dataId, data.CurrentTagBranchId);
					}
					else
					{
						int roleSkillBranchIdInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(dataId);
						num3 = RoleModel.Instance.GetRoleBranchIndexById(dataId, roleSkillBranchIdInCurrentGamePlay);
					}
					CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
					{
						ItemConfigId = dataId,
						SkinId = role.GetRoleSkinId(),
						IsTrialRoleVisible = value,
						BottomTextId = "Text_LevelShow_Text"
					};
					object[] bottomTextParameter = new string[1] { levelData.GetLevel().ToString() };
					characterMediumItemGrid.BottomTextParameter = bottomTextParameter;
					characterMediumItemGrid.HighlightIndex = isHighlight;
					RoleInfo roleConfig = role.GetRoleConfig();
					characterMediumItemGrid.ElementId = roleConfig.ElementId;
					characterMediumItemGrid.Data = data.Data;
					characterMediumItemGrid.IsRecommendVisible = isRecommend;
					characterMediumItemGrid.Index = ((num2 >= 0 && !data.IsSingleSelect) ? new int?(num2 + 1) : ((int?)null));
					characterMediumItemGrid.IsShowLock = isLock;
					characterMediumItemGrid.IsDisable = isDisable;
					characterMediumItemGrid.IsUnRecommendVisible = data.Data?.GetIsUnRecommend() ?? false;
					characterMediumItemGrid.SkillBranchIndex = ((num3 == -1) ? ((int?)null) : new int?(num3));
					characterMediumItemGrid.ShowCostData = data.Data?.GetShowCostData();
					characterMediumItemGrid.UseRoleItemAddtion = data.Data?.GetUseRoleItemAddtion() ?? false;
					CharacterMediumItemGrid parameters = characterMediumItemGrid;
					roleGrid.MediumItemGrid.Apply(parameters);
					roleGrid.MediumItemGrid.SetWarningTips(data.Data?.GetIsWarning() ?? false);
					roleGrid.MediumItemGrid.BindOnExtendToggleStateChanged(data.OnToggleCallBack);
					roleGrid.MediumItemGrid.UnBindOnCanExecuteChange();
					roleGrid.MediumItemGrid.SetSelected(num2 >= 0);
					roleGrid.MediumItemGrid.BindOnCanExecuteChange(data.CanExecuteChangeCallBack);
				}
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

	private CustomPromise? LoadPromise;

	private MediumItemGrid? MediumItemGrid;

	protected override void OnStart()
	{
	}

	public override void Refresh(RoleGridContentData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshMediumItemGrid(data);
	}

	[AsyncStateMachine(typeof(_003CRefreshMediumItemGrid_003Ed__4))]
	private UniTask RefreshMediumItemGrid(RoleGridContentData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMediumItemGrid_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMediumItemGrid_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
