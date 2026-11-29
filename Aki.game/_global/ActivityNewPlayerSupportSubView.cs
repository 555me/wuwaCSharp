using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityNewPlayerSupportSubView : ActivitySubViewBase
{
	private static class EComponentType
	{
		public const int TitleTxt = 0;

		public const int TimeTxt = 1;

		public const int DescTxt = 2;

		public const int RoleItem = 3;

		public const int RoleTex = 4;

		public const int RoleLockTex = 5;

		public const int EntranceItem1 = 6;

		public const int EntranceItem2 = 7;

		public const int EntranceItem3 = 8;

		public const int TaskLayout = 9;

		public const int TaskItem = 10;

		public const int RoleTxt = 11;

		public const int RedDotItem = 12;

		public const int TrialTxt = 13;

		public const int RoleLockItem1 = 14;

		public const int RoleLockItem2 = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportSubView activityNewPlayerSupportSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityNewPlayerSupportSubView.AdventureEntrance = new ActivityNewPlayerSupportEntranceItem();
					activityNewPlayerSupportSubView.AdventureEntrance.SetEntranceFunc(activityNewPlayerSupportSubView.AdventureEntranceFunc);
					UniTask val = activityNewPlayerSupportSubView.AdventureEntrance.CreateThenShowByActorAsync(((UActorComponent)activityNewPlayerSupportSubView.GetItem(6)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				activityNewPlayerSupportSubView.AdventureEntrance.BindRedDot(ERedDotName.RedDotNewPlayerSupportAdventure);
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

	private ActivityNewPlayerSupportData? ActivityData;

	private UUIText? TimeTxt;

	private bool IsRemainTimeActive;

	private string RemainTimeText = "";

	private string ChosenText = "";

	private GenericLayout<ActivityNewPlayerSupportTaskItem, IActivityNewPlayerSupportTaskItemData>? TaskLayout;

	private ActivityNewPlayerSupportEntranceItem? AdventureEntrance;

	protected override void OnSetData()
	{
		ActivityData = ActivityBaseData as ActivityNewPlayerSupportData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnChangeRoleClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		ChosenText = ConfigCommonParamById.GetStringConfig("NewPlayerSupportTrialRoleChosenDesc");
		TaskLayout = new GenericLayout<ActivityNewPlayerSupportTaskItem, IActivityNewPlayerSupportTaskItemData>((UUILayoutBase)(object)GetHorizontalLayout(9), CreateLayoutItem);
		TimeTxt = GetText(1);
		IsRemainTimeActive = ActivityData.EndShowTime != 0;
		((UUIItem)TimeTxt).SetUIActive(IsRemainTimeActive);
		GetText(0).SetText(ActivityData.GetTitle(), true);
		GetText(2).SetText(ActivityData.GetDesc(), true);
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotNewPlayerSupportTrialRoleEntrance, GetItem(12));
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotNewPlayerSupportTrialRoleEntrance, GetItem(12));
	}

	protected override void OnBeforeShow()
	{
		RefreshTrailRoleView();
		RefreshTaskView();
		EventSystem.Instance.Emit(EEventName.OnActivityNewPlayerSupportEntranceRedDotUpdate);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivityNewPlayerSupportTaskUpdate, (Action)OnTaskUpdate);
		EventSystem.Instance.Add<int>(EEventName.OnActivityNewPlayerSupportCurTrialRoleChange, OnCurTrialRoleChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivityNewPlayerSupportTaskUpdate, (Action)OnTaskUpdate);
		EventSystem.Instance.Remove(EEventName.OnActivityNewPlayerSupportCurTrialRoleChange, (Delegate)new Action<int>(OnCurTrialRoleChange));
	}

	protected override void OnRefreshView()
	{
		RefreshTrailRoleView();
		RefreshTaskView();
		EventSystem.Instance.Emit(EEventName.OnActivityNewPlayerSupportEntranceRedDotUpdate);
	}

	private void SetRemainTimeActive(bool isActive)
	{
		if (IsRemainTimeActive != isActive)
		{
			IsRemainTimeActive = isActive;
			((UUIItem)TimeTxt).SetUIActive(isActive);
		}
	}

	private void SetRemainTimeText()
	{
		var (flag, text) = GetIsInRemainTime();
		SetRemainTimeActive(flag);
		if (flag)
		{
			TimeTxt.SetText(text, true);
		}
	}

	private (bool, string) GetIsInRemainTime()
	{
		if (!ActivityData.CheckIfInShowTime())
		{
			return (false, "");
		}
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, RemainTimeText);
		return (true, remainTimeText);
	}

	protected override void OnTimer(float gap)
	{
		SetRemainTimeText();
	}

	private void RefreshTrailRoleView()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		TrialRoleGroupData curUseTrialRoleData = ActivityData.CurUseTrialRoleData;
		bool flag = curUseTrialRoleData != null;
		UUITexture roleTex = GetTexture(4);
		((UUIItem)roleTex).SetUIActive(flag);
		UUIText text = GetText(11);
		((UUIItem)text).SetUIActive(flag);
		UUIText text2 = GetText(13);
		((UUIItem)text2).SetUIActive(!flag);
		UUIItem item = GetItem(14);
		UUIItem item2 = GetItem(15);
		if (flag)
		{
			Nullable val = TrialRoleConfig.Instance?.GetRoleConfigByTrialRoleId(curUseTrialRoleData.TrialRoleId);
			RoleInfo value = val.Value;
			string formationRoleCard = value.FormationRoleCard;
			SetTextureByPath(formationRoleCard, roleTex, null, (bool _) =>
			{
				((UUITextureBase)roleTex).SetSizeFromTexture();
			});
			value = val.Value;
			string text3 = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
			string text4 = ConfigMultiTextLang.GetLocalTextNew(ChosenText, (string)null) ?? "";
			text.SetText(text3 + " <color=#e6efff><size=-6>" + text4 + "</size></color>", true);
			LguiUtil.Instance.SetLocalTextNew(text2, ChosenText);
			item.SetUIActive(false);
			item2.SetUIActive(false);
		}
		else
		{
			EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
			item.SetUIActive(playerGender == EPlayerGender.Male);
			item2.SetUIActive(playerGender == EPlayerGender.Female);
			LguiUtil.Instance.SetLocalTextNew(text2, "PrefabTextItem_436156489_Text");
		}
	}

	private void RefreshTaskView()
	{
		List<ActivityNewPlayerSupportTaskData> list = ActivityData?.GetTaskDataList();
		if (list != null)
		{
			int count = list.Count;
			List<IActivityNewPlayerSupportTaskItemData> list2 = new List<IActivityNewPlayerSupportTaskItemData>();
			for (int i = 0; i < count; i++)
			{
				list2.Add(new ActivityNewPlayerSupportTaskItemData
				{
					TaskData = list[i],
					ShowDecoration = (i != count - 1)
				});
			}
			TaskLayout?.RefreshByData(list2);
		}
	}

	private void OnChangeRoleClick()
	{
		ActivityNewPlayerSupportController.Instance?.OpenTrialRoleView();
	}

	private ActivityNewPlayerSupportTaskItem CreateLayoutItem()
	{
		return new ActivityNewPlayerSupportTaskItem();
	}

	private void OnTaskUpdate()
	{
		RefreshTaskView();
	}

	private void OnCurTrialRoleChange(int _)
	{
		RefreshTrailRoleView();
	}

	private void AdventureEntranceFunc()
	{
		IActivityRegressMainViewOpenData activityRegressMainViewOpenData = new IActivityRegressMainViewOpenData
		{
			SubView = EActivityMainSubViewNewType.Adventure,
			OpenType = EActivityRegressMainViewOpenDataType.NewPlayer
		};
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, activityRegressMainViewOpenData);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		string text = configParams[0];
		if (text == "NewPlayer_Award" || text.Contains("NewPlayer_AwardSlot"))
		{
			int index = 0;
			ActivityNewPlayerSupportTaskItem activityNewPlayerSupportTaskItem = TaskLayout?.GetLayoutItemByIndex(index);
			UUIItem val = activityNewPlayerSupportTaskItem?.GetReceiveBtn();
			if (text == "NewPlayer_Award")
			{
				if (val == null)
				{
					return null;
				}
				return new UUIItem[2] { val, val };
			}
			UUIItem val2 = activityNewPlayerSupportTaskItem?.GetGuideUiItem("0");
			if (val2 == null || val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val2 };
		}
		return null;
	}
}
