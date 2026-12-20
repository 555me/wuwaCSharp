using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerMedalDetailView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMedalItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerMedalDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerMedalDetailView wheelTowerMedalDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0106;
					}
					wheelTowerMedalDetailView.SeasonMedalItem = new WheelTowerSeasonMedalDetailItem();
					val2 = wheelTowerMedalDetailView.SeasonMedalItem.CreateByActorAsync(((UActorComponent)wheelTowerMedalDetailView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMedalItem_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				wheelTowerMedalDetailView.StageMedalItem = new WheelTowerStageMedalDetailItem();
				val2 = wheelTowerMedalDetailView.StageMedalItem.CreateByActorAsync(((UActorComponent)wheelTowerMedalDetailView.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMedalItem_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0106;
				IL_0106:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerMedalDetailView _003C_003E4__this;

		private WheelTowerMedalDetailViewData _003Cparam_003E5__2;

		private IWheelTowerMedalGroupData _003CgroupData_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerMedalDetailView wheelTowerMedalDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018d;
					}
					wheelTowerMedalDetailView.CaptionItem = new PopupCaptionItem();
					val2 = wheelTowerMedalDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerMedalDetailView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				wheelTowerMedalDetailView.CaptionItem.SetHelpBtnActive(state: false);
				wheelTowerMedalDetailView.CaptionItem.SetCloseCallBack(wheelTowerMedalDetailView.OnCloseBtnClick);
				_003Cparam_003E5__2 = wheelTowerMedalDetailView.OpenParam as WheelTowerMedalDetailViewData;
				if (_003Cparam_003E5__2 != null)
				{
					_003CgroupData_003E5__3 = WheelTowerModel.Instance.GetMedalGroupData(_003Cparam_003E5__2.GroupId);
					if (_003CgroupData_003E5__3 != null)
					{
						wheelTowerMedalDetailView.RefreshTitle(_003CgroupData_003E5__3);
						wheelTowerMedalDetailView.RefreshDetail(_003CgroupData_003E5__3);
						wheelTowerMedalDetailView.RefreshButtons(_003CgroupData_003E5__3);
						wheelTowerMedalDetailView.RefreshChangeColor(_003CgroupData_003E5__3);
						val2 = wheelTowerMedalDetailView.CreateMedalItem(_003CgroupData_003E5__3);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_018d;
					}
				}
				goto end_IL_000e;
				IL_018d:
				val.GetResult();
				int cycleId = _003CgroupData_003E5__3.CycleId;
				wheelTowerMedalDetailView.SeasonMedalItem?.SetUiActive(cycleId == 0);
				wheelTowerMedalDetailView.StageMedalItem?.SetUiActive(cycleId != 0);
				if (cycleId == 0)
				{
					wheelTowerMedalDetailView.SeasonMedalItem?.Refresh(_003CgroupData_003E5__3, _003Cparam_003E5__2.Index);
				}
				else
				{
					wheelTowerMedalDetailView.StageMedalItem?.Refresh(_003CgroupData_003E5__3);
				}
				wheelTowerMedalDetailView.ReportEnterMedalEvent(_003CgroupData_003E5__3);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003CgroupData_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
			_003CgroupData_003E5__3 = null;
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

	private static readonly IReadOnlySet<int> ChangeColorMedalIdSet = new HashSet<int> { 52, 53 };

	private PopupCaptionItem? CaptionItem;

	private WheelTowerSeasonMedalDetailItem? SeasonMedalItem;

	private WheelTowerStageMedalDetailItem? StageMedalItem;

	public WheelTowerMedalDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUINiagara));
		num2++;
		span[num2] = (18, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnLookBtnClick));
		num++;
		span2[num] = (14, new Action(OnSkipBtnClick));
		BtnBindInfo = list2;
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

	private void RefreshTitle(IWheelTowerMedalGroupData groupData)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		int id = ((groupData.CurrentMedalId != 0) ? groupData.CurrentMedalId : groupData.NextMedalId);
		Nullable medalConfigById = WheelTowerConfig.Instance.GetMedalConfigById(id);
		if (medalConfigById.HasValue)
		{
			UUIText text = GetText(3);
			NewTowerMedal value;
			if (groupData.CycleId == 0)
			{
				LguiUtil instance = LguiUtil.Instance;
				value = medalConfigById.Value;
				instance.SetLocalTextNew(text, value.Name, new _003C_003Ez__ReadOnlySingleElementList<object>($"S{groupData.SeasonId}"));
			}
			else if (text != null)
			{
				value = medalConfigById.Value;
				text.ShowTextNew(value.Name);
			}
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				value = medalConfigById.Value;
				text2.ShowTextNew(value.Desc);
			}
		}
	}

	private void RefreshDetail(IWheelTowerMedalGroupData groupData)
	{
		bool flag = groupData.CycleId == 0;
		bool flag2 = IsCurrentSeason(groupData);
		long completeTime = groupData.CompleteTime;
		if (completeTime != 0L)
		{
			UUIText? text = GetText(8);
			if (text != null)
			{
				text.SetText(TimeUtil.Instance.DateFormat4String(completeTime), true);
			}
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(completeTime != 0);
		}
		bool flag3 = flag;
		bool flag4 = !flag;
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(flag3);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(flag4);
		}
		UUIItem? item4 = GetItem(9);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		if (flag3)
		{
			int progress = groupData.Progress;
			int currentTarget = groupData.CurrentTarget;
			string text2;
			if (flag2)
			{
				text2 = ((progress >= currentTarget) ? progress.ToString() : $"<color=#fff2bc>{progress}</color>/{currentTarget}");
			}
			else
			{
				text2 = $"<color=#fff2bc>{progress}</color>";
			}
			UUIText? text3 = GetText(6);
			if (text3 != null)
			{
				text3.SetText(text2, true);
			}
		}
		else if (flag4)
		{
			int progress2 = groupData.Progress;
			string text4;
			if (flag2)
			{
				text4 = (groupData.IsMaxLevel ? progress2.ToString() : $"<color=#fff2bc>{progress2}</color>/{groupData.CurrentTarget}");
			}
			else
			{
				text4 = $"<color=#fff2bc>{progress2}</color>";
			}
			UUIText? text5 = GetText(12);
			if (text5 != null)
			{
				text5.SetText(text4, true);
			}
		}
	}

	private void RefreshButtons(IWheelTowerMedalGroupData groupData)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = IsCurrentSeason(groupData);
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button2 = GetButton(14);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(IsCurrentMedal(groupData) && !groupData.IsMaxLevel);
			}
		}
	}

	private void RefreshChangeColor(IWheelTowerMedalGroupData groupData)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		int item = ((groupData.CurrentMedalId != 0) ? groupData.CurrentMedalId : groupData.NextMedalId);
		bool flag = ChangeColorMedalIdSet.Contains(item);
		UUITexture texture = GetTexture(16);
		if (texture != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag2, ref val);
		}
		UUINiagara uiNiagara = GetUiNiagara(17);
		if (uiNiagara != null)
		{
			bool flag3 = flag;
			Nullable val = ((UUIItem)uiNiagara).changeColor;
			((UUIItem)uiNiagara).SetChangeColor(flag3, ref val);
		}
		UUINiagara uiNiagara2 = GetUiNiagara(18);
		if (uiNiagara2 != null)
		{
			bool flag4 = flag;
			Nullable val = ((UUIItem)uiNiagara2).changeColor;
			((UUIItem)uiNiagara2).SetChangeColor(flag4, ref val);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateMedalItem_003Ed__11))]
	private UniTask CreateMedalItem(IWheelTowerMedalGroupData groupData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMedalItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMedalItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsCurrentSeason(IWheelTowerMedalGroupData groupData)
	{
		int num = WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
		return groupData.SeasonId == num;
	}

	private bool IsCurrentCycle(IWheelTowerMedalGroupData groupData)
	{
		return groupData.CycleId == WheelTowerModel.Instance.ActivityData?.CycleId;
	}

	private bool IsCurrentMedal(IWheelTowerMedalGroupData groupData)
	{
		if (groupData.CycleId == 0)
		{
			return IsCurrentSeason(groupData);
		}
		if (IsCurrentSeason(groupData))
		{
			return IsCurrentCycle(groupData);
		}
		return false;
	}

	private void ReportEnterMedalEvent(IWheelTowerMedalGroupData groupData)
	{
		NewTowerClickMedalEvent newTowerClickMedalEvent = new NewTowerClickMedalEvent();
		newTowerClickMedalEvent.i_activity_id = WheelTowerModel.Instance.ActivityData.Id;
		newTowerClickMedalEvent.i_season_id = groupData.SeasonId;
		newTowerClickMedalEvent.i_item_id = ((groupData.CurrentMedalId != 0) ? groupData.CurrentMedalId : groupData.NextMedalId);
		LogReportController.Instance.LogReport(newTowerClickMedalEvent);
	}

	private void ReportMedalSkipEvent(IWheelTowerMedalGroupData groupData)
	{
		NewTowerClickMedalSkipEvent newTowerClickMedalSkipEvent = new NewTowerClickMedalSkipEvent();
		newTowerClickMedalSkipEvent.i_activity_id = WheelTowerModel.Instance.ActivityData.Id;
		newTowerClickMedalSkipEvent.i_season_id = groupData.SeasonId;
		newTowerClickMedalSkipEvent.i_item_id = ((groupData.CurrentMedalId != 0) ? groupData.CurrentMedalId : groupData.NextMedalId);
		LogReportController.Instance.LogReport(newTowerClickMedalSkipEvent);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnLookBtnClick()
	{
		if (OpenParam is WheelTowerMedalDetailViewData wheelTowerMedalDetailViewData)
		{
			WheelTowerMedalRuleViewData param = new WheelTowerMedalRuleViewData
			{
				GroupId = wheelTowerMedalDetailViewData.GroupId
			};
			UiManager.Instance.OpenView(EUiViewName.WheelTowerMedalRuleView, param);
		}
	}

	private void OnSkipBtnClick()
	{
		if (!(OpenParam is WheelTowerMedalDetailViewData wheelTowerMedalDetailViewData))
		{
			return;
		}
		IWheelTowerMedalGroupData medalGroupData = WheelTowerModel.Instance.GetMedalGroupData(wheelTowerMedalDetailViewData.GroupId);
		if (medalGroupData == null)
		{
			return;
		}
		if (medalGroupData.CycleId == 0)
		{
			ReportMedalSkipEvent(medalGroupData);
			CloseMe((bool success) =>
			{
				if (success)
				{
					UiManager.Instance.OpenView(EUiViewName.WheelTowerSeasonRewardView, new UiPopViewData());
				}
			});
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.WheelTowerPrepareView);
			ReportMedalSkipEvent(medalGroupData);
			CloseMe();
		}
	}
}
