using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerRankView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private static class EChildType
	{
		public const int UiItemCaption = 0;

		public const int TxtTopTitle = 1;

		public const int TxtUpdateTime = 2;

		public const int PnlRoleLayout = 3;

		public const int UiItemRoleAvatar = 4;

		public const int ListLoopScroll = 5;

		public const int UiItemRankItem = 6;

		public const int PnlBottomInfo = 7;

		public const int PnlEmpty = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerRankView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected Obj, but got Unknown
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerRankView CS_0024_003C_003E8__locals21 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals21.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals21.GetItem(0));
					CS_0024_003C_003E8__locals21.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals21.CloseMe();
					});
					RoleTowerModel.Instance.AddHomeBtnLeaveDungeonCallback(CS_0024_003C_003E8__locals21.UiBehaviourHomeBtn);
					CS_0024_003C_003E8__locals21.AvatarLayout = new GenericLayout<RoleTowerRankAvatarItem, RoleTowerRankAvatarData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals21.GetVerticalLayout(3), CS_0024_003C_003E8__locals21.CreateAvatarItem);
					CS_0024_003C_003E8__locals21.FriendScroll = new LoopScrollView<RoleTowerRankItem, RoleTowerRankData>(CS_0024_003C_003E8__locals21.GetLoopScrollViewComponent(5), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(6)).GetOwner(), CS_0024_003C_003E8__locals21.CreateRankItem);
					CS_0024_003C_003E8__locals21.BottomPanel = new RoleTowerRankBottomPanel
					{
						OnClickRewardPreviewCallback = CS_0024_003C_003E8__locals21.OnClickRewardPreview,
						OnClickRecordDetailCallback = CS_0024_003C_003E8__locals21.OnClickRecordDetail,
						NewRecordTagFilter = CS_0024_003C_003E8__locals21.NewRecordTagLevelSet.Contains
					};
					UniTask val = CS_0024_003C_003E8__locals21.BottomPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
				UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals21.GetLoopScrollViewComponent(5);
				AActor obj = ((loopScrollViewComponent != null) ? ((UActorComponent)loopScrollViewComponent).GetOwner() : null);
				TArray<UActorComponent> val3 = ((obj != null) ? obj.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
				if (val3 != null)
				{
					for (int num2 = 0; num2 < val3.Num(); num2++)
					{
						UActorComponent val4 = val3.Get(num2);
						UUIInturnAnimController val5 = (UUIInturnAnimController)(object)((val4 is UUIInturnAnimController) ? val4 : null);
						string text = ((val5 != null) ? ((UnrealUObject)val5).GetName() : null) ?? string.Empty;
						if (text.EndsWith("_1"))
						{
							CS_0024_003C_003E8__locals21.SwitchAnim = val5;
						}
						else if (text.EndsWith("_0"))
						{
							CS_0024_003C_003E8__locals21.EnterAnim = val5;
						}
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

	private PopupCaptionItem? Caption;

	private GenericLayout<RoleTowerRankAvatarItem, RoleTowerRankAvatarData>? AvatarLayout;

	private LoopScrollView<RoleTowerRankItem, RoleTowerRankData>? FriendScroll;

	private RoleTowerRankBottomPanel? BottomPanel;

	private readonly List<RoleTowerRankAvatarData> AvatarList = new List<RoleTowerRankAvatarData>();

	private int CurLevelId;

	private readonly HashSet<int> NewRecordTagLevelSet = new HashSet<int>();

	private long RequestedRefreshTime;

	private UUIInturnAnimController? EnterAnim;

	private UUIInturnAnimController? SwitchAnim;

	private bool RankInited;

	private long LastRefreshRemainSec = -1L;

	private new RoleTowerRankViewParams? OpenParam => base.OpenParam as RoleTowerRankViewParams;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUILoopScrollViewComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleTowerRankUpdate, (Action)OnRankUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerRankUpdate, (Action)OnRankUpdate);
	}

	protected override void OnBeforeShow()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		NewRecordTagLevelSet.Clear();
		BuildAvatarTabs();
		int wantLevelId = OpenParam?.LevelId ?? 0;
		if (AvatarList.Count > 0 && !AvatarList.Exists((RoleTowerRankAvatarData d) => d.LevelId == wantLevelId))
		{
			wantLevelId = AvatarList[0].LevelId;
		}
		foreach (RoleTowerRankAvatarData avatar in AvatarList)
		{
			avatar.IsSelected = avatar.LevelId == wantLevelId;
		}
		AvatarLayout?.RefreshByData(AvatarList);
		SelectLevel(wantLevelId);
		UniTaskExtensions.Forget(RoleTowerController.Instance.RankRequest(RoleTowerModel.Instance.ActivityId));
	}

	private void BuildAvatarTabs()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		AvatarList.Clear();
		List<RoleTowerLevel> list = new List<RoleTowerLevel>(RoleTowerModel.Instance.GetRankLevelCfgList());
		list.Sort((RoleTowerLevel a, RoleTowerLevel b) => (a.SortId == b.SortId) ? b.Id.CompareTo(a.Id) : b.SortId.CompareTo(a.SortId));
		foreach (RoleTowerLevel item in list)
		{
			RoleTowerLevel current = item;
			AvatarList.Add(new RoleTowerRankAvatarData
			{
				LevelId = current.Id,
				MainRoleId = current.MainRoleId
			});
		}
	}

	private RoleTowerRankAvatarItem CreateAvatarItem()
	{
		RoleTowerRankAvatarItem roleTowerRankAvatarItem = new RoleTowerRankAvatarItem();
		roleTowerRankAvatarItem.SetClickCallback(SelectLevel);
		return roleTowerRankAvatarItem;
	}

	private void SelectLevel(int levelId)
	{
		if (levelId <= 0)
		{
			return;
		}
		CurLevelId = levelId;
		ReadNewRecord(levelId);
		List<RoleTowerRankAvatarItem> list = AvatarLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				RoleTowerRankAvatarData roleTowerRankAvatarData = ((i < AvatarList.Count) ? AvatarList[i] : null);
				list[i].RefreshSelected(roleTowerRankAvatarData != null && roleTowerRankAvatarData.LevelId == levelId);
			}
		}
		RefreshTopTitle(levelId);
		BottomPanel?.Refresh(levelId);
		if (RankInited)
		{
			OnRankUpdate();
		}
	}

	private void ReadNewRecord(int levelId)
	{
		ActivityRoleTowerData data = ActivityRoleTowerController.Instance.Data;
		if (data != null && data.HasNewRecordRedDot(levelId))
		{
			NewRecordTagLevelSet.Add(levelId);
			data.MarkNewRecordRead(levelId);
		}
	}

	private void RefreshTopTitle(int levelId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		Nullable levelCfg = RoleTowerModel.Instance.GetLevelCfg(levelId);
		if (text != null && levelCfg.HasValue)
		{
			RoleConfig instance = RoleConfig.Instance;
			RoleTowerLevel value = levelCfg.Value;
			Nullable roleConfig = instance.GetRoleConfig(value.MainRoleId);
			if (roleConfig.HasValue)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				RoleInfo value2 = roleConfig.Value;
				instance2.SetLocalTextNew(text, value2.Name);
			}
		}
	}

	private RoleTowerRankItem CreateRankItem()
	{
		return new RoleTowerRankItem
		{
			RowMode = ERoleTowerRankRowMode.Friend,
			NewRecordTagFilter = () => NewRecordTagLevelSet.Contains(CurLevelId)
		};
	}

	private void OnRankUpdate()
	{
		ReadNewRecord(CurLevelId);
		RefreshFriendRank();
		BottomPanel?.Refresh(CurLevelId);
		RefreshCountDown();
		for (int i = 0; i < AvatarList.Count; i++)
		{
			AvatarList[i].IsSelected = AvatarList[i].LevelId == CurLevelId;
		}
		AvatarLayout?.RefreshByData(AvatarList);
		if (!RankInited)
		{
			RankInited = true;
			UUIInturnAnimController? enterAnim = EnterAnim;
			if (enterAnim != null)
			{
				enterAnim.Play("", -1, false);
			}
		}
		else
		{
			UUIInturnAnimController? switchAnim = SwitchAnim;
			if (switchAnim != null)
			{
				switchAnim.Play("", -1, false);
			}
		}
	}

	private void RefreshFriendRank()
	{
		IReadOnlyList<RoleTowerRankData> friendRankList = RoleTowerModel.Instance.GetFriendRankList(CurLevelId);
		bool flag = friendRankList.Count > 0;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		FriendScroll?.RefreshByData(friendRankList);
	}

	protected override void OnTick(float delta)
	{
		RefreshCountDown();
	}

	private void RefreshCountDown()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(2);
		if (text == null)
		{
			return;
		}
		long rankNextRefreshTime = RoleTowerModel.Instance.GetRankNextRefreshTime(CurLevelId);
		if (rankNextRefreshTime <= 0)
		{
			SetRefreshTimeText(text, 0L);
			return;
		}
		long num = rankNextRefreshTime - (long)TimeUtil.Instance.GetServerTimeStamp();
		if (num <= 0)
		{
			SetRefreshTimeText(text, 0L);
			if (CurLevelId > 0 && RequestedRefreshTime != rankNextRefreshTime)
			{
				RequestedRefreshTime = rankNextRefreshTime;
				UniTaskExtensions.Forget(RoleTowerController.Instance.RankRequest(RoleTowerModel.Instance.ActivityId));
			}
		}
		else
		{
			SetRefreshTimeText(text, num);
		}
	}

	private void SetRefreshTimeText(UUIText txt, long remainMs)
	{
		long num = ((remainMs > 0) ? ((remainMs + 999) / 1000) : 0);
		if (num != LastRefreshRemainSec)
		{
			LastRefreshRemainSec = num;
			string item = $"{num / 3600:D2}:{num / 60 % 60:D2}:{num % 60:D2}";
			LguiUtil.Instance.SetLocalTextNew(txt, "RoleTowerRankRefreshTime", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		}
	}

	private void OnClickRewardPreview()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelById = RoleTowerConfig.Instance.GetLevelById(CurLevelId);
		int num;
		RoleTowerLevel val;
		if (!levelById.HasValue)
		{
			num = 0;
		}
		else
		{
			val = levelById.GetValueOrDefault();
			num = val.RoleTowerRankRewardItemId;
		}
		int num2 = num;
		if (num2 > 0)
		{
			val = levelById.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(val.RoleTowerRankRewardItemDes, (string)null);
			if (!InfoDisplayController.Instance.OpenInfoDisplayByItem(num2, localTextNew))
			{
				ItemController.Instance.OpenItemTipsByItemId(num2);
			}
		}
	}

	private void OnClickRecordDetail(RoleTowerRankData data)
	{
		RoleTowerModel.Instance.OpenRecordView(CurLevelId);
	}
}
