using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Giant.View;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant;

public class GiantSystemQuestView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiantSystemQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GiantSystemQuestView giantSystemQuestView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				UUIButtonComponent button = giantSystemQuestView.GetButton(24);
				if (button != null)
				{
					giantSystemQuestView.DeliverBtn = new GiantDeliverBtnItem();
					UniTask val2 = giantSystemQuestView.DeliverBtn.Init(button);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				goto end_IL_000e;
				IL_0083:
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

	[StaticVariableRuleIgnore]
	private static readonly GiantEcoNetType[] tabEcoList = new GiantEcoNetType[3]
	{
		(GiantEcoNetType)2,
		default,
		(GiantEcoNetType)1
	};

	[StaticVariableRuleIgnore]
	private static readonly int[] tabChildList = new int[3] { 1, 2, 3 };

	private const int TAB_NESTED_PNL_COMPLETE = 2;

	private GiantEcoNetType EcoType;

	private bool GuideOnly;

	private int BrowseLevel = 1;

	private PopupCaptionItem? Caption;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private LoopScrollView<GiantQuestGuideItem, IGiantQuestGuideData>? QuestGuideList;

	private readonly HashSet<GiantEcoNetType> ViewedEcoSet = new HashSet<GiantEcoNetType>();

	private List<IGiantQuestGuideData> CurrentGuideData = new List<IGiantQuestGuideData>();

	private readonly Action<Nullable, double, double> OnStableValueChange;

	private readonly Action<Nullable, EGiantStage, EGiantStage> OnStageCross;

	private readonly Action<GiantEcoNetType, GiantEcoNetStatus, GiantEcoNetStatus> OnEcoStatusChange;

	private readonly Action<int, int, int> OnAccessProgressChange;

	private GenericLayout<GiantCollectedCoinItem, IGiantCollectedCoinData>? CollectedList;

	private GiantDeliverBtnItem? DeliverBtn;

	private Nullable BoundDeliverEco;

	public GiantSystemQuestView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		OnStableValueChange = (Nullable _, double _, double _) =>
		{
			OnGiantDataChange();
		};
		OnStageCross = (Nullable _, EGiantStage _, EGiantStage _) =>
		{
			OnGiantDataChange();
		};
		OnEcoStatusChange = (GiantEcoNetType _, GiantEcoNetStatus _, GiantEcoNetStatus _) =>
		{
			OnGiantDataChange();
		};
		OnAccessProgressChange = (int _, int _, int _) =>
		{
			OnGiantDataChange();
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 30;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (20, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUISprite));
		num2++;
		span[num2] = (27, typeof(UUISprite));
		num2++;
		span[num2] = (28, typeof(UUIText));
		num2++;
		span[num2] = (29, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickLevelPre));
		num++;
		span2[num] = (8, new Action(OnClickLevelNext));
		num++;
		span2[num] = (24, new Action(OnClickDeliver));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		IGiantSystemQuestOpenParam giantSystemQuestOpenParam = OpenParam as IGiantSystemQuestOpenParam;
		EcoType = giantSystemQuestOpenParam.EcoType;
		GuideOnly = giantSystemQuestOpenParam.GuideOnly == true;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(19);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
			obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())) : null);
		}
		UUILayoutBase val = (UUILayoutBase)((obj is UUILayoutBase) ? obj : null);
		if (val != null)
		{
			RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>(val, () => new CommonItemSmallItemGrid
			{
				ShowReceivedCallBack = (TItem data) => IsBrowseLevelRewardReceived()
			});
		}
		InitQuestGuideList();
		InitCollectedList();
		InitMindsetTabs();
		Caption = new PopupCaptionItem(GetItem(0));
		Caption.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		ViewedEcoSet.Add(EcoType);
		BrowseLevel = GetDisplayLevelFromStage();
		Refresh();
		PlayQuestGuideListAnim();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected I4, but got Unknown
		UUIItem val = DeliverBtn?.GetRedDotItem();
		if (val != null && BoundDeliverEco.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.GiantDeliverable, val, (int)BoundDeliverEco.Value);
		}
		BoundDeliverEco = null;
		DeliverBtn = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnGiantStableValueChange, OnStableValueChange);
		EventSystem.Instance.Add(EEventName.OnGiantStageCross, OnStageCross);
		EventSystem.Instance.Add(EEventName.OnGiantEcoStatusChange, OnEcoStatusChange);
		EventSystem.Instance.Add(EEventName.OnGiantAccessProgressChange, OnAccessProgressChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnGiantStableValueChange, OnStableValueChange);
		EventSystem.Instance.Remove(EEventName.OnGiantStageCross, OnStageCross);
		EventSystem.Instance.Remove(EEventName.OnGiantEcoStatusChange, OnEcoStatusChange);
		EventSystem.Instance.Remove(EEventName.OnGiantAccessProgressChange, OnAccessProgressChange);
		MarkViewedEcoAccessRead();
	}

	private void MarkViewedEcoAccessRead()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (ViewedEcoSet.Count == 0)
		{
			return;
		}
		GiantModel instance = GiantModel.Instance;
		List<int> list = new List<int>();
		foreach (GiantEcoNetType item in ViewedEcoSet)
		{
			foreach (GiantItemAccess ecoItemAccess in GiantConfig.GetEcoItemAccessList(item))
			{
				GiantItemAccess current = ecoItemAccess;
				if (instance.HasNewAccess(current.Id))
				{
					list.Add(current.Id);
				}
			}
		}
		ViewedEcoSet.Clear();
		instance.MarkAccessReadBatch(list);
	}

	private void OnGiantDataChange()
	{
		Refresh();
	}

	private void InitQuestGuideList()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(4);
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		AActor obj = ((extendToggle != null) ? ((UActorComponent)extendToggle).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (loopScrollViewComponent != null && val != null)
		{
			QuestGuideList = new LoopScrollView<GiantQuestGuideItem, IGiantQuestGuideData>(loopScrollViewComponent, val, CreateQuestGuideItem);
		}
	}

	private GiantQuestGuideItem CreateQuestGuideItem()
	{
		return new GiantQuestGuideItem
		{
			OnHoverCallBack = OnHoverQuestGuideItem
		};
	}

	private void OnHoverQuestGuideItem(int gridIndex)
	{
		MarkGuideAccessRead(gridIndex);
	}

	private void MarkGuideAccessRead(int gridIndex)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (gridIndex < 0 || gridIndex >= CurrentGuideData.Count)
		{
			return;
		}
		List<int> list = CurrentGuideData[gridIndex]?.GroupAccessIds;
		if (list == null)
		{
			return;
		}
		GiantModel instance = GiantModel.Instance;
		foreach (int item in list)
		{
			if ((int)instance.GetAccessState(item) != 0)
			{
				instance.MarkAccessRead(item);
			}
		}
	}

	private void InitCollectedList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(22);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
			obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())) : null);
		}
		UUILayoutBase val = (UUILayoutBase)((obj is UUILayoutBase) ? obj : null);
		UUIItem? item = GetItem(23);
		AActor obj2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val2 = (AUIBaseActor)(object)((obj2 is AUIBaseActor) ? obj2 : null);
		if (val != null && val2 != null)
		{
			CollectedList = new GenericLayout<GiantCollectedCoinItem, IGiantCollectedCoinData>(val, () => new GiantCollectedCoinItem(), val2);
		}
	}

	private void InitMindsetTabs()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < tabChildList.Length; i++)
		{
			GiantEcoNetType eco = tabEcoList[i];
			UUIExtendToggle? extendToggle = GetExtendToggle(tabChildList[i]);
			if (extendToggle == null)
			{
				continue;
			}
			extendToggle.OnStateChange.Add((Action<EToggleState>)((EToggleState state) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				if ((int)state == 1)
				{
					SwitchEco(eco);
				}
			}));
		}
	}

	private void SwitchEco(GiantEcoNetType eco)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (EcoType != eco)
		{
			EcoType = eco;
			ViewedEcoSet.Add(eco);
			BrowseLevel = GetDisplayLevelFromStage();
			PlayOrReplaySequence("Switch2");
			Refresh();
			QuestGuideList?.ScrollToGridIndex(0, playGridAnim: false);
			PlayQuestGuideListAnim();
		}
	}

	private void PlayQuestGuideListAnim()
	{
		LoopScrollView<GiantQuestGuideItem, IGiantQuestGuideData>? questGuideList = QuestGuideList;
		if (questGuideList != null)
		{
			UUIInturnAnimController uiAnimController = questGuideList.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.Play("", -1, false);
			}
		}
	}

	private void Refresh()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		IGiantEcoDisplayConfig config = GiantDefine.EcoDisplayConfigs[EcoType];
		GiantEcoNetStatus ecoStatus = GiantModel.Instance.GetEcoStatus(EcoType);
		RefreshGuideVisibility();
		RefreshTabSelection();
		RefreshIcon(config, ecoStatus);
		RefreshTextAndColor(config, ecoStatus);
		RefreshProgress();
		RefreshLevelBrowse();
		RefreshRewardList();
		RefreshQuestGuide();
		RefreshCollectedItems();
		RefreshDeliverState(ecoStatus);
		RefreshDeliverRedDot();
	}

	private void RefreshDeliverRedDot()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected I4, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected I4, but got Unknown
		UUIItem val = DeliverBtn?.GetRedDotItem();
		if (val == null)
		{
			return;
		}
		Nullable val2 = (GuideOnly ? ((Nullable)null) : new Nullable(EcoType));
		if (BoundDeliverEco != val2)
		{
			if (BoundDeliverEco.HasValue)
			{
				RedDotController.Instance.UnBindGivenUi(ERedDotName.GiantDeliverable, val, (int)BoundDeliverEco.Value);
			}
			if (val2.HasValue)
			{
				RedDotController.Instance.BindRedDot(ERedDotName.GiantDeliverable, val, null, (int)val2.Value);
			}
			BoundDeliverEco = val2;
		}
	}

	private void RefreshGuideVisibility()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = !GuideOnly;
		UUIButtonComponent? button = GetButton(24);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshTabSelection()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < tabChildList.Length; i++)
		{
			GiantEcoNetType val = tabEcoList[i];
			UUIExtendToggle extendToggle = GetExtendToggle(tabChildList[i]);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)((val == EcoType) ? 1 : 0), false, false, false);
			}
			bool uIActive = (int)GiantModel.Instance.GetEcoStatus(val) == 3;
			UUIItem? tabComplete = GetTabComplete(extendToggle);
			if (tabComplete != null)
			{
				tabComplete.SetUIActive(uIActive);
			}
		}
	}

	private UUIItem? GetTabComplete(UUIExtendToggle? toggle)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		AActor obj = ((toggle != null) ? ((UActorComponent)toggle).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		ULGUIComponentsRegistry componentsRegistry = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val);
		if (componentsRegistry == null || !((UnrealObject)componentsRegistry).IsValid() || 2 >= componentsRegistry.Components.Num())
		{
			return null;
		}
		AActor val2 = componentsRegistry.Components.Get(2);
		UActorComponent obj2 = ((val2 != null) ? val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		return (UUIItem?)(object)((obj2 is UUIItem) ? obj2 : null);
	}

	private void RefreshIcon(IGiantEcoDisplayConfig config, GiantEcoNetStatus status)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(config.IconSpriteNormal);
		TrySetSpriteByPath(resourcePath, GetSprite(10), setSize: false);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(config.IconSpriteActive);
		TrySetSpriteByPath(resourcePath2, GetSprite(9), setSize: false);
		string resourcePath3 = UiResourceConfig.Instance.GetResourcePath(config.PortraitTexture);
		TrySetTextureByPath(resourcePath3, GetTexture(6));
	}

	private void RefreshTextAndColor(IGiantEcoDisplayConfig config, GiantEcoNetStatus status)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(config.OutlineColorHex);
		UUIText? text = GetText(11);
		if (text != null)
		{
			text.SetText(GiantConfig.ResolveLocalTextOrKey(config.MindsetNameKey), true);
		}
		SetTextOutline(11, color);
		RefreshLevelUnlockText();
		RefreshFeatureActivation();
	}

	private void RefreshLevelUnlockText()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelUnlock = GiantConfig.GetLevelUnlock(EcoType, BrowseLevel);
		bool flag = IsBrowseLevelReached();
		object obj;
		GiantLevelUnlock valueOrDefault;
		if (!flag)
		{
			if (!levelUnlock.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = levelUnlock.GetValueOrDefault();
				obj = valueOrDefault.PreUnlockDesc;
			}
		}
		else if (!levelUnlock.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = levelUnlock.GetValueOrDefault();
			obj = valueOrDefault.PostUnlockDesc1;
		}
		if (obj == null)
		{
			obj = "";
		}
		string text = (string)obj;
		object obj2;
		if (!flag)
		{
			obj2 = "";
		}
		else if (!levelUnlock.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = levelUnlock.GetValueOrDefault();
			obj2 = valueOrDefault.PostUnlockDesc2;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		string text2 = (string)obj2;
		bool uIActive = !StringUtils.IsNothing(text);
		UUIText? text3 = GetText(14);
		if (text3 != null)
		{
			text3.SetText((!StringUtils.IsNothing(text)) ? GiantConfig.ResolveLocalTextOrKey(text) : "", true);
		}
		UUISprite? sprite = GetSprite(26);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive);
		}
		bool flag2 = !StringUtils.IsNothing(text2);
		UUIText? text4 = GetText(17);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(flag2);
		}
		UUISprite? sprite2 = GetSprite(27);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag2);
		}
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		if (flag2)
		{
			UUIText? text5 = GetText(17);
			if (text5 != null)
			{
				text5.SetText(GiantConfig.ResolveLocalTextOrKey(text2), true);
			}
		}
		RefreshTitles();
	}

	private void RefreshTitles()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = BrowseLevel >= GetMaxLevel();
		string textKey = (flag ? GiantConfig.GetTextKeyTraitTitleMax() : GiantConfig.GetTextKeyTraitTitleUpgrade());
		UUIText? text = GetText(28);
		if (text != null)
		{
			text.SetText(GiantConfig.ResolveLocalTextOrKey(textKey), true);
		}
		string text2 = (flag ? GiantConfig.GetRewardTitleOfferingText(EcoType) : GiantConfig.ResolveLocalTextOrKey(GiantConfig.GetTextKeyRewardTitleUpgrade()));
		UUIText? text3 = GetText(29);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
	}

	private void RefreshFeatureActivation()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsBrowseLevelReached();
		UUIText text = GetText(14);
		UUIText text2 = GetText(17);
		UUISprite sprite = GetSprite(26);
		UUISprite sprite2 = GetSprite(27);
		if (text != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
		if (text2 != null)
		{
			bool flag3 = flag;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag3, ref val);
		}
		if (sprite != null)
		{
			bool flag4 = flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag4, ref val);
		}
		if (sprite2 != null)
		{
			bool flag5 = flag;
			Nullable val = ((UUIItem)sprite2).changeColor;
			((UUIItem)sprite2).SetChangeColor(flag5, ref val);
		}
	}

	private void SetTextOutline(int name, FColor color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(name);
		if (text != null)
		{
			text.SetFontOutlineColor(color);
		}
	}

	private void RefreshProgress()
	{
		UUIText? text = GetText(12);
		if (text != null)
		{
			text.SetText($"Lv.{BrowseLevel}", true);
		}
	}

	private bool IsBrowseLevelReached()
	{
		int displayLevelFromStage = GetDisplayLevelFromStage();
		if (BrowseLevel >= displayLevelFromStage)
		{
			return displayLevelFromStage >= GetMaxLevel();
		}
		return true;
	}

	private bool IsBrowseLevelRewardReceived()
	{
		if (BrowseLevel >= GetMaxLevel())
		{
			return false;
		}
		return IsBrowseLevelReached();
	}

	private void RefreshRewardList()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (RewardLayout != null)
		{
			Nullable deliveryReward = GiantConfig.GetDeliveryReward(EcoType);
			if (!deliveryReward.HasValue)
			{
				RewardLayout.RefreshByData(Array.Empty<TItem>());
				return;
			}
			GiantDeliveryReward value = deliveryReward.Value;
			int[] array = value.GetDropIdsArray() ?? Array.Empty<int>();
			int? num = ((BrowseLevel - 1 < array.Length) ? new int?(array[BrowseLevel - 1]) : ((int?)null));
			List<int> idList = (num.HasValue ? new List<int> { num.Value } : new List<int> { value.MaxLevelDropId });
			List<TItem> dropPackagePreviewItemListByIdList = RewardConfig.Instance.GetDropPackagePreviewItemListByIdList(idList);
			RewardLayout.RefreshByData(dropPackagePreviewItemListByIdList);
		}
	}

	private void RefreshQuestGuide()
	{
		if (QuestGuideList != null)
		{
			CurrentGuideData = BuildQuestGuideData();
			QuestGuideList.RefreshByData(CurrentGuideData);
		}
	}

	private List<IGiantQuestGuideData> BuildQuestGuideData()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		GiantModel instance = GiantModel.Instance;
		bool flag = (int)instance.GetEcoStatus(EcoType) == 3;
		List<IGiantQuestGuideData> list = new List<IGiantQuestGuideData>();
		foreach (List<GiantItemAccess> ecoItemAccessGroup in GiantConfig.GetEcoItemAccessGroups(EcoType))
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (GiantItemAccess item in ecoItemAccessGroup)
			{
				GiantItemAccess current2 = item;
				IReadOnlyDictionary<int, int> accessItemInfos = instance.GetAccessItemInfos(current2.Id);
				if (accessItemInfos == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item2 in accessItemInfos)
				{
					dictionary[item2.Key] = (dictionary.TryGetValue(item2.Key, out var value) ? value : 0) + item2.Value;
				}
			}
			List<IGiantQuestGuideItemInfo> list2 = new List<IGiantQuestGuideItemInfo>();
			foreach (KeyValuePair<int, int> item3 in dictionary)
			{
				if (item3.Value > 0)
				{
					list2.Add(new GiantQuestGuideItemInfo
					{
						ItemId = item3.Key,
						Count = item3.Value
					});
				}
			}
			list2.Sort((IGiantQuestGuideItemInfo a, IGiantQuestGuideItemInfo b) => GiantConfig.GetItemQuality(a.ItemId) - GiantConfig.GetItemQuality(b.ItemId));
			bool flag2 = false;
			foreach (GiantItemAccess item4 in ecoItemAccessGroup)
			{
				GiantItemAccess current5 = item4;
				if ((int)instance.GetAccessState(current5.Id) == 0)
				{
					flag2 = true;
					break;
				}
			}
			int num = 0;
			foreach (IGiantQuestGuideItemInfo item5 in list2)
			{
				num += item5.Count;
			}
			EGiantQuestGuideState state = ((!flag2) ? ((num > 0) ? EGiantQuestGuideState.CanGoto : EGiantQuestGuideState.Done) : EGiantQuestGuideState.Locked);
			Nullable val = null;
			foreach (GiantItemAccess item6 in ecoItemAccessGroup)
			{
				GiantItemAccess current7 = item6;
				if ((int)instance.GetAccessState(current7.Id) != 0 && GetAccessRemain(current7.Id) > 0)
				{
					val = current7;
					break;
				}
			}
			bool flag3 = false;
			if (!flag)
			{
				foreach (GiantItemAccess item7 in ecoItemAccessGroup)
				{
					GiantItemAccess current8 = item7;
					if (instance.HasNewAccess(current8.Id))
					{
						flag3 = true;
						break;
					}
				}
			}
			GiantItemAccess val2;
			int num2;
			if (val.HasValue)
			{
				val2 = val.Value;
				num2 = (GiantConfig.GetAccessHasSkip(val2.AccessPathId) ? 1 : 0);
			}
			else
			{
				num2 = 0;
			}
			bool flag4 = (byte)num2 != 0;
			GiantItemAccess val3 = ecoItemAccessGroup[0];
			foreach (GiantItemAccess item8 in ecoItemAccessGroup)
			{
				GiantItemAccess current9 = item8;
				if (current9.Id < val3.Id)
				{
					val3 = current9;
				}
			}
			List<int> list3 = new List<int>();
			foreach (GiantItemAccess item9 in ecoItemAccessGroup)
			{
				GiantItemAccess current10 = item9;
				list3.Add(current10.Id);
			}
			GiantQuestGuideData giantQuestGuideData = new GiantQuestGuideData
			{
				AccessId = val3.Id,
				GroupAccessIds = list3
			};
			int skipConfigId;
			if (!val.HasValue)
			{
				skipConfigId = 0;
			}
			else
			{
				val2 = val.GetValueOrDefault();
				skipConfigId = val2.AccessPathId;
			}
			giantQuestGuideData.SkipConfigId = skipConfigId;
			giantQuestGuideData.AnchorItemId = ((list2.Count > 0) ? list2[0].ItemId : 0);
			giantQuestGuideData.DescText = GiantConfig.ResolveLocalTextOrKey(val3.Desc);
			giantQuestGuideData.LockedText = GiantConfig.GetAccessUnlockHintText(val3.AccessPathId);
			giantQuestGuideData.State = state;
			giantQuestGuideData.Items = list2;
			giantQuestGuideData.HasNew = flag3;
			giantQuestGuideData.HasSkip = flag4;
			giantQuestGuideData.OnGoto = OnGotoAccess;
			list.Add(giantQuestGuideData);
			if (!flag3 || flag4)
			{
				continue;
			}
			foreach (int item10 in list3)
			{
				if ((int)instance.GetAccessState(item10) != 0)
				{
					instance.MarkAccessReadSilently(item10);
				}
			}
		}
		List<IGiantQuestGuideData> list4 = new List<IGiantQuestGuideData>(list.Count);
		for (int num3 = 0; num3 < 3; num3++)
		{
			foreach (IGiantQuestGuideData item11 in list)
			{
				if (Rank(item11.State) == num3)
				{
					list4.Add(item11);
				}
			}
		}
		return list4;
		static int Rank(EGiantQuestGuideState eGiantQuestGuideState)
		{
			return eGiantQuestGuideState switch
			{
				EGiantQuestGuideState.Locked => 1, 
				EGiantQuestGuideState.CanGoto => 0, 
				_ => 2, 
			};
		}
	}

	private int GetAccessRemain(int accessId)
	{
		IReadOnlyDictionary<int, int> accessItemInfos = GiantModel.Instance.GetAccessItemInfos(accessId);
		if (accessItemInfos == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in accessItemInfos)
		{
			num += item.Value;
		}
		return num;
	}

	private void OnGotoAccess(IGiantQuestGuideData data)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		GiantModel instance = GiantModel.Instance;
		foreach (int groupAccessId in data.GroupAccessIds)
		{
			if ((int)instance.GetAccessState(groupAccessId) != 0)
			{
				instance.MarkAccessRead(groupAccessId);
			}
		}
		if (data.SkipConfigId > 0)
		{
			SkipTaskManager.RunByConfigId(data.SkipConfigId, data.AnchorItemId);
		}
	}

	private void RefreshCollectedItems()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (CollectedList == null)
		{
			return;
		}
		InventoryModel instance = InventoryModel.Instance;
		List<int> list = NoLinq.OrderByDescendingToList<int, int>((IEnumerable<int>)GiantConfig.GetEcoItemIds(EcoType), (Func<int, int>)GiantConfig.GetItemQuality);
		List<IGiantCollectedCoinData> list2 = new List<IGiantCollectedCoinData>(list.Count);
		foreach (int item in list)
		{
			list2.Add(new GiantCollectedCoinData
			{
				ItemId = item,
				Count = instance.GetItemCountByConfigId(item)
			});
		}
		CollectedList.RefreshByData(list2);
	}

	private void RefreshDeliverState(GiantEcoNetStatus status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)status == 3;
		UUIItem? item = GetItem(25);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(18);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIItem? item3 = GetItem(21);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		UUIButtonComponent? button = GetButton(24);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!GuideOnly && !flag);
			}
		}
	}

	private void OnClickLevelPre()
	{
		SwitchLevel(-1);
	}

	private void OnClickLevelNext()
	{
		SwitchLevel(1);
	}

	private void SwitchLevel(int delta)
	{
		int num = BrowseLevel + delta;
		if (num >= 1 && num <= GetBrowseCap())
		{
			BrowseLevel = num;
			PlayOrReplaySequence("Switch");
			RefreshLevelBrowse();
			RefreshProgress();
			RefreshLevelUnlockText();
			RefreshFeatureActivation();
			RefreshRewardList();
		}
	}

	private int GetBrowseCap()
	{
		return GetMaxLevel();
	}

	private void RefreshLevelBrowse()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int browseCap = GetBrowseCap();
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(BrowseLevel > 1);
			}
		}
		UUIButtonComponent? button2 = GetButton(8);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(BrowseLevel < browseCap);
			}
		}
	}

	private void OnClickDeliver()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (IsEcoWholeLocked())
		{
			GiantController.Instance.OpenUnlockConditionView(EcoType);
			return;
		}
		Nullable deliveryReward = GiantConfig.GetDeliveryReward(EcoType);
		int num;
		if (!deliveryReward.HasValue)
		{
			num = 0;
		}
		else
		{
			GiantDeliveryReward valueOrDefault = deliveryReward.GetValueOrDefault();
			num = valueOrDefault.AltarMarkId;
		}
		int num2 = num;
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = num2,
			MarkType = GiantConfig.GetMarkTypeByMarkId(num2)
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}

	private bool IsEcoWholeLocked()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		return (int)GiantModel.Instance.GetEcoStatus(EcoType) == 0;
	}

	private bool IsItemLocked(int itemId)
	{
		if (!IsEcoWholeLocked())
		{
			return GiantModel.Instance.GetItemLocked(itemId);
		}
		return true;
	}

	private int GetMaxLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int num = GiantConfig.GetEcoGoals(EcoType).Length;
		if (num <= 0)
		{
			return 1;
		}
		return num + 1;
	}

	private int GetDisplayLevelFromStage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return GiantConfig.GetEcoLevelByValue(EcoType, (int)GiantModel.Instance.GetStableValue(EcoType));
	}
}
