using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

public class BabelTowerDeTermSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int LevelDetailBtn = 1;

		public const int DeTermScrollView = 2;

		public const int DeTermScrollItem = 3;

		public const int ClearBtn = 4;

		public const int DesScrollView = 5;

		public const int DesScrollItem = 6;

		public const int DesNoneItem = 7;

		public const int NameText = 8;

		public const int DesText = 9;

		public const int TargetStarText = 10;

		public const int LowStarItem = 11;

		public const int LowStarText = 12;

		public const int CurrentStarText = 13;

		public const int HardItem = 14;

		public const int HardText = 15;

		public const int QuestBtn = 16;

		public const int ConfirmBtn = 17;

		public const int TargetDesText = 18;

		public const int DifficultyEffectItem = 19;

		public const int QuestBtnRedDotItem = 20;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerDeTermSelectView _003C_003E4__this;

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
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerDeTermSelectView babelTowerDeTermSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					babelTowerDeTermSelectView.CaptionItem = new PopupCaptionItem();
					UniTask val = babelTowerDeTermSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)babelTowerDeTermSelectView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				babelTowerDeTermSelectView.CaptionItem.SetCloseCallBack(babelTowerDeTermSelectView.CloseSelf);
				babelTowerDeTermSelectView.DeTermScrollView = new GenericScrollViewNew<BabelTowerDeTermSelectItem, IBabelTowerDeTermSelectItemInfo>(babelTowerDeTermSelectView.GetScrollViewWithScrollbar(2), babelTowerDeTermSelectView.InitDeTermItem);
				babelTowerDeTermSelectView.DesScrollView = new GenericScrollViewNew<BabelTowerDeTermSelectDesItem, int>(babelTowerDeTermSelectView.GetScrollViewWithScrollbar(5), babelTowerDeTermSelectView.InitDesItem);
				babelTowerDeTermSelectView.LevelSequencePlayer = new LevelSequencePlayer(babelTowerDeTermSelectView.RootItem);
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
	private struct _003CRequestDeTermChose_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerDeTermSelectView _003C_003E4__this;

		public List<int> selectDeTermList;

		public int currentStar;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerDeTermSelectView babelTowerDeTermSelectView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = BabelTowerController.Instance.SelectBabelActivityDeTermRequest(babelTowerDeTermSelectView.LevelId, selectDeTermList).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestDeTermChose_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(babelTowerDeTermSelectView.LevelId);
					BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
					BabelActivityLevelInfo val2;
					if (babelTowerLevelConfig.IsDifficult)
					{
						val2 = (babelTowerData.HardLevelDataMap.TryGetValue(babelTowerDeTermSelectView.LevelId, out BabelActivityLevelInfo value) ? value : null);
					}
					else
					{
						val2 = (babelTowerData.NormalLevelDataMap.TryGetValue(babelTowerDeTermSelectView.LevelId, out BabelActivityLevelInfo value2) ? value2 : null);
					}
					List<int> list = new List<int>();
					RepeatedField<int> val3 = ((val2 != null) ? val2.RoleSelection : null);
					for (int i = 0; i < 3; i++)
					{
						if (val3 != null && val3.Count > i)
						{
							list.Add(val3[i]);
						}
						else
						{
							list.Add(0);
						}
					}
					BabelTowerController.Instance.RemoveOutdatedMainRoleTrialIds(list);
					BabelTowerLevelInfo param = new BabelTowerLevelInfo
					{
						BabelTowerLevelId = babelTowerDeTermSelectView.LevelId,
						InstanceId = babelTowerLevelConfig.InstId,
						RoleList = list,
						BuffList = ((((val2 != null) ? val2.MaxPassBuffSelection : null) != null) ? new List<int>((IEnumerable<int>)val2.MaxPassBuffSelection) : new List<int> { -1, -1 }),
						BuffCount = babelTowerLevelConfig.OptionalBabelBuffNum,
						StarNumber = currentStar
					};
					if (babelTowerLevelConfig.IsDifficult)
					{
						UiManager.Instance.OpenView(EUiViewName.BabelTowerHardLevelInfoViewNew, param);
					}
					else
					{
						UiManager.Instance.OpenView(EUiViewName.BabelTowerLevelInfoView, param);
					}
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

	private PopupCaptionItem? CaptionItem;

	private int LevelId;

	private GenericScrollViewNew<BabelTowerDeTermSelectItem, IBabelTowerDeTermSelectItemInfo>? DeTermScrollView;

	private List<IBabelTowerDeTermSelectItemInfo> DeTermScrollViewDataList = new List<IBabelTowerDeTermSelectItemInfo>();

	private GenericScrollViewNew<BabelTowerDeTermSelectDesItem, int>? DesScrollView;

	private int LastDiff;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIArtText));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (17, new Action(OnClickConfirmBtn));
		num++;
		span2[num] = (4, new Action(OnClickClearBtn));
		num++;
		span2[num] = (16, new Action(OnClickQuestBtn));
		num++;
		span2[num] = (1, new Action(OnClickLevelDetailBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		RedDotController.Instance.BindRedDot(ERedDotName.BabelTowerQuestRedDot, GetItem(20));
		LevelId = (int)(OpenParam ?? ((object)0));
		((UUIItem)GetText(9)).SetUIActive(false);
		BabelTowerModel.Instance.DeTermSelectInfo.Clear();
		BabelTowerModel.Instance.DeTermSelectIndex = 0;
		InitDeTermScrollView();
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetScrollViewWithScrollbar(2)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
		UActorComponent componentByClass2 = ((AActor)((UUIScrollViewComponent)GetScrollViewWithScrollbar(5)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj2 = ((componentByClass2 is UUIInturnAnimController) ? componentByClass2 : null);
		if (obj2 != null)
		{
			((UUIInturnAnimController)obj2).Play("", -1, false);
		}
		BabelTowerModel.Instance.CurrentSelectLevel = LevelId;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BabelTowerRefreshLevelInfo, (Action)BabelTowerRefreshLevelInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BabelTowerRefreshLevelInfo, (Action)BabelTowerRefreshLevelInfo);
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerQuestRedDot, GetItem(20));
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void RefreshView()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(LevelId);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), babelTowerLevelConfig.NameText);
		GetItem(19).SetUIActive(babelTowerLevelConfig.IsDifficult);
		if (babelTowerLevelConfig.IsDifficult)
		{
			int num = (BabelTowerController.Instance.GetBabelTowerData().HardLevelDataMap.TryGetValue(LevelId, out BabelActivityLevelInfo value) ? value.PassStar : 0);
			GetText(10).SetText(num.ToString() ?? "", true);
			LguiUtil.Instance.SetLocalTextNew(GetText(18), "BabelTowerHardStar");
		}
		else
		{
			GetText(10).SetText(babelTowerLevelConfig.PassStar.ToString() ?? "", true);
			LguiUtil.Instance.SetLocalTextNew(GetText(18), "BabelTowerNormalStar");
		}
	}

	private void InitDeTermScrollView()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(LevelId);
		DeTermScrollViewDataList.Clear();
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		List<int> dailyDeTerm = (babelTowerData.GetDailyLevel().Contains(LevelId) ? babelTowerData.GetDailyDeTerm() : new List<int>());
		if (babelTowerLevelConfig.FixBabelDeTermdsLength > 0)
		{
			List<int> list = new List<int>();
			int num = 1;
			for (int i = 0; i < babelTowerLevelConfig.FixBabelDeTermdsLength; i++)
			{
				int num2 = babelTowerLevelConfig.FixBabelDeTermds(i);
				BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(num2);
				for (num = 1; babelTowerDeTerm.Star > num; num++)
				{
					list.Add(0);
				}
				list.Add(num2);
				for (num++; num <= 3; num++)
				{
					list.Add(0);
				}
				BabelTowerSelectInfo value = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.StaticSelect,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				BabelTowerModel.Instance.DeTermSelectInfo[num2] = value;
			}
			BabelTowerDeTermSelectItemInfo item = new BabelTowerDeTermSelectItemInfo
			{
				IsNecessary = true,
				AllDeTerm = list,
				DailyDeTerm = dailyDeTerm,
				OnChangeSelectDeTerm = OnChangeDeTerm
			};
			DeTermScrollViewDataList.Add(item);
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < babelTowerLevelConfig.BabelTowerDeTermMutexArrayLength; j++)
		{
			int id = babelTowerLevelConfig.BabelTowerDeTermMutexArray(j);
			list2 = new List<int>();
			BabelTowerDeTermMutex babelTowerDeTermMutual = BabelTowerConfig.Instance.GetBabelTowerDeTermMutual(id);
			for (int k = 0; k < babelTowerDeTermMutual.MutexDeTermGroupLength; k++)
			{
				int groupId = babelTowerDeTermMutual.MutexDeTermGroup(k);
				list2.AddRange(GetDeTermListByGroupId(groupId));
			}
			BabelTowerDeTermSelectItemInfo item2 = new BabelTowerDeTermSelectItemInfo
			{
				IsNecessary = false,
				AllDeTerm = list2,
				DailyDeTerm = dailyDeTerm,
				OnChangeSelectDeTerm = OnChangeDeTerm
			};
			DeTermScrollViewDataList.Add(item2);
		}
		DeTermScrollView?.RefreshByData(DeTermScrollViewDataList);
		RefreshDesScrollView();
	}

	private List<int> GetDeTermListByGroupId(int groupId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		List<int> list = new List<int>();
		List<BabelTowerDeTerm> list2 = new List<BabelTowerDeTerm>(BabelTowerConfig.Instance.GetBabelTowerDeTermByGroupId(groupId));
		list2.Sort((BabelTowerDeTerm a, BabelTowerDeTerm b) => (a.Line != b.Line) ? (a.Line - b.Line) : (a.Star - b.Star));
		int num = 1;
		int num2 = 1;
		foreach (BabelTowerDeTerm item in list2)
		{
			BabelTowerDeTerm current = item;
			if (num2 != current.Line)
			{
				num2 = current.Line;
				num = 1;
			}
			for (; current.Star > num; num++)
			{
				list.Add(0);
			}
			list.Add(current.Id);
			if (babelTowerData.GetDeTermIsLock(current.Id))
			{
				BabelTowerSelectInfo value = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.Lock,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				BabelTowerModel.Instance.DeTermSelectInfo[current.Id] = value;
			}
			else if (babelTowerData.GetDeTermIsUse(LevelId, current.Id))
			{
				BabelTowerSelectInfo value2 = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.Select,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				BabelTowerModel.Instance.DeTermSelectInfo[current.Id] = value2;
			}
			else
			{
				BabelTowerSelectInfo value3 = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.Select,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				BabelTowerModel.Instance.DeTermSelectInfo[current.Id] = value3;
			}
			num++;
		}
		for (; num <= 3; num++)
		{
			list.Add(0);
		}
		return list;
	}

	private void OnClickConfirmBtn()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		List<int> selectDeTermList = new List<int>();
		Dictionary<int, IBabelTowerSelectInfo> deTermSelectInfo = BabelTowerModel.Instance.DeTermSelectInfo;
		int currentStar = 0;
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in deTermSelectInfo)
		{
			if (item.Value.State == EBabelTowerDeTermState.Select)
			{
				selectDeTermList.Add(item.Key);
			}
			if (item.Value.State == EBabelTowerDeTermState.Select || item.Value.State == EBabelTowerDeTermState.StaticSelect)
			{
				BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(item.Key);
				currentStar += babelTowerDeTerm.Star;
			}
		}
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(LevelId);
		if (currentStar >= babelTowerLevelConfig.PassStar)
		{
			UniTaskExtensions.Forget(RequestDeTermChose(selectDeTermList, currentStar));
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BabelTowerLowStarConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(RequestDeTermChose(selectDeTermList, currentStar));
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003CRequestDeTermChose_003Ed__20))]
	private UniTask RequestDeTermChose(List<int> selectDeTermList, int currentStar)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestDeTermChose_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selectDeTermList = selectDeTermList;
		obj.currentStar = currentStar;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestDeTermChose_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickQuestBtn()
	{
		if (!BabelTowerController.Instance.GetBabelTowerData().CheckIfInOpenTime())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerIsNotOpen");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.BabelTowerQuestView);
		}
	}

	private void OnClickLevelDetailBtn()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(LevelId);
		UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, babelTowerLevelConfig.InstId);
	}

	private void OnClickClearBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BabelTowerClearDeTerm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(BabelTowerController.Instance.SelectBabelActivityDeTermRequest(LevelId, new List<int>()));
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private BabelTowerDeTermSelectItem InitDeTermItem()
	{
		return new BabelTowerDeTermSelectItem();
	}

	private BabelTowerDeTermSelectDesItem InitDesItem()
	{
		return new BabelTowerDeTermSelectDesItem
		{
			OnClickCallBack = OnClickDesBtn
		};
	}

	private void OnChangeDeTerm(int deTerm)
	{
		RefreshDesScrollView(deTerm);
	}

	private void RefreshDesScrollView(int? deTerm = null)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		Dictionary<int, IBabelTowerSelectInfo> map = BabelTowerModel.Instance.DeTermSelectInfo;
		int num = 0;
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in map)
		{
			if (item.Key != 0 && (item.Value.State == EBabelTowerDeTermState.Select || item.Value.State == EBabelTowerDeTermState.StaticSelect))
			{
				list.Add(item.Key);
				BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(item.Key);
				num += babelTowerDeTerm.Star;
			}
		}
		list.Sort((int a, int b) => map[b].SelectIndex - map[a].SelectIndex);
		DesScrollView?.RefreshByData(list, () =>
		{
			if (!deTerm.HasValue)
			{
				return;
			}
			foreach (BabelTowerDeTermSelectDesItem scrollItem in DesScrollView.GetScrollItemList())
			{
				if (scrollItem.DeTermId == deTerm)
				{
					DesScrollView?.LateScrollTo(scrollItem.GetRootItem());
					scrollItem.PlayChoseSequence();
				}
			}
		});
		GetArtText(13).SetText(((num < 10) ? "0" : "") + num);
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(LevelId);
		bool uIActive = num < babelTowerLevelConfig.PassStar;
		GetItem(11).SetUIActive(uIActive);
		GetItem(7).SetUIActive(list.Count <= 0);
		Nullable val = BabelTowerModel.Instance.CalculateDifficultyConfigByStarNum(babelTowerLevelConfig.ActivityId, num);
		if (!val.HasValue)
		{
			return;
		}
		BabelTowerDifficulty value;
		if (LastDiff < 2)
		{
			value = val.Value;
			if (value.DifficultyId >= 2)
			{
				LevelSequencePlayer?.PlaySequencePurely("Highest");
				goto IL_01ed;
			}
		}
		if (LastDiff >= 2)
		{
			value = val.Value;
			if (value.DifficultyId < 2)
			{
				LevelSequencePlayer?.PlaySequencePurely("HighestClose");
			}
		}
		goto IL_01ed;
		IL_01ed:
		value = val.Value;
		LastDiff = value.DifficultyId;
		value = val.Value;
		FColor color = FColor.FromHex(value.TextBgColor);
		GetItem(14).SetColor(color);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(15);
		value = val.Value;
		instance.SetLocalTextNew(text, value.DifficultyTextKey);
	}

	private void OnClickDesBtn(int deTerm)
	{
		for (int i = 0; i < DeTermScrollViewDataList.Count; i++)
		{
			if (DeTermScrollViewDataList[i].AllDeTerm.Contains(deTerm))
			{
				UUIItem itemByIndex = DeTermScrollView.GetItemByIndex(i);
				DeTermScrollView.ScrollTo(itemByIndex);
				DeTermScrollView.GetScrollItemByIndex(i)?.PlayPositionSequence(deTerm);
			}
		}
	}

	private void BabelTowerRefreshLevelInfo()
	{
		foreach (BabelTowerDeTermSelectItem scrollItem in DeTermScrollView.GetScrollItemList())
		{
			scrollItem.ClearSelect();
		}
		InitDeTermScrollView();
	}
}
