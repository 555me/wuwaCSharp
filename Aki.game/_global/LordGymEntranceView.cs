using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymEntranceView : UiViewBase
{
	private class EChildCom
	{
		public const int TextEntranceName = 0;

		public const int BtnBack = 1;

		public const int ScrollLord = 2;

		public const int ScrollLordItem = 3;

		public const int PnlShopEntrance = 4;

		public const int TextLordName = 5;

		public const int TextLordLevel = 6;

		public const int TexBossBg = 7;

		public const int TexBossElement = 8;

		public const int TexBoss = 9;

		public const int BtnLord = 10;

		public const int PnlContent = 11;

		public const int PnlBuff = 12;

		public const int TextHelpTitle = 13;

		public const int TextRewardTitle = 14;

		public const int TextDesc = 15;

		public const int ScrollReward = 16;

		public const int ItemReward = 17;

		public const int BtnChallengeRecord = 18;

		public const int BtnBegin = 19;

		public const int ItemLock = 20;

		public const int TextLock = 21;

		public const int TextBegin = 22;

		public const int BtnShop = 23;

		public const int TxtRecord = 24;

		public const int PnlLevelTips = 25;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitScroll_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymEntranceView lordGymEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				}
				lordGymEntranceView.LordScroll = new GenericScrollViewNew<LordGymItem, int>(lordGymEntranceView.GetScrollViewWithScrollbar(2), lordGymEntranceView.CreateLordItem);
				lordGymEntranceView.RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(lordGymEntranceView.GetScrollViewWithScrollbar(16), lordGymEntranceView.CreateRewardItem);
				lordGymEntranceView.LordEntranceId = (int)lordGymEntranceView.OpenParam;
				int[] lordGymEntranceList = LordGymModel.Instance.GetLordGymEntranceList(lordGymEntranceView.LordEntranceId);
				if (lordGymEntranceList != null && lordGymEntranceList.Length != 0)
				{
					lordGymEntranceView.LordList = new List<int>(lordGymEntranceList);
					UniTask val2 = lordGymEntranceView.LordScroll.RefreshByDataAsync(lordGymEntranceView.LordList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitScroll_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0125;
				}
				Log.Instance.Error((ELogModule)109, (ELogAuthor)50, "获取领主道馆入口信息失败！", new ReadOnlySpan<(string, object)>(("领主道馆入口Id:", (object)lordGymEntranceView.LordEntranceId)));
				goto end_IL_000e;
				IL_0125:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymEntranceView lordGymEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = lordGymEntranceView.InitScroll();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	private int LordEntranceId;

	private List<int>? LordList;

	private int SelectLordId;

	private int HelpId;

	private bool RewardReceived;

	private int DefaultLord;

	private GenericScrollViewNew<LordGymItem, int>? LordScroll;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	public LordGymEntranceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIText)),
			(15, typeof(UUIText)),
			(16, typeof(UUIScrollViewWithScrollbarComponent)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIButtonComponent)),
			(21, typeof(UUIText)),
			(20, typeof(UUIItem)),
			(22, typeof(UUIText)),
			(23, typeof(UUIButtonComponent)),
			(24, typeof(UUIText)),
			(25, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickBtnClose)),
			(10, new Action(OnClickBtnLord)),
			(19, new Action(OnClickBtnBegin)),
			(18, new Action(OnClickRecord)),
			(23, new Action(OnClickShop))
		};
	}

	[AsyncStateMachine(typeof(_003CInitScroll_003Ed__11))]
	private UniTask InitScroll()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitScroll_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitScroll_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		if (!LordGymController.Instance.IsInEntranceEntity())
		{
			CloseMe();
		}
	}

	protected override void OnStart()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(LordList[0]);
		if (lordGymConfig.HasValue)
		{
			LordGym value = lordGymConfig.Value;
			int monsterId = value.MonsterList(0);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), LordGymConfig.Instance.GetLordGymEntranceName(LordEntranceId) ?? "");
			string monsterBigIcon = MonsterInfoConfig.Instance.GetMonsterBigIcon(monsterId);
			SetTextureByPath(monsterBigIcon, GetTexture(9));
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "SpecialRule");
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "FirstPassReward");
			SetDefaultSelect();
		}
	}

	private void SetDefaultSelect()
	{
		DefaultLord = LordList[0];
		foreach (int lord in LordList)
		{
			if (LordGymModel.Instance.GetLordGymIsUnLock(lord) && LordGymModel.Instance.GetLastGymFinish(lord) && lord >= DefaultLord)
			{
				DefaultLord = lord;
			}
		}
		GenericLayout<LordGymItem, int>? genericLayout = LordScroll?.GetGenericLayout();
		LordGymItem lordGymItem = genericLayout?.GetLayoutItemByKey(DefaultLord);
		genericLayout?.SelectGridProxy(lordGymItem.GridIndex);
		OnRefreshView(DefaultLord);
	}

	protected override void OnBeforeDestroy()
	{
		LordScroll = null;
		RewardScroll = null;
	}

	private LordGymItem CreateLordItem()
	{
		return new LordGymItem(OnRefreshView, CanChangeLoreToggleState);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickBtnClose()
	{
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void OnClickBtnLord()
	{
		if (HelpId > 0)
		{
			HelpController.Instance.OpenHelpById(HelpId);
		}
	}

	private void OnClickBtnBegin()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!LordGymController.Instance.IsInEntranceEntity())
		{
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(LordGymController.Instance.LordGymBeginRequest(SelectLordId), (Action<bool>)((bool isSuccess) =>
		{
			if (isSuccess)
			{
				CloseMe();
			}
		}));
	}

	private void OnClickRecord()
	{
		UiManager.Instance.OpenView(EUiViewName.LordGymChallengeRecordView, LordEntranceId);
	}

	private void OnClickShop()
	{
		PayShopController.Instance.OpenPayShopViewWithTab(PayShopDefine.EPayShopTabType.ActivityShop, 2);
	}

	private void OnRefreshView(int lordId)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		SelectLordId = lordId;
		GenericLayout<LordGymItem, int>? genericLayout = LordScroll?.GetGenericLayout();
		LordGymItem lordGymItem = genericLayout?.GetLayoutItemByKey(SelectLordId);
		genericLayout?.SelectGridProxy(lordGymItem.GridIndex);
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(lordId);
		if (!lordGymConfig.HasValue)
		{
			return;
		}
		LordGym value = lordGymConfig.Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Text_InstanceDungeonRecommendLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(value.MonsterLevel.ToString()));
		int rewardId = value.RewardId;
		RewardReceived = !ExchangeRewardModel.Instance.GetRewardIfCanExchange(rewardId);
		List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(rewardId);
		bool isPass = LordGymModel.Instance.GetLordGymIsFinish(SelectLordId);
		UniTaskExtension.Finally(RewardScroll.RefreshByDataAsync(exchangeRewardPreviewRewardList), (Action)(() =>
		{
			foreach (CommonItemSmallItemGrid scrollItem in RewardScroll.GetScrollItemList())
			{
				scrollItem.SetReceivedVisible(isPass);
			}
		}));
		LguiUtil.Instance.SetLocalTextNew(GetText(15), value.PlayDescription);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.GymTitle);
		LordGymModel.Instance.LordGymRecord.TryGetValue(SelectLordId, out LordGymPassRecord value2);
		if (value2 != null && value2 != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(24), "BestPassTime", new _003C_003Ez__ReadOnlySingleElementList<object>(TimeUtil.Instance.GetTimeString(value2.PassTime)));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(24), "NoPassRecord");
		}
		if (value.HelpId != 0)
		{
			UUIItem val = ((ULGUIBehaviour)GetButton(10)).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
			HelpId = value.HelpId;
		}
		else
		{
			UUIItem val2 = ((ULGUIBehaviour)GetButton(10)).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		bool flag = !LordGymModel.Instance.GetLordGymIsUnLock(SelectLordId);
		bool lastGymFinish = LordGymModel.Instance.GetLastGymFinish(SelectLordId);
		bool flag2 = (float)value.MonsterLevel > FormationModel.Instance.GetFormationAverageLevel(includeMecha: false);
		GetItem(20).SetUIActive(flag || !lastGymFinish);
		GetItem(25).SetUIActive((flag2 && !flag) & lastGymFinish);
		UUIItem val3 = ((ULGUIBehaviour)GetButton(19)).RootUIComp.Get();
		if (val3 != null)
		{
			val3.SetUIActive(!flag && lastGymFinish);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(21), value.LockDescription);
		}
		else if (!lastGymFinish)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(21), "LordGymLockTips");
		}
		else if (flag2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(21), "LordGymLowLevel");
		}
		if (RewardReceived)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(22), "Text_ButtonTextChallengeOneMore_Text");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(22), "Text_StartBattle_Text");
		}
		if ((!LordGymModel.Instance.GetLordGymHasRead(lordId) && !flag) & lastGymFinish)
		{
			LordGymController.Instance.ReadLordGym(lordId);
			lordGymItem?.RefreshByLordId(lordId);
		}
	}

	private bool CanChangeLoreToggleState(int lordId)
	{
		return SelectLordId != lordId;
	}
}
