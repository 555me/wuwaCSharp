using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class BuildingTipsInfoViewController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BuildingTipsInfoViewController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BuildingTipsInfoViewController buildingTipsInfoViewController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					buildingTipsInfoViewController.View.RefreshText(buildingTipsInfoViewController.Model.BuildingId);
					UniTask val = buildingTipsInfoViewController.View.RefreshAttribute(buildingTipsInfoViewController.Model.BuildingId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__4>(ref val2, ref this);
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
				buildingTipsInfoViewController.View.RefreshRoleItem(buildingTipsInfoViewController.Model.BuildingId);
				buildingTipsInfoViewController.View.RefreshBottom(buildingTipsInfoViewController.Model.BuildingId);
				buildingTipsInfoViewController.View.RefreshTexture(buildingTipsInfoViewController.Model.BuildingId);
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

	private BuildingTipsInfoView View;

	private BuildingTipsInfoViewModel Model;

	private void SwitchBuildingId(bool isPrev)
	{
		int buildingDataSize = MoonChasingBuildingModel.Instance.GetBuildingDataSize();
		if (isPrev)
		{
			Model.BuildingId = ((Model.BuildingId - 1 > 0) ? (Model.BuildingId - 1) : buildingDataSize);
		}
		else
		{
			Model.BuildingId = ((Model.BuildingId + 1 > buildingDataSize) ? 1 : (Model.BuildingId + 1));
		}
	}

	public void RegisterView(BuildingTipsInfoView view)
	{
		View = view;
		Model = (BuildingTipsInfoViewModel)view.OpenParam;
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__4))]
	public UniTask Refresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SwitchPrev()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SwitchBuildingId(isPrev: true);
		View.UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		View.UiViewSequence.PlaySequence("Switch");
		UniTaskExtensions.Forget(Refresh());
	}

	public void SwitchNext()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SwitchBuildingId(isPrev: false);
		View.UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		View.UiViewSequence.PlaySequence("Switch");
		UniTaskExtensions.Forget(Refresh());
	}

	public void JumpToMap()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Building buildingById = BuildingConfig.Instance.GetBuildingById(Model.BuildingId);
		if (buildingById.MapMarkId > 0)
		{
			WorldMapViewOpenParams data = new WorldMapViewOpenParams
			{
				MarkId = buildingById.MapMarkId,
				MarkType = EMarkType.None
			};
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		}
	}

	public void JumpToConditionTip()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingBuildingJumpToTask);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			Building buildingById = BuildingConfig.Instance.GetBuildingById(Model.BuildingId);
			MoonChasingController.Instance.OpenTaskView((EMoonChasingTaskType)buildingById.JumpType, buildingById.JumpParam);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void CloseSelf()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.MoonChasingMainView)?.OpenParam is MoonChasingMainViewModel moonChasingMainViewModel)
		{
			moonChasingMainViewModel.RefreshBuildingId = Model.BuildingId;
		}
		View.CloseMe();
	}

	public void UnlockOrLevelUp(int _)
	{
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(Model.BuildingId);
		if (!buildingDataById.IsCanLevelUp)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingBuildingNotEnough);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				MoonChasingController.Instance.OpenBusinessMainView();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (!buildingDataById.IsBuild)
		{
			View.UiViewSequence.HideSequenceName = "HideView01";
			MoonChasingController.Instance.BuildingUnLockRequest(Model.BuildingId);
		}
		else
		{
			View.UiViewSequence.HideSequenceName = "HideView02";
			MoonChasingController.Instance.BuildingLevelUpRequest(Model.BuildingId);
		}
	}
}
