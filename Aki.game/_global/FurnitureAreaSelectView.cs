using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FurnitureAreaSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureAreaSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureAreaSelectView furnitureAreaSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					furnitureAreaSelectView.LevelItem = new FurnitureAtmosphereLevelItem();
					list.Add(furnitureAreaSelectView.LevelItem.CreateThenShowByActorAsync(((UActorComponent)furnitureAreaSelectView.GetItem(1)).GetOwner()));
					Dictionary<int, int>.Enumerator enumerator = furnitureAreaSelectView.AreaItemBindMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, int> current = enumerator.Current;
							int key = current.Key;
							int value = current.Value;
							FurnitureAreaSelectItem furnitureAreaSelectItem = new FurnitureAreaSelectItem();
							list.Add(furnitureAreaSelectItem.CreateThenShowByActorAsync(((UActorComponent)furnitureAreaSelectView.GetItem(key)).GetOwner()));
							furnitureAreaSelectView.FurnitureAreaSelectItemMap.Add(value, furnitureAreaSelectItem);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					furnitureAreaSelectView.CaptionItem = new PopupCaptionItem();
					list.Add(furnitureAreaSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)furnitureAreaSelectView.GetItem(0)).GetOwner()));
					furnitureAreaSelectView.FinishTipItem = new FurnitureAreaFinishTipItem();
					furnitureAreaSelectView.LockTipItem = new FurnitureAreaLockTipItem();
					list.Add(furnitureAreaSelectView.FinishTipItem.CreateThenShowByActorAsync(((UActorComponent)furnitureAreaSelectView.GetItem(22)).GetOwner()));
					list.Add(furnitureAreaSelectView.LockTipItem.CreateThenShowByActorAsync(((UActorComponent)furnitureAreaSelectView.GetItem(23)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				furnitureAreaSelectView.LockTipItem?.Refresh("DIY_RegionDesc_Locked_Tip", furnitureAreaSelectView.OnLockTipButtonClick);
				furnitureAreaSelectView.FinishTipItem.Refresh("DIY_DecComplete_Content");
				furnitureAreaSelectView.SequencePlayer = new LevelSequencePlayer(furnitureAreaSelectView.RootItem);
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

	private int CurSelectedFloorId;

	private int CurSelectedAreaId;

	private readonly Dictionary<int, IFurnitureAreaSelectItemData> AreaItemDataMap = new Dictionary<int, IFurnitureAreaSelectItemData>();

	private PopupCaptionItem? CaptionItem;

	private IFurnitureAtmosphereLevelData? LevelItemData;

	private FurnitureAtmosphereLevelItem? LevelItem;

	private FurnitureAreaFinishTipItem? FinishTipItem;

	private FurnitureAreaLockTipItem? LockTipItem;

	private readonly Dictionary<int, UUIExtendToggle> FloorToggleMap = new Dictionary<int, UUIExtendToggle>();

	private readonly Dictionary<int, FurnitureAreaSelectItem> FurnitureAreaSelectItemMap = new Dictionary<int, FurnitureAreaSelectItem>();

	private LevelSequencePlayer? SequencePlayer;

	private readonly Dictionary<int, int> AreaItemBindMap = new Dictionary<int, int>
	{
		{ 5, 106 },
		{ 6, 104 },
		{ 7, 102 },
		{ 8, 101 },
		{ 9, 103 },
		{ 10, 105 },
		{ 12, 107 }
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUISprite)),
			(14, typeof(UUISprite)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIText)),
			(19, typeof(UUIText)),
			(20, typeof(UUIText)),
			(21, typeof(UUIButtonComponent)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIButtonComponent)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIButtonComponent)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(21, new Action(OnConfirmButtonClick)),
			(24, new Action(OnShopButtonClick)),
			(26, new Action(OnHandBookButtonClick))
		};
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

	protected override void OnStart()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		int num = ((OpenParam is int) ? ((int)OpenParam) : 0);
		if (num == 0)
		{
			num = 101;
		}
		SetAreaSelectedData(num);
		FurnitureController.Instance.SetFurnitureAreaRedDotAsRead(num);
		Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(CurSelectedAreaId);
		if (!furnitureAreaConfig.HasValue)
		{
			return;
		}
		SpringFestivalArea value = furnitureAreaConfig.Value;
		SetFloorSelectedData(value.Floor);
		CaptionItem?.SetCloseCallBack(OnCloseClick);
		FloorToggleMap.Add(1, GetExtendToggle(2));
		FloorToggleMap.Add(2, GetExtendToggle(3));
		foreach (KeyValuePair<int, UUIExtendToggle> item in FloorToggleMap)
		{
			int floorId = item.Key;
			item.Value.OnStateChange.Add((Action<EToggleState>)((EToggleState toggleState) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				if ((int)toggleState == 1)
				{
					OnFloorToggleClick(floorId);
				}
			}));
		}
		RefreshFloorToggleState();
		RefreshFloorAreaRootItemShowState();
	}

	protected override void OnBeforeShow()
	{
		UpdateAreaItemData();
		UpdateLevelItemData();
		RefreshAreaItem();
		RefreshLevelItem();
		RefreshDetail();
		RefreshButton();
		RefreshFloorRedDot();
	}

	private void SetFloorSelectedData(int floorId)
	{
		CurSelectedFloorId = floorId;
	}

	private void SetAreaSelectedData(int areaId)
	{
		CurSelectedAreaId = areaId;
	}

	private void UpdateAreaItemData()
	{
		foreach (int key in FurnitureAreaSelectItemMap.Keys)
		{
			IFurnitureAreaSelectItemData furnitureAreaSelectItemData = BuildAreaItemData(key);
			if (furnitureAreaSelectItemData != null)
			{
				if (AreaItemDataMap.ContainsKey(key))
				{
					AreaItemDataMap[key] = furnitureAreaSelectItemData;
				}
				else
				{
					AreaItemDataMap.Add(key, furnitureAreaSelectItemData);
				}
			}
		}
	}

	private void UpdateLevelItemData()
	{
		IFurnitureAtmosphereLevelData atmosphereLevelData = FurnitureModel.Instance.GetAtmosphereLevelData();
		if (atmosphereLevelData != null)
		{
			LevelItemData = atmosphereLevelData;
		}
	}

	private IFurnitureAreaSelectItemData? BuildAreaItemData(int areaId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		FurnitureModel instance = FurnitureModel.Instance;
		Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(areaId);
		if (!furnitureAreaConfig.HasValue)
		{
			return null;
		}
		bool areaIsUnlock = instance.GetAreaIsUnlock(areaId);
		bool isSelected = CurSelectedAreaId == areaId;
		int areaPlacedSlotCount = instance.GetAreaPlacedSlotCount(areaId);
		SpringFestivalArea value = furnitureAreaConfig.Value;
		int maxSlotCount = value.MaxSlotCount;
		bool redDotShowState = instance.CheckFurnitureAreaRedDot(areaId);
		FurnitureAreaSelectItemData furnitureAreaSelectItemData = new FurnitureAreaSelectItemData
		{
			AreaId = areaId
		};
		value = furnitureAreaConfig.Value;
		furnitureAreaSelectItemData.FloorId = value.Floor;
		value = furnitureAreaConfig.Value;
		furnitureAreaSelectItemData.AreaName = value.AreaName;
		value = furnitureAreaConfig.Value;
		furnitureAreaSelectItemData.LockAreaIcon = value.AreaUnFinishedBigIcon;
		value = furnitureAreaConfig.Value;
		furnitureAreaSelectItemData.UnlockAreaIcon = value.AreaFinishedBigIcon;
		furnitureAreaSelectItemData.IsSelected = isSelected;
		furnitureAreaSelectItemData.IsUnlock = areaIsUnlock;
		furnitureAreaSelectItemData.PlacedSlotCount = areaPlacedSlotCount;
		furnitureAreaSelectItemData.MaxSlotCount = maxSlotCount;
		furnitureAreaSelectItemData.RedDotShowState = redDotShowState;
		furnitureAreaSelectItemData.OnSelected = OnAreaItemClick;
		return furnitureAreaSelectItemData;
	}

	public void RefreshAreaItem()
	{
		foreach (KeyValuePair<int, FurnitureAreaSelectItem> item in FurnitureAreaSelectItemMap)
		{
			int key = item.Key;
			FurnitureAreaSelectItem value = item.Value;
			if (AreaItemDataMap.TryGetValue(key, out IFurnitureAreaSelectItemData value2))
			{
				value.Refresh(value2);
			}
		}
	}

	public void RefreshFloorToggleState()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, UUIExtendToggle> item in FloorToggleMap)
		{
			int key = item.Key;
			item.Value.SetToggleState((EToggleState)((key == CurSelectedFloorId) ? 1 : 0), false, false, false);
		}
	}

	public void RefreshFloorAreaRootItemShowState()
	{
		GetItem(4).SetUIActive(CurSelectedFloorId == 1);
		GetItem(11).SetUIActive(CurSelectedFloorId == 2);
	}

	public void RefreshDetail()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(CurSelectedAreaId);
		if (furnitureAreaConfig.HasValue)
		{
			FurnitureModel instance = FurnitureModel.Instance;
			bool areaIsUnlock = instance.GetAreaIsUnlock(CurSelectedAreaId);
			GetItem(17).SetUIActive(!areaIsUnlock);
			GetItem(16).SetUIActive(areaIsUnlock);
			GetItem(23).SetUIActive(!areaIsUnlock);
			((ULGUIBehaviour)GetButton(21)).RootUIComp.Get().SetUIActive(areaIsUnlock);
			UUISprite sprite = GetSprite(14);
			UUISprite sprite2 = GetSprite(13);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(15);
			SpringFestivalArea value = furnitureAreaConfig.Value;
			instance2.SetLocalTextNew(text, value.AreaName);
			if (!areaIsUnlock)
			{
				((UUIItem)sprite).SetUIActive(false);
				((UUIItem)sprite2).SetUIActive(true);
				value = furnitureAreaConfig.Value;
				SetSpriteByPath(value.AreaUnFinishedSmallIcon, sprite2, setSize: false);
				GetItem(22).SetUIActive(false);
				return;
			}
			((UUIItem)sprite).SetUIActive(true);
			((UUIItem)sprite2).SetUIActive(false);
			value = furnitureAreaConfig.Value;
			SetSpriteByPath(value.AreaFinishedSmallIcon, sprite, setSize: false);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(20);
			value = furnitureAreaConfig.Value;
			instance3.SetLocalTextNew(text2, value.AreaDescription);
			int areaAtmosphere = instance.GetAreaAtmosphere(CurSelectedAreaId);
			GetText(18).SetText(areaAtmosphere.ToString(), true);
			int areaPlacedSlotCount = instance.GetAreaPlacedSlotCount(CurSelectedAreaId);
			value = furnitureAreaConfig.Value;
			int maxSlotCount = value.MaxSlotCount;
			bool flag = areaPlacedSlotCount >= maxSlotCount;
			UUIText text3 = GetText(19);
			bool flag2 = flag;
			Nullable val = ((UUIItem)text3).changeColor;
			((UUIItem)text3).SetChangeColor(flag2, ref val);
			LguiUtil.Instance.SetLocalTextNew(text3, "DIY_RegionAtmosphere_Content_1", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { areaPlacedSlotCount, maxSlotCount }));
			GetItem(22).SetUIActive(flag);
		}
	}

	public void PlayDetailSwitchAnimation()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Switch01");
	}

	private void RefreshLevelItem()
	{
		if (LevelItemData != null)
		{
			LevelItem?.Refresh(LevelItemData);
		}
	}

	public void RefreshButton()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		FurnitureModel instance = FurnitureModel.Instance;
		bool furnitureHandBookFunctionIsUnlocked = instance.GetFurnitureHandBookFunctionIsUnlocked();
		bool furnitureShopFunctionIsUnlocked = instance.GetFurnitureShopFunctionIsUnlocked();
		((ULGUIBehaviour)GetButton(24)).RootUIComp.Get().SetUIActive(furnitureShopFunctionIsUnlocked);
		((ULGUIBehaviour)GetButton(26)).RootUIComp.Get().SetUIActive(furnitureHandBookFunctionIsUnlocked);
		if (furnitureShopFunctionIsUnlocked)
		{
			GetItem(25).SetUIActive(instance.CheckFurnitureShopRedDot());
		}
		if (furnitureHandBookFunctionIsUnlocked)
		{
			GetItem(27).SetUIActive(instance.CheckFurnitureHandBookRedDot());
		}
	}

	public void RefreshFirstFloorRedDot()
	{
		UUIItem? item = GetItem(28);
		FurnitureModel instance = FurnitureModel.Instance;
		item.SetUIActive(instance.CheckFurnitureFloorRedDot(1));
	}

	public void RefreshSecondFloorRedDot()
	{
		UUIItem? item = GetItem(29);
		FurnitureModel instance = FurnitureModel.Instance;
		item.SetUIActive(instance.CheckFurnitureFloorRedDot(2));
	}

	public void RefreshFloorRedDot()
	{
		RefreshFirstFloorRedDot();
		RefreshSecondFloorRedDot();
	}

	private void OnFloorToggleClick(int floorId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		int curSelectedFloorId = CurSelectedFloorId;
		if (curSelectedFloorId != floorId)
		{
			if (FloorToggleMap.TryGetValue(curSelectedFloorId, out UUIExtendToggle value))
			{
				value.SetToggleState((EToggleState)0, false, false, false);
			}
			if (FloorToggleMap.TryGetValue(floorId, out UUIExtendToggle value2))
			{
				value2.SetToggleState((EToggleState)1, false, false, false);
			}
			SetFloorSelectedData(floorId);
			RefreshFloorAreaRootItemShowState();
			PlayFloorSwitchAnimation();
		}
	}

	private void PlayFloorSwitchAnimation()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Switch");
	}

	private void OnAreaItemClick(int areaId)
	{
		int curSelectedAreaId = CurSelectedAreaId;
		if (curSelectedAreaId == areaId)
		{
			return;
		}
		FurnitureAreaSelectItem value = null;
		FurnitureAreaSelectItemMap.TryGetValue(curSelectedAreaId, out value);
		if (AreaItemDataMap.TryGetValue(curSelectedAreaId, out IFurnitureAreaSelectItemData value2))
		{
			value2.IsSelected = false;
		}
		value?.RefreshToggleState();
		FurnitureAreaSelectItem value3 = null;
		FurnitureAreaSelectItemMap.TryGetValue(areaId, out value3);
		if (AreaItemDataMap.TryGetValue(areaId, out IFurnitureAreaSelectItemData value4))
		{
			value4.IsSelected = true;
			if (value4.RedDotShowState)
			{
				FurnitureController.Instance.SetFurnitureAreaRedDotAsRead(areaId);
				value4.RedDotShowState = false;
			}
		}
		if (value3 != null && value4 != null)
		{
			value3.RefreshToggleState();
			value3.RefreshRedDot();
			switch (value4.FloorId)
			{
			case 1:
				RefreshFirstFloorRedDot();
				break;
			case 2:
				RefreshSecondFloorRedDot();
				break;
			}
		}
		SetAreaSelectedData(areaId);
		RefreshDetail();
		PlayDetailSwitchAnimation();
	}

	private void OnCloseClick()
	{
		CloseMe();
	}

	private void OnConfirmButtonClick()
	{
		if (FurnitureModel.Instance.GetAreaIsUnlock(CurSelectedAreaId))
		{
			FurnitureDesignViewOpenData param = new FurnitureDesignViewOpenData
			{
				MapId = FurnitureModel.Instance.MapId,
				ToSelectAreaId = CurSelectedAreaId
			};
			UiManager.Instance.OpenView(EUiViewName.FurnitureDesignView, param);
		}
	}

	private void OnShopButtonClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FurnitureController.Instance.OpenFurnitureShopViewAsync();
	}

	private void OnHandBookButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.FurnitureHandBookView);
	}

	private void OnLockTipButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorAtmosphereLevelView);
	}
}
