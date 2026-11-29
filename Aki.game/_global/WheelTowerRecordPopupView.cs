using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerRecordPopupView : UiViewBase
{
	private class ScoreItem : GridProxyAbstract<WheelTowerRecordPopupScoreItemData>
	{
		protected override void OnRegisterComponent()
		{
			int num = 5;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}

		public override void Refresh(WheelTowerRecordPopupScoreItemData data, bool isSelected, int gridIndex)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew(data.Title);
			}
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(data.ScoreOld.ToString(), true);
			}
			UUIText? text3 = GetText(2);
			if (text3 != null)
			{
				text3.SetText(data.ScoreNew.ToString(), true);
			}
			if (data.NeedScoreIcon)
			{
				WheelTowerScoreItem wheelTowerScoreItem = new WheelTowerScoreItem(this, GetItem(3));
				EScoreLevel totalScoreLevel = WheelTowerModel.Instance.GetTotalScoreLevel(data.ScoreNew);
				wheelTowerScoreItem.Refresh(totalScoreLevel);
				UUIItem? item = GetItem(4);
				if (item != null)
				{
					item.SetUIActive(totalScoreLevel > EScoreLevel.A);
				}
			}
		}
	}

	private class TeamItem : UiPanelBase
	{
		private GenericLayout<RoleGridItem, int>? RoleLayout;

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIHorizontalLayout));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUITexture));
			ComponentRegisterInfos = list;
		}

		protected override void OnStart()
		{
			RoleLayout = new GenericLayout<RoleGridItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), () => new RoleGridItem());
		}

		public void Refresh(List<int> roleIdList, int buffId)
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			RoleLayout?.RefreshByData(roleIdList);
			Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(buffId);
			if (buffConfigById.HasValue)
			{
				NewTowerBuff value = buffConfigById.Value;
				SetTextureShowUntilLoaded(value.Icon, GetTexture(2));
			}
		}
	}

	private class RoleGridItem : LoopScrollSmallItemGrid<int>
	{
		protected override void OnStart()
		{
			BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		}

		protected override void OnRefresh(int roleId, bool isSelected, int gridIndex)
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(num);
			if (roleDataById != null)
			{
				CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
				{
					Data = roleDataById,
					ItemConfigId = num
				};
				RoleInfo roleConfig = roleDataById.GetRoleConfig();
				characterSmallItemGrid.SkinId = roleConfig.SkinId;
				characterSmallItemGrid.BottomText = roleDataById.GetName();
				roleConfig = roleDataById.GetRoleConfig();
				characterSmallItemGrid.ElementId = roleConfig.ElementId;
				CharacterSmallItemGrid parameters = characterSmallItemGrid;
				SetUseFixedAsync(bUseFixedAsync: true);
				Apply(parameters);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerRecordPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerRecordPopupView wheelTowerRecordPopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerRecordPopupView.ScoreLayout = new GenericLayout<ScoreItem, WheelTowerRecordPopupScoreItemData>((UUILayoutBase)(object)wheelTowerRecordPopupView.GetVerticalLayout(2), () => new ScoreItem());
					wheelTowerRecordPopupView.OldTeamItem = new TeamItem();
					wheelTowerRecordPopupView.NewTeamItem = new TeamItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						wheelTowerRecordPopupView.OldTeamItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRecordPopupView.GetItem(4)).GetOwner()),
						wheelTowerRecordPopupView.NewTeamItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRecordPopupView.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private GenericLayout<ScoreItem, WheelTowerRecordPopupScoreItemData>? ScoreLayout;

	private TeamItem? OldTeamItem;

	private TeamItem? NewTeamItem;

	private Action? ConfirmCallback;

	private Action? CancelCallback;

	public WheelTowerRecordPopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickCancel));
		num++;
		span2[num] = (7, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (OpenParam is IWheelTowerRecordPopupViewData wheelTowerRecordPopupViewData)
		{
			ConfirmCallback = wheelTowerRecordPopupViewData.OnClickConfirm;
			CancelCallback = wheelTowerRecordPopupViewData.OnClickCancel;
			string text = (wheelTowerRecordPopupViewData.IsEndless ? "WheelBattleMode_Endless" : "WheelBattleMode_Normal");
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "WheelTowerRecordPopup_Title", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				ConfigMultiTextLang.GetLocalTextNew(text, (string)null),
				wheelTowerRecordPopupViewData.Round.ToString()
			}));
			RefreshScoreLayout(wheelTowerRecordPopupViewData);
			OldTeamItem?.Refresh(wheelTowerRecordPopupViewData.BeforeData.TeamRoleIdList, wheelTowerRecordPopupViewData.BeforeData.BuffId);
			NewTeamItem?.Refresh(wheelTowerRecordPopupViewData.AfterData.TeamRoleIdList, wheelTowerRecordPopupViewData.AfterData.BuffId);
			WheelTowerModel.Instance.BlockEndlessUnlockTips = false;
		}
	}

	private void RefreshScoreLayout(IWheelTowerRecordPopupViewData data)
	{
		List<WheelTowerRecordPopupScoreItemData> data2 = new List<WheelTowerRecordPopupScoreItemData>
		{
			new WheelTowerRecordPopupScoreItemData
			{
				Title = "WheelTowerRecordPopupScore",
				ScoreOld = data.BeforeData.RoundScore,
				ScoreNew = data.AfterData.RoundScore,
				NeedScoreIcon = false
			},
			new WheelTowerRecordPopupScoreItemData
			{
				Title = "WheelTowerRecordPopupTotalScore",
				ScoreOld = data.BeforeData.TotalScore,
				ScoreNew = data.AfterData.TotalScore,
				NeedScoreIcon = true
			},
			new WheelTowerRecordPopupScoreItemData
			{
				Title = "WheelTowerRecordPopupScoreRecord",
				ScoreOld = data.BeforeData.ScoreRecord,
				ScoreNew = data.AfterData.ScoreRecord,
				NeedScoreIcon = true
			}
		};
		ScoreLayout?.RefreshByData(data2);
	}

	private void OnClickCancel()
	{
		CancelCallback?.Invoke();
		CloseMe();
	}

	private void OnClickConfirm()
	{
		ConfirmCallback?.Invoke();
		CloseMe();
	}
}
