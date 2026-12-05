using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalPlayerTitleComponent : UiPanelBase
{
	private enum EPersonalTitleComponentDefine
	{
		ScrollView,
		PersonalTitleItem,
		TxtName,
		TxtDetail,
		TxtDescription,
		TxtAccess,
		TxtAccessTime,
		PanelRight,
		PanelAccess,
		PanelCard,
		TitlePreviewBtn,
		TxtTimeLimit
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalPlayerTitleComponent _003C_003E4__this;

		private List<PersonalPlayerTitleData> _003CplayerTitleList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalPlayerTitleComponent personalPlayerTitleComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CplayerTitleList_003E5__2 = personalPlayerTitleComponent.GetSortedList();
					UniTask val = personalPlayerTitleComponent.ScrollView.RefreshByDataAsync(_003CplayerTitleList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__9>(ref val2, ref this);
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
				int valueOrDefault = (personalPlayerTitleComponent.PersonalInfoData?.CurPlayerTitleId).GetValueOrDefault();
				PersonalPlayerTitleData playerTitleData = PersonalModel.Instance.GetPlayerTitleData(valueOrDefault);
				if (playerTitleData != null && playerTitleData.IsExpired())
				{
					PersonalController.Instance.SendChangePlayerTitleRequest(0);
				}
				int num2 = 0;
				personalPlayerTitleComponent.CurPersonalPlayerTitleData = _003CplayerTitleList_003E5__2[num2];
				personalPlayerTitleComponent.ScrollView.SelectGridProxy(num2);
				personalPlayerTitleComponent.ScrollView.ScrollToGridIndex(num2);
				personalPlayerTitleComponent.LastLogTitleId = personalPlayerTitleComponent.PersonalInfoData.CurPlayerTitleId;
				personalPlayerTitleComponent.RefreshPlayerTitleInfo();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CplayerTitleList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CplayerTitleList_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalPlayerTitleComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalPlayerTitleComponent personalPlayerTitleComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					personalPlayerTitleComponent.MiniTitlePreView = new PersonalPlayerTitleMiniPreView();
					UniTask val = personalPlayerTitleComponent.MiniTitlePreView.CreateThenShowByActorAsync(((UActorComponent)personalPlayerTitleComponent.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				personalPlayerTitleComponent.ScrollView = new LoopScrollView<PersonalPlayerTitleItem, PersonalPlayerTitleData>(personalPlayerTitleComponent.GetLoopScrollViewComponent(0), (AUIBaseActor)((UActorComponent)personalPlayerTitleComponent.GetItem(1)).GetOwner(), personalPlayerTitleComponent.CreatePlayerTitleItem, isAsync: true);
				personalPlayerTitleComponent.AddEventListener();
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

	private LoopScrollView<PersonalPlayerTitleItem, PersonalPlayerTitleData>? ScrollView;

	private PersonalPlayerTitleData? CurPersonalPlayerTitleData;

	private PersonalInfoData? PersonalInfoData;

	private PersonalPlayerTitleMiniPreView? MiniTitlePreView;

	private Action<bool, bool>? RefreshConfirmBtn;

	private int? LastLogTitleId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (10, new Action(OnClickTitlePreviewBtn)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__9))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPlayerTitleChange, (Action)OnPlayerTitleChange);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPlayerTitleChange, (Action)OnPlayerTitleChange);
	}

	public void SetPersonalInfoData(PersonalInfoData personalInfoData)
	{
		PersonalInfoData = personalInfoData;
	}

	public void SetRefreshConfirmBtn(Action<bool, bool> refreshConfirmBtn)
	{
		RefreshConfirmBtn = refreshConfirmBtn;
	}

	private void OnPlayerTitleChange()
	{
		RefreshScrollView();
		RefreshConfirmBtnState();
	}

	private PersonalPlayerTitleItem CreatePlayerTitleItem()
	{
		PersonalPlayerTitleItem personalPlayerTitleItem = new PersonalPlayerTitleItem();
		personalPlayerTitleItem.SetToggleCallBack(PlayerTitleItemToggleClick);
		return personalPlayerTitleItem;
	}

	private void PlayerTitleItemToggleClick(int gridIndex, PersonalPlayerTitleData playerTitleData)
	{
		CurPersonalPlayerTitleData = playerTitleData;
		RefreshPlayerTitleInfo();
		ScrollView.SelectGridProxy(gridIndex);
	}

	protected void RefreshPlayerTitleInfo()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			((UActorComponent)item).SetActive(CurPersonalPlayerTitleData != null, false);
		}
		if (CurPersonalPlayerTitleData == null)
		{
			return;
		}
		Nullable config = ConfigPlayerTitleById.GetConfig(CurPersonalPlayerTitleData.PlayerTitleId, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		PlayerTitle value = config.Value;
		instance.SetLocalTextNew(text, value.TitleName);
		UUIText text2 = GetText(3);
		if (CurPersonalPlayerTitleData.IsEffective())
		{
			((UUIItem)text2).SetUIActive(true);
			value = config.Value;
			int id = value.Id;
			int playerTitleStarLevel = PersonalModel.Instance.GetPlayerTitleStarLevel(id);
			string playerTitleInfoString = PersonalModel.Instance.GetPlayerTitleInfoString(id, playerTitleStarLevel, isNeedLineBreaks: true);
			text2.SetText(playerTitleInfoString, true);
		}
		else
		{
			((UUIItem)text2).SetUIActive(false);
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text3 = GetText(4);
		value = config.Value;
		instance2.SetLocalTextNew(text3, value.Description);
		value = config.Value;
		if (value.IsShowProgress)
		{
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text4 = GetText(5);
			value = config.Value;
			instance3.SetLocalTextNew(text4, value.ItemAccess, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { CurPersonalPlayerTitleData.CurProgress, CurPersonalPlayerTitleData.TargetProgress }));
		}
		else
		{
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text5 = GetText(5);
			value = config.Value;
			instance4.SetLocalTextNew(text5, value.ItemAccess);
		}
		double? unlockTime = CurPersonalPlayerTitleData.UnlockTime;
		UUIItem item2 = GetItem(8);
		if (unlockTime.HasValue && CurPersonalPlayerTitleData != null && !CurPersonalPlayerTitleData.IsExpired())
		{
			item2.SetUIActive(true);
			GetText(6).SetText(TimeUtil.Instance.DateFormat4String(unlockTime.Value / 1000.0), true);
		}
		else
		{
			item2.SetUIActive(false);
		}
		bool flag = CurPersonalPlayerTitleData.IsTimeLimitTitle();
		UUIText text6 = GetText(11);
		if (text6 != null)
		{
			bool flag2 = flag && !CurPersonalPlayerTitleData.IsExpired();
			((UUIItem)text6).SetUIActive(flag2);
			if (flag2)
			{
				double remainTime = CurPersonalPlayerTitleData.EndTime.Value - TimeUtil.Instance.GetServerTime();
				string item3 = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime).CountDownText ?? "";
				LguiUtil.Instance.SetLocalTextNew(text6, "LimitTimeTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(item3));
			}
		}
		RefreshConfirmBtnState();
		MiniTitlePreView.RefreshView(CurPersonalPlayerTitleData);
	}

	public void RefreshScrollView()
	{
		List<PersonalPlayerTitleData> sortedList = GetSortedList();
		ScrollView.RefreshByData(sortedList);
		int num = 0;
		if (LastLogTitleId != -1 && PersonalInfoData.CurPlayerTitleId.HasValue && PersonalInfoData.CurPlayerTitleId.Value <= 0)
		{
			num = sortedList.FindIndex((PersonalPlayerTitleData data) => data.PlayerTitleId == LastLogTitleId);
		}
		num = ((num >= 0) ? num : 0);
		ScrollView.SelectGridProxy(num);
		ScrollView.ScrollToGridIndex(num);
		LastLogTitleId = PersonalInfoData.CurPlayerTitleId;
		UiNavigationNewController.Instance.SetNavigationFocusForView(ScrollView.GetGrid(num), checkDirty: true);
	}

	public void RefreshConfirmBtnState()
	{
		int? curPlayerTitleId = PersonalInfoData.CurPlayerTitleId;
		bool arg = CurPersonalPlayerTitleData.IsEffective();
		if (RefreshConfirmBtn != null)
		{
			RefreshConfirmBtn(arg, curPlayerTitleId == CurPersonalPlayerTitleData.PlayerTitleId);
		}
	}

	private List<PersonalPlayerTitleData> GetSortedList()
	{
		List<PersonalPlayerTitleData> list = new List<PersonalPlayerTitleData>(PersonalModel.Instance.GetPlayerTitleList());
		int num = list.FindIndex((PersonalPlayerTitleData data) => data.PlayerTitleId == PersonalInfoData.CurPlayerTitleId);
		if (num <= 0 || num >= list.Count)
		{
			return list;
		}
		if (list[num].IsExpired())
		{
			return list;
		}
		PersonalPlayerTitleData value = list[num];
		for (int num2 = num; num2 > 0; num2--)
		{
			list[num2] = list[num2 - 1];
		}
		list[0] = value;
		return list;
	}

	public void OnClickConfirm(int _)
	{
		if (!CurPersonalPlayerTitleData.IsExpired())
		{
			int num = CurPersonalPlayerTitleData.PlayerTitleId;
			if (PersonalInfoData.CurPlayerTitleId == num)
			{
				num = 0;
			}
			PersonalController.Instance.SendChangePlayerTitleRequest(num);
		}
	}

	private void OnClickTitlePreviewBtn()
	{
		ItemController.Instance.OpenTitleTipsByItemId(CurPersonalPlayerTitleData.PlayerTitleId);
	}
}
