using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryItemTipsBase : UiPanelBase
{
	private enum EDefine
	{
		TxtName,
		SpriteTitleBg,
		SpriteTypeIcon,
		TxtType,
		TexCost,
		TxtLevel,
		TogLock,
		PanelTipsTime,
		TxtTime,
		PanelTipsProperty,
		PanelList,
		PanelSkill,
		MainDescItem,
		TxtDesc,
		BtnConfirmA,
		BtnConfirmB,
		PanelBtnR,
		BtnRA,
		BtnRB,
		PanelBtnL,
		BtnLA,
		BtnLB,
		TexIcon,
		PanelBottom,
		PanelDoubleClicked,
		TxtDoubleClicked
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryItemTipsBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryItemTipsBase honamiStoryItemTipsBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					honamiStoryItemTipsBase.ActivityOpen = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false)?.GetPreGuideQuestFinishState() ?? false;
					honamiStoryItemTipsBase.InitButtonState();
					honamiStoryItemTipsBase.ButtonRightA = new HonamiStoryItemTipsSideButton();
					honamiStoryItemTipsBase.ButtonRightA.OnClickedCb = honamiStoryItemTipsBase.OnClickedInstead;
					list.Add(honamiStoryItemTipsBase.ButtonRightA.CreateThenShowByActorAsync(((UActorComponent)honamiStoryItemTipsBase.GetItem(17)).GetOwner()));
					honamiStoryItemTipsBase.ButtonRightB = new HonamiStoryItemTipsSideButton();
					honamiStoryItemTipsBase.ButtonRightB.OnClickedCb = honamiStoryItemTipsBase.OnClickedToBackpack;
					list.Add(honamiStoryItemTipsBase.ButtonRightB.CreateThenShowByActorAsync(((UActorComponent)honamiStoryItemTipsBase.GetItem(18)).GetOwner()));
					honamiStoryItemTipsBase.ButtonLeftA = new HonamiStoryItemTipsSideButton();
					honamiStoryItemTipsBase.ButtonLeftA.OnClickedCb = honamiStoryItemTipsBase.OnClickedInstead;
					list.Add(honamiStoryItemTipsBase.ButtonLeftA.CreateThenShowByActorAsync(((UActorComponent)honamiStoryItemTipsBase.GetItem(20)).GetOwner()));
					honamiStoryItemTipsBase.ButtonLeftB = new HonamiStoryItemTipsSideButton();
					honamiStoryItemTipsBase.ButtonLeftB.OnClickedCb = honamiStoryItemTipsBase.OnClickedToBackpack;
					list.Add(honamiStoryItemTipsBase.ButtonLeftB.CreateThenShowByActorAsync(((UActorComponent)honamiStoryItemTipsBase.GetItem(21)).GetOwner()));
					honamiStoryItemTipsBase.PropertyLayout = new GenericLayout<HonamiStoryTipsPropertyItem, IHonamiStoryTipsPropertyData>((UUILayoutBase)(object)honamiStoryItemTipsBase.GetVerticalLayout(9), honamiStoryItemTipsBase.CreateProp);
					list.Add(honamiStoryItemTipsBase.PropertyLayout.LoadGrid(3));
					honamiStoryItemTipsBase.SkillLayout = new GenericLayout<HonamiStoryTipsTextItem, IHonamiStoryTipsBuffInfo>((UUILayoutBase)(object)honamiStoryItemTipsBase.GetVerticalLayout(11), honamiStoryItemTipsBase.CreateSkill);
					list.Add(honamiStoryItemTipsBase.SkillLayout.LoadGrid(1));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val2, ref this);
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
				honamiStoryItemTipsBase.PropertyLayout.BindLateUpdate(honamiStoryItemTipsBase.OnLayoutUpdate);
				honamiStoryItemTipsBase.SkillLayout.BindLateUpdate(honamiStoryItemTipsBase.OnLayoutUpdate);
				bool flag = honamiStoryItemTipsBase.TipsState == EHonamiStoryTipsState.InGame;
				string spriteByResourceId = (flag ? "SP_TipsBtnBIcon1" : "SP_TipsBtnBIcon2");
				honamiStoryItemTipsBase.ButtonRightB.SetSpriteByResourceId(spriteByResourceId);
				honamiStoryItemTipsBase.ButtonLeftB.SetSpriteByResourceId(spriteByResourceId);
				string localTextNew = (flag ? "HonamiStory_Tips_Backpack" : "HonamiStory_Tips_Inventory");
				honamiStoryItemTipsBase.ButtonRightB.SetLocalTextNew(localTextNew);
				honamiStoryItemTipsBase.ButtonLeftB.SetLocalTextNew(localTextNew);
				honamiStoryItemTipsBase.ButtonLeftA.SetSpriteByResourceId("SP_TipsBtnBIcon3");
				honamiStoryItemTipsBase.ButtonRightA.SetSpriteByResourceId("SP_TipsBtnBIcon3");
				honamiStoryItemTipsBase.ButtonLeftA.SetLocalTextNew("HonamiStory_Tips_Instead");
				honamiStoryItemTipsBase.ButtonRightA.SetLocalTextNew("HonamiStory_Tips_Instead");
				bool? flag2 = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false)?.GetPreGuideQuestFinishState();
				UUITexture? texture = honamiStoryItemTipsBase.GetTexture(4);
				if (texture != null)
				{
					((UUIItem)texture).SetUIActive(flag2 == true);
				}
				UUIText? text = honamiStoryItemTipsBase.GetText(5);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(flag2 == true);
				}
				if (flag2 == true)
				{
					int id = HonamiStoryModel.Instance.GetActivityData().Id;
					HonamiStoryActivity value = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(id).Value;
					honamiStoryItemTipsBase.SetItemIcon(honamiStoryItemTipsBase.GetTexture(4), value.OutCoinItemId);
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

	private const int RIGHT_OFFSET = 60;

	private const int PROPERTY_MAX_COUNT = 3;

	private const int BUFF_MAX_COUNT = 1;

	protected bool ActivityOpen;

	protected float SideButtonWidth;

	protected GenericLayout<HonamiStoryTipsPropertyItem, IHonamiStoryTipsPropertyData>? PropertyLayout;

	protected GenericLayout<HonamiStoryTipsTextItem, IHonamiStoryTipsBuffInfo>? SkillLayout;

	protected UUIButtonComponent? MaskButton;

	protected EHonamiStoryTipsState TipsState;

	protected ButtonItem? ConfirmQuick;

	protected ButtonItem? ConfirmRight;

	protected HonamiStoryItemDataBase? ItemData;

	protected EHonamiStoryBackpackType BackpackType;

	protected float BottomOffset = 200f;

	protected int CurrentPos = -1;

	protected HonamiStoryItemTipsSideButton? ButtonRightA;

	protected HonamiStoryItemTipsSideButton? ButtonRightB;

	protected HonamiStoryItemTipsSideButton? ButtonLeftA;

	protected HonamiStoryItemTipsSideButton? ButtonLeftB;

	protected bool SideButtonActive;

	protected Action? OnHideCb;

	protected Vector2D GridLoc;

	protected Vector2D GridSize;

	protected float UpdateHeight;

	private UiBehaviorLevelSequence? LevelPlaySequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIVerticalLayout)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUITexture)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action<EToggleState>(OnClickedLock)) };
	}

	protected override void OnBeforeCreateImplement()
	{
		LevelPlaySequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(LevelPlaySequence);
		LevelPlaySequence.AddSequenceFinishEvent("Close", OnCloseSequenceFinish);
		LevelPlaySequence.AddSequenceStartEvent("Start", OnCloseSequenceStart);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(19);
		SideButtonWidth = ((item != null) ? item.GetWidth() : 0f);
		EventSystem.Instance.Add(EEventName.OnHonamiStorySkillDescModeChange, (Delegate)new Action<bool>(OnSkillDescModeChange));
		EventSystem.Instance.Add(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStorySkillDescModeChange, (Delegate)new Action<bool>(OnSkillDescModeChange));
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		ButtonRightA = null;
		ButtonLeftA = null;
		ButtonLeftB = null;
		ButtonRightB = null;
	}

	protected void InitButtonState()
	{
		ConfirmQuick = new ButtonItem(GetItem(15));
		ConfirmQuick.SetFunction(OnClickedQuick);
		ConfirmQuick.SetLocalTextNew("HonamiStory_Tips_QuickEquipped");
		ConfirmRight = new ButtonItem(GetItem(14));
		ConfirmRight.SetFunction(OnClickedConfirm);
		string textId = ((TipsState == EHonamiStoryTipsState.InGame) ? "HonamiStory_Tips_Drop" : "HonamiStory_Tips_Sell");
		ConfirmRight.SetLocalTextNew(textId);
	}

	protected void RefreshButton(HonamiStoryItemDataBase data, EHonamiStoryBackpackType backpackType)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(backpackType != EHonamiStoryBackpackType.PickUpBox);
		}
		if (backpackType != EHonamiStoryBackpackType.PickUpBox)
		{
			EToggleState val = (EToggleState)(!data.IsLock());
			UUIExtendToggle? extendToggle2 = GetExtendToggle(6);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState(val, false, false, false);
			}
		}
		RefreshConfirmButton(data, backpackType);
		RefreshSideButton(data, backpackType);
	}

	protected void RefreshConfirmButton(HonamiStoryItemDataBase data, EHonamiStoryBackpackType backpackType)
	{
		if (TipsState == EHonamiStoryTipsState.ShopView)
		{
			ConfirmRight?.SetUiActive(visibility: false);
			ConfirmQuick?.SetUiActive(visibility: false);
			UUIItem? item = GetItem(23);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		bool flag = true;
		bool flag2 = true;
		EHonamiStoryItemType itemType = data.GetItemType();
		flag2 = itemType == EHonamiStoryItemType.Plugin || backpackType == EHonamiStoryBackpackType.PickUpBox;
		ConfirmQuick?.SetUiActive(flag2);
		if (backpackType == EHonamiStoryBackpackType.PickUpBox)
		{
			ConfirmRight?.SetUiActive(visibility: false);
			flag = false;
			ConfirmQuick?.SetLocalTextNew("HonamiStory_Tips_QuickPickUp");
			UUIItem? item2 = GetItem(23);
			if (item2 != null)
			{
				item2.SetUIActive(flag | flag2);
			}
			return;
		}
		if ((backpackType == EHonamiStoryBackpackType.Backpack || backpackType == EHonamiStoryBackpackType.Inventory) && itemType == EHonamiStoryItemType.Plugin)
		{
			ConfirmQuick?.SetLocalTextNew("HonamiStory_Tips_QuickEquipped");
		}
		else if (backpackType == EHonamiStoryBackpackType.Player)
		{
			ConfirmQuick?.SetLocalTextNew("HonamiStory_Tips_QuickUnload");
		}
		flag = TipsState == EHonamiStoryTipsState.InGame || ActivityOpen;
		ConfirmRight?.SetUiActive(flag);
		UUIItem? item3 = GetItem(23);
		if (item3 != null)
		{
			item3.SetUIActive(flag | flag2);
		}
	}

	protected void RefreshSideButton(HonamiStoryItemDataBase data, EHonamiStoryBackpackType backpackType)
	{
		bool flag = data.GetItemType() == EHonamiStoryItemType.Plugin && backpackType != EHonamiStoryBackpackType.Player;
		ButtonLeftA.SetUiActive(flag);
		ButtonRightA.SetUiActive(flag);
		bool flag2 = backpackType != EHonamiStoryBackpackType.Backpack && backpackType != EHonamiStoryBackpackType.Inventory;
		ButtonLeftB.SetUiActive(flag2);
		ButtonRightB.SetUiActive(flag2);
		SideButtonActive = flag2 | flag;
	}

	public bool Refresh(HonamiStoryItemDataBase data, EHonamiStoryBackpackType backpackType, int curPos, Action cb, Vector2D gridLoc, Vector2D gridSize)
	{
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryBackpackLogicController backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
		if (data == ItemData)
		{
			ItemData = null;
			OnClickedMask();
			return false;
		}
		if (OnHideCb != null)
		{
			OnHideCb();
		}
		GridLoc = gridLoc;
		GridSize = gridSize;
		OnHideCb = cb;
		SetTipsVisible(isVisible: true);
		EHonamiStoryBackpackLogicState state = ((data.GetItemType() != EHonamiStoryItemType.Plugin) ? EHonamiStoryBackpackLogicState.Tips : EHonamiStoryBackpackLogicState.TipsWithPlugins);
		HonamiStoryItemDataBase insteadItem = ((data.GetItemType() == EHonamiStoryItemType.Plugin) ? data : null);
		if (!HonamiStoryDefine.Instance.HonamiBackpackTypeMap.TryGetValue(backpackType, out var value))
		{
			return false;
		}
		backpackLogic.SetLogicState(state, insteadItem, value);
		CurrentPos = curPos;
		ItemData = data;
		BackpackType = backpackType;
		RefreshButton(data, backpackType);
		RefreshDoubleClicked();
		string name = data.GetName();
		LguiUtil.Instance.SetLocalTextNew(GetText(0), name);
		string desc = data.GetDesc();
		LguiUtil.Instance.SetLocalTextNew(GetText(13), desc);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		string resourceId = ((data.GetItemType() == EHonamiStoryItemType.Plugin) ? "SP_TipsTypeIcon1" : "SP_TipsTypeIcon2");
		string text = UiResourceConfig.Instance?.GetResourcePath(resourceId);
		SetSpriteByPath(text ?? string.Empty, GetSprite(2), setSize: false);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(data.GetItemTypeText());
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(configTextByKey, true);
		}
		UUITexture texture = GetTexture(22);
		SetItemIcon(texture, data.GetItemId());
		HonamiStoryItemQuality value2 = HonamiStoryConfig.Instance.GetHonamiStoryQuality(data.GetQuality()).Value;
		SetSpriteByPath(value2.Bg, GetSprite(1), setSize: false);
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			text3.SetText($"{data.GetSellPrice()}", true);
		}
		EHonamiStoryItemType itemType = data.GetItemType();
		UpdateHeight = 0f;
		if (itemType != EHonamiStoryItemType.Normal)
		{
			if (!(data is HonamiStoryEquipItemData honamiStoryEquipItemData))
			{
				Log.Instance.Error((ELogModule)284, (ELogAuthor)78, "SDC Data Transform Fail", new ReadOnlySpan<(string, object)>(("Id", (object)data.GetItemId())));
				return false;
			}
			int[] mainPropList = honamiStoryEquipItemData.GetMainPropList();
			List<IHonamiStoryTipsPropertyData> list = new List<IHonamiStoryTipsPropertyData>();
			int[] array = mainPropList;
			foreach (int propId in array)
			{
				list.Add(new HonamiStoryTipsPropertyData
				{
					PropId = propId
				});
			}
			List<IHonamiStoryTipsBuffInfo> buffTempIdList = honamiStoryEquipItemData.GetBuffTempIdList();
			PropertyLayout?.RefreshByDataDirectlySync(list);
			SkillLayout?.RefreshByDataDirectlySync(buffTempIdList);
		}
		else
		{
			PropertyLayout?.RefreshByDataDirectlySync(new List<IHonamiStoryTipsPropertyData>());
			SkillLayout?.RefreshByDataDirectlySync(new List<IHonamiStoryTipsBuffInfo>());
		}
		return true;
	}

	public void SetAutoLocation(Vector2D gridLoc, Vector2D gridSize)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		float width = RootItem.GetWidth();
		float height = RootItem.GetHeight();
		FVector uIWorldPosition = RootItem.GetUIWorldPosition();
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float viewportScale = UWidgetLayoutLibrary.GetViewportScale((UObject)(object)GlobalData.World);
		float num = viewportSize.X / viewportScale;
		float num2 = viewportSize.Y / viewportScale;
		float num3 = num / 2f;
		float num4 = num2 / 2f;
		double num5 = gridLoc.X + gridSize.X / 2.0;
		double y = gridLoc.Y;
		float num6 = (SideButtonActive ? SideButtonWidth : 0f);
		int num7 = ((!Info.Instance.IsMobileInputModel()) ? 60 : 0);
		bool flag = num5 + (double)width + (double)num6 + (double)num7 < (double)num3;
		bool flag2 = y - (double)height > (double)(0f - num4 + 100f);
		double num8 = 0.0;
		double num9 = 0.0;
		num8 = ((!flag) ? (gridLoc.X - gridSize.X / 2.0 - (double)(width / 2f)) : (num5 + (double)(width / 2f) + (double)num7));
		num9 = ((!flag2) ? ((double)(0f - num4 + height + BottomOffset)) : (y + gridSize.Y / 2.0));
		if (Info.Instance.IsInGamepad())
		{
			UUIItem? item = GetItem(19);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(16);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		else if (Info.Instance.IsMobileInputModel())
		{
			bool flag3 = false;
			if (SideButtonActive)
			{
				flag3 = num5 + (double)(width / 2f) + (double)SideButtonWidth > 0.0;
				if (!flag3)
				{
					num8 += (double)SideButtonWidth;
				}
				else if (!flag)
				{
					num8 -= (double)SideButtonWidth;
				}
			}
			UUIItem? item3 = GetItem(19);
			if (item3 != null)
			{
				item3.SetUIActive(!flag3 && SideButtonActive);
			}
			UUIItem? item4 = GetItem(16);
			if (item4 != null)
			{
				item4.SetUIActive(flag3 && SideButtonActive);
			}
		}
		else
		{
			UUIItem? item5 = GetItem(19);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUIItem? item6 = GetItem(16);
			if (item6 != null)
			{
				item6.SetUIActive(SideButtonActive);
			}
			if (!flag && SideButtonActive)
			{
				num8 -= (double)SideButtonWidth;
			}
		}
		FVector val = new FVector((float)num8, uIWorldPosition.Y, (float)num9);
		RootItem.SetUIWorldLocation(ref val);
	}

	public void SetMaskAttach(UUIButtonComponent uiItem)
	{
		MaskButton = uiItem;
	}

	public void SetTipsVisible(bool isVisible)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)MaskButton).RootUIComp.Get().SetUIActive(isVisible);
		if (isVisible)
		{
			LevelPlaySequence?.PlaySequence("Start");
		}
		else
		{
			LevelPlaySequence?.PlaySequence("Close");
		}
		if (!isVisible)
		{
			ItemData = null;
			HonamiStoryModel.Instance.GetInteractController().OnClickedItem(isSelected: false, -1, null);
			if (OnHideCb != null)
			{
				OnHideCb();
			}
			OnHideCb = null;
		}
	}

	public void SetItemDataOut(HonamiStoryItemDataBase? data)
	{
		ItemData = data;
	}

	public HonamiStoryItemDataBase? GetItemDataOut()
	{
		return ItemData;
	}

	public void SetTipsState(EHonamiStoryTipsState state)
	{
		TipsState = state;
	}

	public void SetBottomOffset(float value)
	{
		BottomOffset = value;
	}

	protected void OnDiscardItem()
	{
		if (ItemData.IsLock())
		{
			SetTipsVisible(isVisible: false);
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_TryDiscardLockItem");
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
			return;
		}
		EHonamiStoryBackpack eHonamiStoryBackpack = ((BackpackType == EHonamiStoryBackpackType.Backpack) ? EHonamiStoryBackpack.Backpack : EHonamiStoryBackpack.Player);
		if (HonamiStoryModel.Instance.GetBackpackLogic().IsBackpackView())
		{
			HonamiStoryController.Instance.RequestDiscardItem(ItemData, eHonamiStoryBackpack);
			SetTipsVisible(isVisible: false);
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
		}
		else if (HonamiStoryModel.Instance.SetItemIntoBag(ItemData, eHonamiStoryBackpack, EHonamiStoryBackpack.PickUpBox))
		{
			SetTipsVisible(isVisible: false);
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
		}
	}

	private void RefreshDoubleClicked()
	{
		if (Info.Instance.IsInGamepad())
		{
			UUIItem? item = GetItem(24);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			if (ItemData == null)
			{
				return;
			}
			bool flag = ItemData.GetItemType() == EHonamiStoryItemType.Normal;
			bool flag2 = UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) == null;
			if ((BackpackType == EHonamiStoryBackpackType.Inventory || (BackpackType == EHonamiStoryBackpackType.Backpack && !flag2)) & flag)
			{
				UUIItem? item2 = GetItem(24);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				return;
			}
			UUIItem? item3 = GetItem(24);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			string empty = string.Empty;
			if (BackpackType == EHonamiStoryBackpackType.Player)
			{
				empty = "HonamiStory_DoubleClickTip_UnloadPlugin";
			}
			else if (flag2)
			{
				if (BackpackType == EHonamiStoryBackpackType.PickUpBox)
				{
					empty = (flag ? "HonamiStory_DoubleClickTip_Pick" : "HonamiStory_DoubleClickTip_PickPlugin");
				}
				else
				{
					empty = "HonamiStory_DoubleClickTip_Discard";
				}
			}
			else
			{
				empty = "HonamiStory_DoubleClickTip_Equip";
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(25), empty);
		}
	}

	private void OnClickedLock(EToggleState toggleState)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		bool curLock = ItemData.IsLock();
		if (!HonamiStoryDefine.Instance.HonamiBackpackTypeMap.TryGetValue(BackpackType, out var value))
		{
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(HonamiStoryController.Instance.RequestHonamiStoryLockItem(ItemData.GetIncId(), value, !curLock), (Action<bool>)((bool flag) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			EToggleState val = (EToggleState)((flag == curLock) ? 1 : 0);
			UUIExtendToggle? extendToggle = GetExtendToggle(6);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(val, false, false, false);
			}
			ItemData?.SetIsLock(!curLock);
			HonamiStoryModel.Instance.GetBackpackLogic()?.RefreshItemLockState(ItemData, BackpackType);
		}));
	}

	public void OnClickedMask()
	{
		HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
		SetTipsVisible(isVisible: false);
	}

	private HonamiStoryTipsPropertyItem CreateProp()
	{
		return new HonamiStoryTipsPropertyItem();
	}

	private HonamiStoryTipsTextItem CreateSkill()
	{
		return new HonamiStoryTipsTextItem();
	}

	private void OnClickedQuick(int _)
	{
		if (BackpackType == EHonamiStoryBackpackType.Player)
		{
			EHonamiStoryBackpack toBackpack = ((TipsState != EHonamiStoryTipsState.InGame) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
			if (!HonamiStoryModel.Instance.SetItemIntoBag(ItemData, EHonamiStoryBackpack.Player, toBackpack))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoEnoughSpace");
				return;
			}
		}
		else if ((BackpackType == EHonamiStoryBackpackType.Backpack || BackpackType == EHonamiStoryBackpackType.Inventory) && ItemData.GetItemType() == EHonamiStoryItemType.Plugin)
		{
			if (!HonamiStoryModel.Instance.QuickEquipFromBackpack(ItemData, CurrentPos))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_ShowTips_CantQuickEquip");
				return;
			}
		}
		else if (BackpackType == EHonamiStoryBackpackType.PickUpBox)
		{
			HonamiStoryModel.Instance.QuickPickUpFromPickUpBox(ItemData, CurrentPos);
		}
		SetTipsVisible(isVisible: false);
		HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
	}

	private void OnClickedConfirm(int _)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (TipsState == EHonamiStoryTipsState.InGame)
		{
			OnDiscardItem();
		}
		else
		{
			if (TipsState != EHonamiStoryTipsState.Inventory)
			{
				return;
			}
			EHonamiStoryBackpack backpack = ((BackpackType == EHonamiStoryBackpackType.Inventory) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Player);
			UniTaskExtensions.ContinueWith<bool>(HonamiStoryModel.Instance.SellSingleItem(ItemData, backpack), (Action<bool>)((bool value) =>
			{
				if (value)
				{
					SetTipsVisible(isVisible: false);
					HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
				}
			}));
		}
	}

	private void OnClickedToBackpack()
	{
		EHonamiStoryBackpack curBackpack = ((BackpackType == EHonamiStoryBackpackType.Player) ? EHonamiStoryBackpack.Player : EHonamiStoryBackpack.PickUpBox);
		EHonamiStoryBackpack toBackpack = ((TipsState != EHonamiStoryTipsState.InGame) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
		if (HonamiStoryModel.Instance.SetItemIntoBag(ItemData, curBackpack, toBackpack))
		{
			SetTipsVisible(isVisible: false);
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
		}
	}

	private void OnClickedInstead()
	{
		HonamiStoryBackpackLogicController backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
		if (HonamiStoryDefine.Instance.HonamiBackpackTypeMap.TryGetValue(BackpackType, out var value))
		{
			backpackLogic?.SetLogicState(EHonamiStoryBackpackLogicState.Instead, ItemData, value);
			SetTipsVisible(isVisible: false);
		}
	}

	public void SetEnable(bool value)
	{
		SetUiActive(value);
		UUIItem? originalItem = GetOriginalItem();
		if (originalItem != null)
		{
			originalItem.SetUIActive(value);
		}
	}

	private void OnCloseSequenceStart(string _)
	{
		SetEnable(value: true);
	}

	private void OnLayoutUpdate(float _)
	{
		float height = RootItem.GetHeight();
		if (height != UpdateHeight)
		{
			UpdateHeight = height;
			SetAutoLocation(GridLoc, GridSize);
		}
	}

	private void OnSkillDescModeChange(bool isSimple)
	{
		if (ItemData != null && ItemData.GetItemType() != EHonamiStoryItemType.Normal && ItemData is HonamiStoryEquipItemData honamiStoryEquipItemData)
		{
			List<IHonamiStoryTipsBuffInfo> buffTempIdList = honamiStoryEquipItemData.GetBuffTempIdList();
			SkillLayout?.RefreshByDataDirectlySync(buffTempIdList);
		}
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		RefreshDoubleClicked();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "SkillRoleText")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = (SkillLayout?.GetLayoutItemByIndex(index))?.GetGuideUiItem("0");
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}

	private void OnCloseSequenceFinish(string _)
	{
		SetEnable(value: false);
	}
}
