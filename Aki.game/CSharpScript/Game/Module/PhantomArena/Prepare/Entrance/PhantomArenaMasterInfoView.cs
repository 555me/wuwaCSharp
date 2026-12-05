using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaMasterInfoView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int PanelLevel = 0;

		public const int ItemLevel = 1;

		public const int TextExp = 2;

		public const int IconTitle = 3;

		public const int IconTitleBg = 4;

		public const int TextTitle = 5;

		public const int ScrollDesc = 6;

		public const int ItemDesc = 7;

		public const int LayoutReward = 8;

		public const int ItemReward = 9;

		public const int PanelTaken = 10;

		public const int PanelPending = 11;

		public const int BtnTake = 12;

		public const int ItemCaption = 13;

		public const int PanelReward = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<(UCurveFloat, UCurveFloat)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<(UCurveFloat, UCurveFloat)> val;
				if (num != 0)
				{
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("MasterLevelCurve_Scale"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise2 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("MasterLevelCurve_Alpha"), (EResourceLoadPriority)100);
					val = UniTask.WhenAll<UCurveFloat, UCurveFloat>(loadAsyncPromise.Promise, loadAsyncPromise2.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(UCurveFloat, UCurveFloat)>, _003COnCreateAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(MasterLevelItem.ScaleCurve, MasterLevelItem.AlphaCurve) = val.GetResult();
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

	protected int ActivityId;

	private int SelectLevel = -1;

	private NoCircleAttachView<MasterLevelData, MasterLevelItem>? LevelAttachView;

	private PopupCaptionItem? CaptionItem;

	protected GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private GenericScrollViewNew<MasterLevelDescItem, MasterLevelDescData>? ScrollDesc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIHorizontalLayout)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (12, new Action(OnClickTake)) };
	}

	protected override void OnStart()
	{
		ActivityId = (int)OpenParam;
		CaptionItem = new PopupCaptionItem(GetItem(13));
		CaptionItem.SetHelpCallBack(OnClickHelp);
		CaptionItem.SetCloseCallBack(OnClickClose);
		LevelAttachView = new NoCircleAttachView<MasterLevelData, MasterLevelItem>(((UActorComponent)GetItem(0)).GetOwner());
		UUIItem item = GetItem(1);
		item.SetUIActive(false);
		LevelAttachView.CreateItems(((UActorComponent)item).GetOwner(), 0f, CreateLevelItem);
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(8), CreateRewardItem);
		ScrollDesc = new GenericScrollViewNew<MasterLevelDescItem, MasterLevelDescData>(GetScrollViewWithScrollbar(6), CreateDescItem);
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__10))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MasterLevelItem CreateLevelItem(AActor actor, int index, int showNum)
	{
		MasterLevelItem masterLevelItem = new MasterLevelItem();
		masterLevelItem.CreateThenShowByActor(actor);
		masterLevelItem.CallbackOnSelect = OnSelectLevel;
		masterLevelItem.ActivityId = ActivityId;
		return masterLevelItem;
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = OnCheckItemTaken
		};
	}

	private MasterLevelDescItem CreateDescItem()
	{
		return new MasterLevelDescItem();
	}

	protected override void OnBeforeShow()
	{
		RefreshLevelView(true);
		RefreshTitle();
		RefreshReward();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaMasterInfoUpdate, (Action)OnMasterInfoUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaMasterInfoUpdate, (Action)OnMasterInfoUpdate);
	}

	private void RefreshAll()
	{
		RefreshLevelView();
		RefreshTitle();
		RefreshDesc();
		RefreshReward();
	}

	private void RefreshLevelView(bool? isInit = null)
	{
		List<MasterLevelData> masterLevelData = PhantomArenaModel.Instance.GetMasterLevelData(ActivityId);
		int masterLevel = PhantomArenaModel.Instance.GetMasterLevel(ActivityId);
		if (isInit == true)
		{
			LevelAttachView.ReloadView(masterLevelData.Count, masterLevelData.ToArray());
			LevelAttachView.AttachToIndex(masterLevel - 1, force: true);
			return;
		}
		foreach (MasterLevelItem item in LevelAttachView.GetItems())
		{
			item.SetData(masterLevelData.ToArray());
			item.RefreshItem();
		}
	}

	private void RefreshTitle()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		int masterLevel = instance.GetMasterLevel(ActivityId);
		Nullable masterLevelConfig = instance.GetMasterLevelConfig(masterLevel, ActivityId);
		if (masterLevelConfig.HasValue)
		{
			PhantomBattleMasterLevel value = masterLevelConfig.Value;
			int titleId = value.TitleId;
			PhantomBattleMasterTitle phantomBattleMasterTitleById = PhantomArenaConfig.Instance.GetPhantomBattleMasterTitleById(titleId);
			SetTextureByPath(phantomBattleMasterTitleById.Icon, GetTexture(3));
			SetTextureByPath(phantomBattleMasterTitleById.IconBg, GetTexture(4));
			LguiUtil.Instance.SetLocalTextNew(GetText(5), phantomBattleMasterTitleById.Name);
			string text = instance.GetMasterExpNextNeed(ActivityId).ToString();
			string text2 = instance.GetMasterExpNow(ActivityId).ToString();
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "TowerDefence_LV", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text2, text }));
		}
	}

	private void RefreshDesc()
	{
		List<MasterLevelDescData> masterLevelDescData = PhantomArenaModel.Instance.GetMasterLevelDescData(SelectLevel, ActivityId);
		ScrollDesc?.RefreshByData(masterLevelDescData);
	}

	private void RefreshReward()
	{
		List<TItem> masterLevelRewardList = PhantomArenaModel.Instance.GetMasterLevelRewardList(SelectLevel, ActivityId);
		RewardLayout.RefreshByData(masterLevelRewardList);
		bool flag = masterLevelRewardList.Count == 0;
		bool masterLevelRewardIfTaken = PhantomArenaModel.Instance.GetMasterLevelRewardIfTaken(SelectLevel, ActivityId);
		bool masterLevelRewardCanTake = PhantomArenaModel.Instance.GetMasterLevelRewardCanTake(SelectLevel, ActivityId);
		GetItem(10).SetUIActive(masterLevelRewardIfTaken && !flag);
		GetItem(11).SetUIActive(!masterLevelRewardIfTaken && !masterLevelRewardCanTake && !flag);
		SetButtonUiActive(12, (!masterLevelRewardIfTaken & masterLevelRewardCanTake) && !flag);
		GetItem(14).SetUIActive(!flag);
	}

	private void OnClickTake()
	{
		List<MasterLevelData> masterLevelData = PhantomArenaModel.Instance.GetMasterLevelData(ActivityId);
		List<int> list = new List<int>();
		foreach (MasterLevelData item in masterLevelData)
		{
			if (PhantomArenaModel.Instance.GetMasterLevelRewardCanTake(item.Level, ActivityId))
			{
				list.Add(item.Level);
			}
		}
		int[] array = new int[list.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = list[i];
		}
		if (array.Length != 0)
		{
			PhantomArenaController.Instance.MasterLevelMultiRewardRequest(array, ActivityId);
		}
	}

	private void OnSelectLevel(int level, MasterLevelItem levelItem)
	{
		if (SelectLevel != level)
		{
			SelectLevel = level;
			if (LevelAttachView.GetCurrentSelectIndex() != level - 1)
			{
				LevelAttachView.AttachToIndex(level - 1);
			}
			OnSelectedLevelChange();
		}
	}

	private void OnSelectedLevelChange()
	{
		RefreshAll();
	}

	private void OnMasterInfoUpdate()
	{
		RefreshAll();
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(341);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private bool OnCheckItemTaken(TItem item)
	{
		return PhantomArenaModel.Instance.GetMasterLevelRewardIfTaken(SelectLevel, ActivityId);
	}
}
