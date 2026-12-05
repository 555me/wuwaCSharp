using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerSvBuffItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ColorFrameSprite = 0;

		public const int BtnLook = 1;

		public const int DeBuffTopTips = 2;

		public const int DeBuffItemScroll = 3;

		public const int UiItemDeBuffItemGroup = 4;

		public const int BtnFunctionDel = 5;

		public const int BtnQuickSelect = 6;

		public const int TxtDeBuffValue = 7;

		public const int BtnApply = 8;

		public const int TitleNameText = 9;

		public const int ApplyBtnGroupItem = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerSvBuffItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerSvBuffItem babelTowerSvBuffItem = _003C_003E4__this;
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
						goto IL_0143;
					}
					val2 = ((UiPanelBase)babelTowerSvBuffItem).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = babelTowerSvBuffItem.GetScrollViewWithScrollbar(3);
				if (scrollViewWithScrollbar != null)
				{
					UUIItem item = babelTowerSvBuffItem.GetItem(4);
					if (item != null)
					{
						AActor owner = ((UActorComponent)item).GetOwner();
						AUIBaseActor val3 = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
						if (val3 != null)
						{
							babelTowerSvBuffItem.BuffScrollView = new GenericScrollViewNew<MutexGroupItem, IBabelTowerMutexGroupData>(scrollViewWithScrollbar, babelTowerSvBuffItem.CreateMutexGroupItem, val3);
							babelTowerSvBuffItem.ApplyButton = new ButtonItem();
							val2 = babelTowerSvBuffItem.ApplyButton.CreateThenShowByActorAsync(((UActorComponent)babelTowerSvBuffItem.GetItem(8)).GetOwner());
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_0143;
						}
					}
				}
				goto end_IL_000e;
				IL_0143:
				val.GetResult();
				babelTowerSvBuffItem.ApplyButton.SetLocalTextNew("BabelQuickSelect_Confirm");
				babelTowerSvBuffItem.ApplyButton.SetFunction(babelTowerSvBuffItem.OnClickConfirmBtn);
				end_IL_000e:;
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

	private const int MAX_STAR_NUM = 3;

	private GenericScrollViewNew<MutexGroupItem, IBabelTowerMutexGroupData>? BuffScrollView;

	private int LevelId;

	private bool IsQuickSelectPanelOpen;

	private ButtonItem? ApplyButton;

	public Action<int, int>? OnBuffClick;

	public Action<int>? OnDeTermToggle;

	public Action<int>? OnDesRightRefresh;

	public Action? OnQuickSelectClick;

	public Action? OnClearClick;

	public Action? OnConfirmClick;

	public Action<int>? OnRefreshStarNum;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickLookBtn));
		num++;
		span2[num] = (6, new Action(OnClickQuickSelectBtn));
		num++;
		span2[num] = (5, new Action(OnClickDelBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetLevelId(int levelId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		LevelId = levelId;
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelId);
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(babelTowerLevelConfig.IsDifficult);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!babelTowerLevelConfig.IsDifficult);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), babelTowerLevelConfig.NameText ?? "");
		RefreshBuffList();
		RefreshStarNum();
	}

	public void RefreshBuffList(List<IBabelTowerMutexGroupData>? dataList = null)
	{
		List<IBabelTowerMutexGroupData> data = dataList ?? BuildMutexGroupDataList();
		BuffScrollView?.RefreshByData(data);
	}

	public void SetActionButtonsVisible(bool visible, bool? showQuickSelect = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(visible);
		}
		if (showQuickSelect.HasValue)
		{
			UUIButtonComponent? button2 = GetButton(6);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(showQuickSelect.Value);
			}
		}
	}

	public void SetQuickSelectPanelVisible(bool visible)
	{
		IsQuickSelectPanelOpen = visible;
		UUIText? text = GetText(7);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(visible);
		}
		ApplyButton?.SetUiActive(visible);
	}

	public void SetQuickSelectComponentsOpacity(int quickIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsQuickSelectMode();
		bool flag2 = quickIndex >= 0;
		float uIItemAlpha = ((flag && !flag2) ? 0.8f : 1f);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIItemAlpha(uIItemAlpha);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIItemAlpha(uIItemAlpha);
		}
	}

	public bool IsQuickSelectMode()
	{
		return IsQuickSelectPanelOpen;
	}

	public MutexGroupItem? FindMutexGroupItemByDeTermId(int deTermId)
	{
		GenericScrollViewNew<MutexGroupItem, IBabelTowerMutexGroupData> buffScrollView = BuffScrollView;
		if (buffScrollView == null)
		{
			return null;
		}
		foreach (MutexGroupItem scrollItem in buffScrollView.GetScrollItemList())
		{
			if (scrollItem.GetBuffItemById(deTermId) != null)
			{
				return scrollItem;
			}
		}
		return null;
	}

	public void ScrollToDeTerm(int deTermId)
	{
		GenericScrollViewNew<MutexGroupItem, IBabelTowerMutexGroupData> buffScrollView = BuffScrollView;
		if (buffScrollView == null || deTermId == 0)
		{
			return;
		}
		foreach (MutexGroupItem scrollItem in buffScrollView.GetScrollItemList())
		{
			SvBuffGridItem buffItemById = scrollItem.GetBuffItemById(deTermId);
			if (buffItemById != null)
			{
				buffScrollView.LateScrollTo(scrollItem.GetRootItem());
				buffItemById.FlashHighlight();
				break;
			}
		}
	}

	public void RefreshStarNum()
	{
		int currentDeTermStar = BabelTowerModel.Instance.GetCurrentDeTermStar();
		int selectedDeTermCount = BabelTowerModel.Instance.GetSelectedDeTermCount();
		SetStarNumText(selectedDeTermCount);
		RefreshDifficultyColor(currentDeTermStar);
		OnRefreshStarNum?.Invoke(currentDeTermStar);
	}

	private void SetStarNumText(int selectedCount)
	{
		UUIText text = GetText(7);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "BabelQuickSelect_star", new _003C_003Ez__ReadOnlySingleElementList<object>(selectedCount));
		}
	}

	private void RefreshDifficultyColor(int currentStar)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBabelTowerLevelById.GetConfig(LevelId, true);
		if (!config.HasValue)
		{
			return;
		}
		BabelTowerLevel valueOrDefault = config.GetValueOrDefault();
		Nullable val = BabelTowerModel.Instance.CalculateDifficultyConfigByStarNum(valueOrDefault.ActivityId, currentStar);
		if (val.HasValue)
		{
			BabelTowerDifficulty valueOrDefault2 = val.GetValueOrDefault();
			FColor color = FColor.FromHex(valueOrDefault2.TextBgColor);
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(color);
			}
		}
	}

	private List<IBabelTowerMutexGroupData> BuildMutexGroupDataList()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBabelTowerLevelById.GetConfig(LevelId, true);
		if (config.HasValue)
		{
			BabelTowerLevel valueOrDefault = config.GetValueOrDefault();
			List<IBabelTowerMutexGroupData> list = new List<IBabelTowerMutexGroupData>();
			bool value = true;
			if (valueOrDefault.FixBabelDeTermdsLength > 0)
			{
				List<int> list2 = new List<int>();
				for (int i = 0; i < valueOrDefault.FixBabelDeTermdsLength; i++)
				{
					int num = valueOrDefault.FixBabelDeTermds(i);
					BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(num);
					int j;
					for (j = 1; babelTowerDeTerm.Star > j; j++)
					{
						list2.Add(0);
					}
					list2.Add(num);
					for (j++; j <= 3; j++)
					{
						list2.Add(0);
					}
				}
				list.Add(new BabelTowerMutexGroupData
				{
					MutexId = 0,
					GroupId = 0,
					DeTermList = list2,
					IsNecessary = value
				});
			}
			for (int k = 0; k < valueOrDefault.BabelTowerDeTermMutexArrayLength; k++)
			{
				int num2 = valueOrDefault.BabelTowerDeTermMutexArray(k);
				BabelTowerDeTermMutex babelTowerDeTermMutual = BabelTowerConfig.Instance.GetBabelTowerDeTermMutual(num2);
				List<int> mergedDeTermListByMutexId = GetMergedDeTermListByMutexId(babelTowerDeTermMutual);
				int value2 = 0;
				foreach (int item in mergedDeTermListByMutexId)
				{
					if (item != 0)
					{
						IBabelTowerSelectInfo? valueOrDefault2 = BabelTowerModel.Instance.DeTermSelectInfo.GetValueOrDefault(item);
						if (valueOrDefault2 != null && valueOrDefault2.State == EBabelTowerDeTermState.Select)
						{
							value2 = item;
							break;
						}
					}
				}
				list.Add(new BabelTowerMutexGroupData
				{
					MutexId = num2,
					GroupId = ((babelTowerDeTermMutual.MutexDeTermGroupLength > 0) ? babelTowerDeTermMutual.MutexDeTermGroup(0) : 0),
					DeTermList = mergedDeTermListByMutexId,
					CurrentDeTermId = value2
				});
			}
			return list;
		}
		return new List<IBabelTowerMutexGroupData>();
	}

	private List<int> GetMergedDeTermListByMutexId(BabelTowerDeTermMutex mutexConfig)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		for (int i = 0; i < mutexConfig.MutexDeTermGroupLength; i++)
		{
			int id = mutexConfig.MutexDeTermGroup(i);
			List<BabelTowerDeTerm> list2 = new List<BabelTowerDeTerm>(BabelTowerConfig.Instance.GetBabelTowerDeTermByGroupId(id));
			list2.Sort((BabelTowerDeTerm a, BabelTowerDeTerm b) => a.Star - b.Star);
			for (int num = 1; num <= 3; num++)
			{
				Nullable val = null;
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					BabelTowerDeTerm val2 = list2[num2];
					if (val2.Star == num)
					{
						val = list2[num2];
						break;
					}
				}
				if (val.HasValue)
				{
					BabelTowerDeTerm valueOrDefault = val.GetValueOrDefault();
					list.Add(valueOrDefault.Id);
				}
				else
				{
					list.Add(0);
				}
			}
		}
		return list;
	}

	private MutexGroupItem CreateMutexGroupItem()
	{
		MutexGroupItem mutexGroupItem = new MutexGroupItem();
		mutexGroupItem.SetParentItem(this);
		mutexGroupItem.OnBuffClick = OnBuffItemClick;
		return mutexGroupItem;
	}

	private void OnBuffItemClick(int deTermId, UUIExtendToggle? toggle)
	{
		if (deTermId > 0)
		{
			IBabelTowerSelectInfo selectInfoByDeTerm = GetSelectInfoByDeTerm(deTermId);
			if (selectInfoByDeTerm != null && selectInfoByDeTerm.State != EBabelTowerDeTermState.Lock)
			{
				FindMutexGroupItemByDeTermId(deTermId)?.HandleToggle(deTermId, toggle);
			}
		}
	}

	private void OnClickLookBtn()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int levelId = LevelId;
		if (levelId > 0)
		{
			Nullable config = ConfigBabelTowerLevelById.GetConfig(levelId, true);
			if (config.HasValue)
			{
				BabelTowerLevel valueOrDefault = config.GetValueOrDefault();
				InstanceDungeonEntranceModel.Instance.SelectInstanceId = valueOrDefault.InstId;
				InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam param = new InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam
				{
					InstanceId = valueOrDefault.InstId,
					InfoType = null
				};
				UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, param);
			}
		}
	}

	private void OnClickQuickSelectBtn()
	{
		OnQuickSelectClick?.Invoke();
	}

	private void OnClickDelBtn()
	{
		OnClearClick?.Invoke();
	}

	private void OnClickConfirmBtn(int data)
	{
		OnConfirmClick?.Invoke();
	}

	public IBabelTowerSelectInfo? GetSelectInfoByDeTerm(int deTermId)
	{
		return BabelTowerModel.Instance.GetDeTermSelectInfo(deTermId);
	}

	public void NotifyDeTermToggle(int deTermId)
	{
		OnDeTermToggle?.Invoke(deTermId);
	}

	public void ClearAllSelect()
	{
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in BabelTowerModel.Instance.DeTermSelectInfo)
		{
			int key = item.Key;
			IBabelTowerSelectInfo value = item.Value;
			if (key != 0 && value.State == EBabelTowerDeTermState.Select)
			{
				value.State = EBabelTowerDeTermState.Normal;
			}
		}
		RefreshBuffList();
		RefreshStarNum();
	}

	public void ApplyQuickSelectDeTerms(List<int> buffGroup)
	{
		Dictionary<int, IBabelTowerSelectInfo> deTermSelectInfo = BabelTowerModel.Instance.DeTermSelectInfo;
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in deTermSelectInfo)
		{
			int key = item.Key;
			IBabelTowerSelectInfo value = item.Value;
			if (key != 0 && value.State == EBabelTowerDeTermState.Select)
			{
				value.State = EBabelTowerDeTermState.Normal;
			}
		}
		foreach (int item2 in buffGroup)
		{
			IBabelTowerSelectInfo valueOrDefault = deTermSelectInfo.GetValueOrDefault(item2);
			if (valueOrDefault != null)
			{
				if (valueOrDefault.State != EBabelTowerDeTermState.StaticSelect)
				{
					valueOrDefault.State = EBabelTowerDeTermState.Select;
				}
			}
			else if (ConfigBabelTowerDeTermById.GetConfig(item2, true).HasValue)
			{
				BabelTowerSelectInfo value2 = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.Select,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				deTermSelectInfo[item2] = value2;
			}
		}
		RefreshBuffList();
		RefreshStarNum();
	}
}
