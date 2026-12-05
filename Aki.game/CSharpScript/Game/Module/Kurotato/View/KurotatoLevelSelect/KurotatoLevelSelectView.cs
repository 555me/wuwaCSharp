using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.Components;
using CSharpScript.Game.Module.Kurotato.View.Settlement;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;

public class KurotatoLevelSelectView(UiViewInfo info) : UiTickViewBase(info)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoLevelSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoLevelSelectView kurotatoLevelSelectView = _003C_003E4__this;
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
						goto IL_0281;
					}
					kurotatoLevelSelectView.LevelSelectViewData = kurotatoLevelSelectView.OpenParam as KurotatoLevelSelectViewData;
					if (kurotatoLevelSelectView.LevelSelectViewData.LevelId != 0)
					{
						Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(kurotatoLevelSelectView.LevelSelectViewData.LevelId);
						KurotatoLevelSelectViewData? levelSelectViewData = kurotatoLevelSelectView.LevelSelectViewData;
						KurotatoLevel value = levelConfig.Value;
						levelSelectViewData.LevelMode = (EKurotatoLevelMode)value.LevelGroup;
					}
					kurotatoLevelSelectView.ActivityData = KurotatoActivityController.Instance.GetActivityData();
					kurotatoLevelSelectView.CaptionItem = new PopupCaptionItem(kurotatoLevelSelectView.GetItem(0));
					kurotatoLevelSelectView.CaptionItem.SetCloseCallBack(kurotatoLevelSelectView.OnCloseBtnClick);
					kurotatoLevelSelectView.CaptionItem.SetHelpBtnActive(state: true);
					kurotatoLevelSelectView.CaptionItem.SetHelpCallBack(kurotatoLevelSelectView.OnHelpBtnClick);
					val2 = kurotatoLevelSelectView.CaptionItem.CreateCaptionStateItem(kurotatoLevelSelectView.OnClickArchiveBtn);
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
				kurotatoLevelSelectView.LevelMultiTemplateScrollView = new MultiTemplateScrollView(kurotatoLevelSelectView.GetMultiTemplateScrollViewComponent(1));
				kurotatoLevelSelectView.RewardScroll = new GenericScrollViewNew<KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>(kurotatoLevelSelectView.GetScrollViewWithScrollbar(13), kurotatoLevelSelectView.CreateRewardItem);
				kurotatoLevelSelectView.TargetScroll = new GenericScrollViewNew<KurotatoLevelTargetItem, KurotatoLevelTargetItemData>(kurotatoLevelSelectView.GetScrollViewWithScrollbar(11), kurotatoLevelSelectView.CreateTargetItem);
				List<UniTask> list = new List<UniTask>();
				kurotatoLevelSelectView.UnlockRolePanel = new KurotatoLevelUnlockRolePanel();
				kurotatoLevelSelectView.UnlockRolePanel.OnRoleBtnClick = kurotatoLevelSelectView.OnUnlockRoleBtnClick;
				list.Add(kurotatoLevelSelectView.UnlockRolePanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoLevelSelectView.GetItem(12)).GetOwner()));
				kurotatoLevelSelectView.GotoBtn = new ButtonItem(kurotatoLevelSelectView.GetItem(15));
				kurotatoLevelSelectView.GotoBtn.SetFunction(kurotatoLevelSelectView.OnGotoBtnClick);
				kurotatoLevelSelectView.EndlessHistoryPanel = new KurotatoEndlessHistoryPanel();
				list.Add(kurotatoLevelSelectView.EndlessHistoryPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoLevelSelectView.GetItem(23)).GetOwner()));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0281;
				IL_0281:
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

	private KurotatoLevelSelectViewData? LevelSelectViewData;

	private KurotatoActivityData ActivityData;

	private List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private int SelectedIndex = 1;

	private KurotatoLevelData SelectedLevelData;

	private PopupCaptionItem? CaptionItem;

	private MultiTemplateScrollView? LevelMultiTemplateScrollView;

	private GenericScrollViewNew<KurotatoLevelTargetItem, KurotatoLevelTargetItemData>? TargetScroll;

	private GenericScrollViewNew<KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>? RewardScroll;

	private KurotatoLevelUnlockRolePanel? UnlockRolePanel;

	private KurotatoEndlessHistoryPanel? EndlessHistoryPanel;

	private ButtonItem? GotoBtn;

	protected override void OnRegisterComponent()
	{
		int num = 27;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUITexture));
		num2++;
		span[num2] = (26, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnMonsterHandbookBtnClick));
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

	protected override void OnBeforeShow()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		RefreshRecordInfo();
		InitScrollViewData();
		SelectedIndex = GetSelectedLevelIndex();
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = SelectedIndex;
		multiTemplateScrollViewRefreshContext.GridAnimName = "Start";
		multiTemplateScrollViewRefreshContext.PlayGridAnim = true;
		LevelMultiTemplateScrollView.RefreshByData(multiTemplateScrollViewRefreshContext);
		if (LevelMultiTemplateScrollView.GetProxyByGridIndex(SelectedIndex) is KurotatoLevelItem kurotatoLevelItem)
		{
			OnItemClick(kurotatoLevelItem.Id, SelectedIndex);
		}
		RefreshArchiveItem();
		Nullable levelGroupConfig = KurotatoConfig.Instance.GetLevelGroupConfig((int)LevelSelectViewData.LevelMode);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(22);
		KurotatoLevelGroup value = levelGroupConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
	}

	protected override void OnTick(float delta)
	{
		RefreshLockText();
	}

	private void RefreshRecordInfo()
	{
		bool flag = LevelSelectViewData.LevelMode == EKurotatoLevelMode.Endless;
		UUIItem? item = GetItem(23);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}

	private void InitScrollViewData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		ScrollDataList = new List<IMultiTemplateGridData>();
		KurotatoLevelGroup value = KurotatoConfig.Instance.GetLevelGroupConfig((int)LevelSelectViewData.LevelMode).Value;
		foreach (int item in value.SecondGroupIter())
		{
			Nullable levelSecondGroupConfig = KurotatoConfig.Instance.GetLevelSecondGroupConfig(item);
			KurotatoLevelTitleItemData kurotatoLevelTitleItemData = new KurotatoLevelTitleItemData();
			KurotatoLevelSecondGroup value2 = levelSecondGroupConfig.Value;
			kurotatoLevelTitleItemData.TextId = value2.Name;
			value2 = levelSecondGroupConfig.Value;
			kurotatoLevelTitleItemData.BgPath = value2.TitleBg;
			KurotatoLevelTitleItemData data = kurotatoLevelTitleItemData;
			KurotatoLevelTitleItemTemplateData kurotatoLevelTitleItemTemplateData = new KurotatoLevelTitleItemTemplateData();
			kurotatoLevelTitleItemTemplateData.Data = data;
			ScrollDataList.Add(kurotatoLevelTitleItemTemplateData);
			foreach (KurotatoLevel item2 in KurotatoConfig.Instance.GetLevelListBySecondGroup(item))
			{
				KurotatoLevel current2 = item2;
				KurotatoLevelItemTemplateData kurotatoLevelItemTemplateData = new KurotatoLevelItemTemplateData();
				kurotatoLevelItemTemplateData.Data = current2.Id;
				kurotatoLevelItemTemplateData.OnClickCb = OnItemClick;
				kurotatoLevelItemTemplateData.IsSelected = IsSelected;
				ScrollDataList.Add(kurotatoLevelItemTemplateData);
			}
		}
	}

	private int GetSelectedLevelIndex()
	{
		for (int i = 0; i < ScrollDataList.Count; i++)
		{
			if (ScrollDataList[i] is KurotatoLevelItemTemplateData kurotatoLevelItemTemplateData && kurotatoLevelItemTemplateData.Data == LevelSelectViewData.LevelId)
			{
				return i;
			}
		}
		return 1;
	}

	private void RefreshView()
	{
		RefreshLevelBasicInfo();
		RefreshTargetList();
		RefreshRewardPanel();
		RefreshUnlockRolePanel();
		RefreshLimitRolePanel();
		RefreshEndlessInfo();
		RefreshBottomInfo();
	}

	private void RefreshLevelBasicInfo()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(SelectedLevelData.Id);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(SelectedLevelData.Number, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), SelectedLevelData.Name);
		KurotatoLevel value = levelConfig.Value;
		SetTextureByPath(value.Picture, GetTexture(6));
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(10);
		value = levelConfig.Value;
		string detailDesc = value.DetailDesc;
		value = levelConfig.Value;
		instance.SetLocalTextNew(text2, detailDesc, new _003C_003Ez__ReadOnlySingleElementList<object>(value.DetailDescParamsIter()));
	}

	private void RefreshTargetList()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(SelectedLevelData.Id);
		List<KurotatoLevelTargetItemData> list = new List<KurotatoLevelTargetItemData>();
		KurotatoLevel value = levelConfig.Value;
		foreach (string item2 in value.TargetDescIter())
		{
			KurotatoLevelTargetItemData item = new KurotatoLevelTargetItemData
			{
				Text = item2,
				IsFinish = (SelectedLevelData.IsFinished && !SelectedLevelData.IsEndless),
				IsEndless = SelectedLevelData.IsEndless
			};
			list.Add(item);
		}
		TargetScroll?.RefreshByData(list, () =>
		{
			TargetScroll?.ScrollToTop(0);
		}, playGridAnim: true);
	}

	private void RefreshRewardPanel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		List<IKurotatoSmallItemGridData> sortedRewardList = GetSortedRewardList(KurotatoConfig.Instance.GetLevelConfig(SelectedLevelData.Id).Value);
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(sortedRewardList.Count > 0);
		}
		if (sortedRewardList.Count > 0)
		{
			RewardScroll?.RefreshByData(sortedRewardList, () =>
			{
				RewardScroll?.ScrollToLeft(0);
			}, playGridAnim: true);
		}
	}

	private List<IKurotatoSmallItemGridData> GetSortedRewardList(KurotatoLevel levelConfig)
	{
		List<IKurotatoSmallItemGridData> list = new List<IKurotatoSmallItemGridData>();
		list.AddRange(SortRewardByQuality(new List<int>(levelConfig.UnLockedWeaponsIter()), EKurotatoCardType.Weapon));
		list.AddRange(SortRewardByQuality(new List<int>(levelConfig.UnLockedItemsIter()), EKurotatoCardType.Item));
		return list;
	}

	private List<IKurotatoSmallItemGridData> SortRewardByQuality(List<int> ids, EKurotatoCardType cardType)
	{
		KurotatoConfig kurotatoConfig = KurotatoConfig.Instance;
		List<int> list = new List<int>(ids);
		list.Sort((int a, int b) =>
		{
			int num = GetQuality(a);
			int num2 = GetQuality(b);
			return (num != num2) ? (num2 - num) : (a - b);
		});
		List<IKurotatoSmallItemGridData> list2 = new List<IKurotatoSmallItemGridData>(list.Count);
		foreach (int item in list)
		{
			list2.Add(new KurotatoSmallItemGridData
			{
				Type = cardType,
				Id = item,
				IncId = 0,
				Count = 1,
				IsReceived = SelectedLevelData.IsFinished
			});
		}
		return list2;
		int GetQuality(int id)
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (cardType != EKurotatoCardType.Weapon)
			{
				Nullable itemConfigByItemId = kurotatoConfig.GetItemConfigByItemId(id);
				if (!itemConfigByItemId.HasValue)
				{
					return 0;
				}
				KurotatoItem valueOrDefault = itemConfigByItemId.GetValueOrDefault();
				return valueOrDefault.Quality;
			}
			Nullable weaponConfigByWeaponId = kurotatoConfig.GetWeaponConfigByWeaponId(id);
			if (!weaponConfigByWeaponId.HasValue)
			{
				return 0;
			}
			KurotatoWeapon valueOrDefault2 = weaponConfigByWeaponId.GetValueOrDefault();
			return valueOrDefault2.Quality;
		}
	}

	private void RefreshUnlockRolePanel()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		KurotatoLevel value = KurotatoConfig.Instance.GetLevelConfig(SelectedLevelData.Id).Value;
		List<int> list = new List<int>(value.UnlockCharactersIter());
		int? num = ((list.Count > 0) ? new int?(list[0]) : ((int?)null));
		UnlockRolePanel?.SetUiActive(num.HasValue && !SelectedLevelData.IsEndless);
		if (num.HasValue && num.Value != 0)
		{
			UnlockRolePanel?.Refresh(num.Value);
		}
	}

	private void RefreshLimitRolePanel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(SelectedLevelData.Id);
		KurotatoLevel value = levelConfig.Value;
		int limitRoleId = GetLimitRoleId(new List<int>(value.CharactersIter()));
		UUIItem? item = GetItem(24);
		if (item != null)
		{
			item.SetUIActive(limitRoleId != 0);
		}
		if (limitRoleId != 0)
		{
			KurotatoRoleData kurotatoRoleData = ActivityData.GetKurotatoRoleData(limitRoleId);
			RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(kurotatoRoleData.RealRoleSkinId).Value;
			SetTextureByPath(value2.RoleHeadIconLarge, GetTexture(25));
			LguiUtil.Instance.SetLocalTextNew(GetText(26), kurotatoRoleData.Name);
		}
	}

	private int GetLimitRoleId(IReadOnlyList<int> characters)
	{
		if (characters.Count == 0)
		{
			return 0;
		}
		if (characters.Count == 1)
		{
			return characters[0];
		}
		List<KurotatoRoleData> kurotatoRoleList = ActivityData.GetKurotatoRoleList();
		foreach (int character in characters)
		{
			foreach (KurotatoRoleData item in kurotatoRoleList)
			{
				if (item.Id == character)
				{
					return character;
				}
			}
		}
		return characters[0];
	}

	private void RefreshEndlessInfo()
	{
		if (SelectedLevelData.IsEndless)
		{
			EndlessHistoryPanel?.Refresh(SelectedLevelData);
		}
	}

	private void RefreshBottomInfo()
	{
		bool hasArchivedData = SelectedLevelData.HasArchivedData;
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(SelectedLevelData.IsUnLock);
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(!SelectedLevelData.IsUnLock);
		}
		UUIItem? item3 = GetItem(16);
		if (item3 != null)
		{
			item3.SetUIActive(hasArchivedData);
		}
		UUIItem? item4 = GetItem(18);
		if (item4 != null)
		{
			item4.SetUIActive(!hasArchivedData);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(17), SelectedLevelData.IsArchiveSpecialWave ? "Kurotato_Special_Boss_Prograss" : "Kurotato_Level_Select_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { SelectedLevelData.ArchiveWave, SelectedLevelData.TotalWave }));
		string textId = (hasArchivedData ? "Kurotato_Level_Select_Continue" : "Kurotato_Level_Select_Start");
		GotoBtn?.SetLocalTextNew(textId);
	}

	private void RefreshLockText()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedLevelData == null || SelectedLevelData.IsUnLock)
		{
			return;
		}
		if (!SelectedLevelData.IsReachUnlockTime())
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Kurotato_Level_Select_UnlockTip2", (string)null);
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(SelectedLevelData.UnlockTime, localTextNew);
			UUIText? text = GetText(20);
			if (text != null)
			{
				text.SetText(remainTimeText, true);
			}
		}
		else
		{
			Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(SelectedLevelData.PreId);
			TextConfig instance = TextConfig.Instance;
			KurotatoLevel value = levelConfig.Value;
			string multiTextByKey = instance.GetMultiTextByKey(value.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(20), "Kurotato_Level_Select_UnlockTip", new _003C_003Ez__ReadOnlySingleElementList<object>(multiTextByKey));
		}
	}

	private void OnItemClick(int id, int index)
	{
		LevelSelectViewData.LevelId = id;
		SelectedLevelData = ActivityData.GetKurotatoLevelData(id);
		LevelMultiTemplateScrollView.RefreshProxyDirectly(SelectedIndex);
		SelectedIndex = index;
		LevelMultiTemplateScrollView.RefreshProxyDirectly(index);
		RefreshView();
		RefreshArchiveItem();
		PlayOrReplaySequence("Switch");
	}

	private bool IsSelected(int id)
	{
		return LevelSelectViewData.LevelId == id;
	}

	private void OnRewardToggleClickCallback(IKurotatoSmallItemGridData cardData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		List<IKurotatoSmallItemGridData> sortedRewardList = GetSortedRewardList(KurotatoConfig.Instance.GetLevelConfig(LevelSelectViewData.LevelId).Value);
		List<KurotatoCardTip> list = new List<KurotatoCardTip>(sortedRewardList.Count);
		foreach (IKurotatoSmallItemGridData item in sortedRewardList)
		{
			list.Add(new KurotatoCardTip
			{
				CardType = item.Type,
				SelectId = item.Id,
				IsConfigId = true
			});
		}
		UiManager.Instance.OpenView(EUiViewName.KurotatoPopupWeaponDetailView, new KurotatoPopupItemDetailOpenParam
		{
			Index = sortedRewardList.FindIndex((IKurotatoSmallItemGridData entry) => entry.Type == cardData.Type && entry.Id == cardData.Id),
			CardData = list,
			IsOutSide = true
		});
	}

	private KurotatoWeaponSmallItemGrid CreateRewardItem()
	{
		KurotatoWeaponSmallItemGrid item = new KurotatoWeaponSmallItemGrid();
		item.BindCallback((IKurotatoSmallItemGridData data, EToggleState state, int gridIndex) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				item.SetSelected(bSelected: false);
				OnRewardToggleClickCallback(data);
			}
		});
		return item;
	}

	private KurotatoLevelTargetItem CreateTargetItem()
	{
		return new KurotatoLevelTargetItem();
	}

	private void OnUnlockRoleBtnClick(int roleId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		KurotatoLevel value = KurotatoConfig.Instance.GetLevelConfig(SelectedLevelData.Id).Value;
		List<int> list = new List<int>(value.UnlockCharactersIter());
		int index = list.IndexOf(roleId);
		KurotatoPopupUnlockRoleOpenParam param = new KurotatoPopupUnlockRoleOpenParam
		{
			RoleIds = list,
			Index = index
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoPopupUnlockRoleView, param);
	}

	private void OnMonsterHandbookBtnClick()
	{
		KurotatoEnemyDetailBookMainViewOpenParam param = new KurotatoEnemyDetailBookMainViewOpenParam
		{
			TargetLevel = SelectedLevelData.Id,
			TargetWave = 0
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoEnemyDetailBookMainView, param);
	}

	private void OnClickArchiveBtn()
	{
		HelpController.Instance.OpenHelpById(630);
	}

	private void RefreshArchiveItem()
	{
		bool flag = SelectedLevelData?.HasArchivedData ?? false;
		CaptionItem?.SetCaptionStateActive(active: true);
		CaptionItem?.SetCaptionStateTip(flag ? "Kurotato_Has_Archive" : "Kurotato_Can_Archive");
		CaptionItem?.SetCaptionChangeColor(flag);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnHelpBtnClick()
	{
		int helpGroupId = ((LevelSelectViewData.LevelMode == EKurotatoLevelMode.Endless) ? 614 : 573);
		HelpController.Instance.OpenHelpById(helpGroupId);
	}

	private void OnGotoBtnClick(int data)
	{
		if (SelectedLevelData.ArchiveWave != -1)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KurotatoArchiveConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(KurotatoController.Instance.RequestKurotatoLevelRecordDelete(LevelSelectViewData.LevelId), (Action<bool>)((bool isSuccess) =>
				{
					if (isSuccess)
					{
						UiManager.Instance.OpenView(EUiViewName.KurotatoRoleSelectView, LevelSelectViewData);
					}
				})));
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				KurotatoController.Instance.RequestEnterInst(LevelSelectViewData.LevelId, 0, isContinue: true);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.KurotatoRoleSelectView, LevelSelectViewData);
		}
	}
}
