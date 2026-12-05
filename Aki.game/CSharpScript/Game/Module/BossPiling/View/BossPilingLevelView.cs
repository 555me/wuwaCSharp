using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BossPiling.View.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingLevelView(UiViewInfo info) : UiViewBase(info)
{
	private enum EDefine
	{
		CaptionItem,
		TxtTitle,
		SpriteFrameHover,
		TxtBuffView,
		PanelBuff,
		BuffItem,
		TxtTitleScore,
		ContentScore,
		TargetItem,
		ScrollViewDefault,
		ContentLevelInfo,
		LevelInfo1,
		PanelTeam,
		BtnConfirm,
		BtnBuff,
		LevelInfo2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingLevelView bossPilingLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					bossPilingLevelView.CurLevel = (int)bossPilingLevelView.OpenParam;
					bossPilingLevelView.PanelTeam = new BossPilingTeamPanel(bossPilingLevelView.CurLevel);
					List<UniTask> list = new List<UniTask> { bossPilingLevelView.PanelTeam.CreateThenShowByActorAsync(((UActorComponent)bossPilingLevelView.GetItem(12)).GetOwner()) };
					bossPilingLevelView.LevelInfo1 = new BossPilingLevelDescItem();
					bossPilingLevelView.LevelInfo1.OnClickedCb = bossPilingLevelView.OnClickedView;
					list.Add(bossPilingLevelView.LevelInfo1.CreateThenShowByActorAsync(((UActorComponent)bossPilingLevelView.GetItem(11)).GetOwner()));
					bossPilingLevelView.LevelInfo2 = new BossPilingLevelDescItem();
					bossPilingLevelView.LevelInfo2.OnClickedCb = bossPilingLevelView.OnClickedView;
					list.Add(bossPilingLevelView.LevelInfo2.CreateThenShowByActorAsync(((UActorComponent)bossPilingLevelView.GetItem(15)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	protected int CurLevel;

	protected List<BossPilingLevelDescInfo> LevelDataList = new List<BossPilingLevelDescInfo>();

	protected PopupCaptionItem CaptionItem;

	protected GenericLayout<BossPilingBuffSimpleItem, int> BuffLayout;

	protected GenericLayout<BossPilingScoreTabItem, BossPilingScoreTabInfo> ScoreLayout;

	protected BossPilingLevelDescItem LevelInfo1;

	protected BossPilingLevelDescItem LevelInfo2;

	protected BossPilingTeamPanel PanelTeam;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (10, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnClickedConfirm));
		num++;
		span2[num] = (14, new Action(OnClickedBuff));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickedClose);
		CaptionItem.SetHelpBtnActive(state: false);
		bool flag = BossPilingModel.Instance.CheckIsBossPiling();
		CaptionItem.SetHomeBtnShowState(!flag);
		BuffLayout = new GenericLayout<BossPilingBuffSimpleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(4), CreateBuffItem);
		ScoreLayout = new GenericLayout<BossPilingScoreTabItem, BossPilingScoreTabInfo>((UUILayoutBase)(object)GetVerticalLayout(7), CreateScoreItem);
		RefreshPanel();
	}

	protected void RefreshPanel()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelInfo = BossPilingConfig.Instance.GetLevelInfo(CurLevel);
		PublicUtil instance = PublicUtil.Instance;
		BossPilingLevels value = levelInfo.Value;
		string configTextByKey = instance.GetConfigTextByKey(value.LevelName);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BossPilingActivity_DungeonDetail01", new _003C_003Ez__ReadOnlySingleElementList<object>(configTextByKey));
		value = levelInfo.Value;
		List<int> data = new List<int>(value.BuffShow());
		BuffLayout.RefreshByData(data);
		BossPilingLevelInfo levelInfo2 = BossPilingModel.Instance.GetActivityData().GetLevelInfo(CurLevel);
		List<BossPilingScoreTabInfo> list = new List<BossPilingScoreTabInfo>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = levelInfo.Value;
			if (num2 >= value.Achievement().Length)
			{
				break;
			}
			value = levelInfo.Value;
			int num3 = value.Achievement()[num];
			BossPilingScoreTabInfo item = new BossPilingScoreTabInfo
			{
				BossHp = num3,
				Quality = num + 1,
				IsAchieve = (levelInfo2.BossHp >= num3)
			};
			list.Add(item);
			num++;
		}
		ScoreLayout.RefreshByData(list);
		List<BossPilingLevelDescInfo> levelDataList = GetLevelDataList();
		LevelInfo1.Refresh(levelDataList[0], isSelected: false, 0);
		LevelInfo2.Refresh(levelDataList[1], isSelected: false, 1);
	}

	protected List<BossPilingLevelDescInfo> GetLevelDataList()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (LevelDataList.Count > 0)
		{
			return LevelDataList;
		}
		BossPilingLevels value = BossPilingConfig.Instance.GetLevelInfo(CurLevel).Value;
		BossPilingLevelDescInfo item = new BossPilingLevelDescInfo
		{
			IsFirstLevel = true,
			LevelId = value.InstIds()[0],
			LevelMechanism = value.LevelMechanism1,
			MonsterDesc = value.LevelMonsterDesc1,
			LevelDesc = value.LevelDesc1
		};
		LevelDataList.Add(item);
		BossPilingLevelDescInfo item2 = new BossPilingLevelDescInfo
		{
			IsFirstLevel = false,
			LevelId = value.InstIds()[1],
			LevelMechanism = value.LevelMechanism2,
			MonsterDesc = value.LevelMonsterDesc2,
			LevelDesc = value.LevelDesc2
		};
		LevelDataList.Add(item2);
		return LevelDataList;
	}

	private BossPilingBuffSimpleItem CreateBuffItem()
	{
		return new BossPilingBuffSimpleItem();
	}

	private BossPilingScoreTabItem CreateScoreItem()
	{
		return new BossPilingScoreTabItem();
	}

	private void OnClickedClose()
	{
		CloseMe();
	}

	private void OnClickedView(bool isFirst)
	{
		List<BossPilingLevelDescInfo> levelDataList = GetLevelDataList();
		BossPilingLevelDetailInfo param = new BossPilingLevelDetailInfo
		{
			IsFirst = isFirst,
			LevelList = levelDataList
		};
		UiManager.Instance.OpenView(EUiViewName.BossPilingLevelDescView, param);
	}

	private void OnClickedConfirm()
	{
		(List<int>, List<int>) teamListResult = PanelTeam.GetTeamListResult();
		List<int> teamList = teamListResult.Item1;
		List<int> tagList = teamListResult.Item2;
		int num = 0;
		foreach (int item in teamList)
		{
			if (item != 0)
			{
				num++;
			}
		}
		if (num == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_NoRole_Text");
		}
		else if (num < 3)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BossRushRoleLess);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				BossPilingController.Instance.RequestChallenge(CurLevel, teamList, tagList);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			BossPilingController.Instance.RequestChallenge(CurLevel, teamList, tagList);
		}
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		BossPilingModel.Instance.CloseActivityView(closeActivities);
	}

	private void OnClickedBuff()
	{
		BossPilingBuffViewInfo param = new BossPilingBuffViewInfo
		{
			LevelId = CurLevel,
			InGame = false
		};
		UiManager.Instance.OpenView(EUiViewName.BossPilingBuffView, param);
	}
}
