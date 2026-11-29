using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckDetail;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.ChallengeDetail;

public class PhantomArenaChallengeDetailTabViewNew : PhantomArenaChildViewBase
{
	private static class EComponents
	{
		public const int RoleItem = 0;

		public const int MyDeckItem = 1;

		public const int GymTitleText = 2;

		public const int NpcTexture = 3;

		public const int NpcNameText = 4;

		public const int NpcLevelNameText = 5;

		public const int NpcLevelText = 6;

		public const int NpcDeckItem = 7;

		public const int ConditionText = 8;

		public const int RewardScrollView = 9;

		public const int RewardItem = 10;

		public const int ConfirmBtn = 11;

		public const int RewardTitleText = 12;

		public const int BtnRecommend = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaChallengeDetailTabViewNew _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<PhantomBattleReChallengeResponse?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaChallengeDetailTabViewNew phantomArenaChallengeDetailTabViewNew = _003C_003E4__this;
			try
			{
				Awaiter<PhantomBattleReChallengeResponse> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d2;
					}
					phantomArenaChallengeDetailTabViewNew.RoleItem = new PhantomArenaRoleOverviewItem();
					phantomArenaChallengeDetailTabViewNew.MyDeckItem = new PhantomArenaChallengeDetailDeckItem();
					phantomArenaChallengeDetailTabViewNew.NpcDeckItem = new PhantomArenaChallengeDetailDeckItem();
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						phantomArenaChallengeDetailTabViewNew.RoleItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaChallengeDetailTabViewNew.GetItem(0)).GetOwner()),
						phantomArenaChallengeDetailTabViewNew.MyDeckItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaChallengeDetailTabViewNew.GetItem(1)).GetOwner()),
						phantomArenaChallengeDetailTabViewNew.NpcDeckItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaChallengeDetailTabViewNew.GetItem(7)).GetOwner())
					});
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				phantomArenaChallengeDetailTabViewNew.RoleItem.OnRoleOverviewItemClick = phantomArenaChallengeDetailTabViewNew.OnRoleItemClick;
				phantomArenaChallengeDetailTabViewNew.MyDeckItem.OnButtonClick = phantomArenaChallengeDetailTabViewNew.OnMyDeckItemClick;
				phantomArenaChallengeDetailTabViewNew.NpcDeckItem.OnButtonClick = phantomArenaChallengeDetailTabViewNew.OnNpcDeckItemClick;
				int challengeId = phantomArenaChallengeDetailTabViewNew.ViewModel.GetChallengeId();
				PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
				if (phantomBattleChallenge.IsReChallenge)
				{
					val = PhantomArenaController.Instance.ReChallengeRequestAsync(phantomArenaChallengeDetailTabViewNew.ViewModel.GetChallengeId()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PhantomBattleReChallengeResponse>, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_01d2;
				}
				int npcGroupId = phantomBattleChallenge.NpcGroupId;
				IReadOnlyList<PhantomBattleNPC> phantomBattleNpcList = PhantomArenaConfig.Instance.GetPhantomBattleNpcList(npcGroupId);
				Nullable val4 = ((phantomBattleNpcList.Count > 0) ? new Nullable(phantomBattleNpcList[0]) : ((Nullable)null));
				if (val4.HasValue)
				{
					IPhantomArenaChallengeDetailTabViewModel viewModel = phantomArenaChallengeDetailTabViewNew.ViewModel;
					PhantomBattleNPC value = val4.Value;
					viewModel.NpcId = value.Id;
					value = val4.Value;
					int[] array = value.CardGroupId();
					phantomArenaChallengeDetailTabViewNew.ViewModel.NpcDeckConfigId = ((array != null && array.Length != 0) ? array[0] : 0);
				}
				goto end_IL_000e;
				IL_01d2:
				PhantomBattleReChallengeResponse result = val.GetResult();
				if (result != null)
				{
					phantomArenaChallengeDetailTabViewNew.ViewModel.NpcId = result.PhantomBattleNPCId;
					phantomArenaChallengeDetailTabViewNew.ViewModel.NpcDeckConfigId = result.CardGroupId;
				}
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

	private IPhantomArenaRoleOverviewItemData RoleItemData;

	private PhantomArenaRoleOverviewItem RoleItem;

	private DeckInfo MyDeckItemData;

	private PhantomArenaChallengeDetailDeckItem MyDeckItem;

	private DeckInfo NpcDeckItemData;

	private PhantomArenaChallengeDetailDeckItem NpcDeckItem;

	private DeckInfo RecommendDeckInfo;

	protected GenericScrollViewNew<CommonItemSmallItemGrid, TItem> RewardLayout;

	private bool IsRequesting;

	public new IPhantomArenaChallengeDetailTabViewModel ViewModel
	{
		get
		{
			return base.ViewModel as IPhantomArenaChallengeDetailTabViewModel;
		}
		set
		{
			base.ViewModel = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIScrollViewWithScrollbarComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIText)),
			(13, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(11, new Action(OnConfirmBtnClick)),
			(13, new Action(OnRecommendBtnClick))
		};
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
		base.OnStart();
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(9);
		Func<CommonItemSmallItemGrid> gridProxyCreateFunction = CreateRewardItem;
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		RewardLayout = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeShow()
	{
		ViewModel.SetViewTitle("PhantomArenaEntranceLevelTabView_Name");
		ViewModel.SetViewHelpBtnActive(obj: false);
		ViewModel.SetViewIcon("SP_IconSoundRemnantArena4");
		if (ViewModel.SelectedCardRoleId == 0)
		{
			ViewModel.TextureCardRoleId = ViewModel.SelectedCardRoleId;
			ViewModel.HideRoleTexture(obj: true);
		}
		else if (ViewModel.RoleTextureActive)
		{
			if (ViewModel.TextureCardRoleId != ViewModel.SelectedCardRoleId)
			{
				ViewModel.ChangeRoleTexture(ViewModel.SelectedCardRoleId, arg2: true);
			}
		}
		else
		{
			ViewModel.ShowRoleTexture(obj: true);
			ViewModel.RefreshRoleTexture();
		}
		CheckAndPlayRoleSelectAnim();
		CheckAndPlayDeckSelectAnim();
		RefreshView();
	}

	public void RefreshView()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		int challengeId = ViewModel.GetChallengeId();
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), phantomBattleChallenge.ChallengeName);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), phantomBattleChallenge.NpcName);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), phantomBattleChallenge.NpcTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), phantomBattleChallenge.PassConditionDesc);
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText($"Lv.{phantomBattleChallenge.NpcLevel}", true);
		}
		SetTextureByPath(phantomBattleChallenge.NpcChallengeIcon, GetTexture(3));
		RoleItemData = new PhantomArenaRoleOverviewItemData
		{
			CardRoleId = ViewModel.SelectedCardRoleId
		};
		RoleItem.Refresh(RoleItemData);
		MyDeckItemData = ViewModel.GetUsedDeck();
		if (MyDeckItemData != null)
		{
			MyDeckItem.Refresh(MyDeckItemData, isSelected: false, 0);
		}
		else
		{
			MyDeckItem.Refresh(null, isSelected: false, 0);
		}
		NpcDeckItemData = PhantomArenaModel.Instance.CreateDeckInfoFromDeckConfigId(ViewModel.NpcDeckConfigId);
		if (NpcDeckItemData != null)
		{
			NpcDeckItem.Refresh(NpcDeckItemData, isSelected: false, 0);
		}
		else
		{
			NpcDeckItem.Refresh(null, isSelected: false, 0);
		}
		int recommendCardGroupId = phantomBattleChallenge.RecommendCardGroupId;
		if (!FunctionModel.Instance.IsOpen(EFunctionType.PermanentPhantomArenaRecommend) || recommendCardGroupId == 0)
		{
			UUIButtonComponent? button = GetButton(13);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(13);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			}
			RecommendDeckInfo = PhantomArenaModel.Instance.CreateDeckInfoFromDeckConfigId(recommendCardGroupId);
		}
		bool flag = PhantomArenaModel.Instance.GetChallengeStateById(challengeId) == EChallengeState.Finish;
		string textStringId = (flag ? "PhantomBattle_1087" : "PhantomBattle_1088");
		LguiUtil.Instance.SetLocalTextNew(GetText(12), textStringId);
		List<TItem> list = null;
		if (!flag)
		{
			list = RewardConfig.Instance.GetDropPackagePreviewItemList(phantomBattleChallenge.FirstPassDropId);
		}
		else
		{
			list = new List<TItem>();
			if (phantomBattleChallenge.PassDropId() != null)
			{
				foreach (KeyValuePair<int, int> item2 in phantomBattleChallenge.PassDropId())
				{
					int key = item2.Key;
					int value = item2.Value;
					InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(key, 0);
					TItem item = new TItem(itemData, value);
					list.Add(item);
				}
			}
		}
		RewardLayout.RefreshByData(list);
	}

	private void CheckAndPlayRoleSelectAnim()
	{
		if (ViewModel.RoleSelectedConfirmFlag)
		{
			RoleItem?.PlaySelectAnim();
			ViewModel.RoleSelectedConfirmFlag = false;
		}
	}

	private void CheckAndPlayDeckSelectAnim()
	{
		if (ViewModel.DeckSelectedConfirmFlag)
		{
			MyDeckItem?.PlaySelectAnim();
			ViewModel.DeckSelectedConfirmFlag = false;
		}
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnConfirmBtnClick()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (IsRequesting)
		{
			return;
		}
		DeckInfo usedDeck = ViewModel.GetUsedDeck();
		int selectedCardRoleId = ViewModel.SelectedCardRoleId;
		if (selectedCardRoleId <= 0 || usedDeck == null || !usedDeck.CanDeckBeUsed())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattleGym_Not_Ready");
			return;
		}
		int challengeId = ViewModel.GetChallengeId();
		int deckServerId = usedDeck.GetDeckServerId();
		IsRequesting = true;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(PhantomArenaBattleController.RequestEnterPhantomArenaBattleAsync(challengeId, selectedCardRoleId, deckServerId), (Action)(() =>
		{
			IsRequesting = false;
		})));
	}

	private void OnRoleItemClick()
	{
		OpenChildView(EPhantomArenaChildViewName.PhantomArenaRoleSelectTabView);
	}

	private void OnMyDeckItemClick()
	{
		ViewModel.SelectedDeckIndex = ((ViewModel.UsedDeckIndex >= 0) ? ViewModel.UsedDeckIndex : 0);
		OpenChildView(EPhantomArenaChildViewName.PhantomArenaDeckOverviewTabView);
	}

	private void OnNpcDeckItemClick()
	{
		DeckInfo npcDeckItemData = NpcDeckItemData;
		if (npcDeckItemData != null)
		{
			PhantomArenaDeckDetailViewData param = new PhantomArenaDeckDetailViewData
			{
				DeckInfo = npcDeckItemData,
				ShowLocked = false,
				ActivityId = ActivityId
			};
			EUiViewName name = (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId) ? EUiViewName.PhantomArenaDeckDetailViewNew : EUiViewName.PhantomArenaDeckDetailView);
			UiManager.Instance.OpenView(name, param);
		}
	}

	private void OnRecommendBtnClick()
	{
		DeckInfo recommendDeckInfo = RecommendDeckInfo;
		if (recommendDeckInfo != null)
		{
			PhantomArenaDeckDetailViewData param = new PhantomArenaDeckDetailViewData
			{
				DeckInfo = recommendDeckInfo,
				ShowLocked = true,
				ActivityId = ActivityId,
				IsRecommend = true,
				SaveRecommendDeckCallback = OpenDeckOverviewTabView
			};
			EUiViewName name = (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId) ? EUiViewName.PhantomArenaDeckDetailViewNew : EUiViewName.PhantomArenaDeckDetailView);
			UiManager.Instance.OpenView(name, param);
		}
	}

	private void OpenDeckOverviewTabView(DeckInfo deckInfo)
	{
		ViewModel.SelectedDeckIndex = ((ViewModel.UsedDeckIndex >= 0) ? ViewModel.UsedDeckIndex : 0);
		ViewModel.RecommendDeck = deckInfo;
		OpenChildView(EPhantomArenaChildViewName.PhantomArenaDeckOverviewTabView);
	}
}
