using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class MechaPartSelectPanel : UiPanelBase
{
	private enum EComponent
	{
		LimitTipsPnl,
		PartDescText,
		BonusText,
		DiyEntranceButton,
		DiyEmptyPnl,
		EmptyText,
		DyeColorLayout,
		DyeColorItem,
		ChromaPnl,
		ChromaTexture,
		ChromaNiagara,
		JumpButton,
		PartTypeLayout,
		PartTypeItem,
		PartLoopScrollView,
		PartItem,
		BonusPnl,
		PartNameText,
		DiyRedDot,
		BlurRoot,
		LimitModelText
	}

	private const string LIMIT_MODEL_TEXT_ID = "PrefabTextItem_914083552_Text";

	private int MechaId;

	private EMechaPartType CurPartType = EMechaPartType.Head;

	private int CurPartId;

	private MechaPartRootViewModel? ViewModel;

	private Action? DiyEntranceCallback;

	private Action<EMechaPartType>? PartTypeChangeCallback;

	private Action? PreviewStateChangeCallback;

	private GenericLayout<MechaPartTypeItem, MechaPartTypeItemData>? PartTypeLayout;

	private GenericLayout<MechaDyeColorItem, MechaDyeColorItemData>? DyeColorLayout;

	private LoopScrollView<MechaPartSelectItem, MechaPartSelectItemData>? PartScrollView;

	private Action? JumpAction;

	private readonly List<MechaPartTypeItemData> PartTypeDataList = new List<MechaPartTypeItemData>();

	private readonly List<MechaDyeColorItemData> DyeColorDataList = new List<MechaDyeColorItemData>();

	private readonly List<MechaPartSelectItemData> PartDataList = new List<MechaPartSelectItemData>();

	private MechaDiyPanelSequence? PanelSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUINiagara)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIHorizontalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUILoopScrollViewComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIText)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickDiyEntrance)),
			(11, new Action(OnClickJump))
		};
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(12);
		Func<MechaPartTypeItem> gridProxyCreateFunction = CreatePartTypeItem;
		UUIItem? item = GetItem(13);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		PartTypeLayout = new GenericLayout<MechaPartTypeItem, MechaPartTypeItemData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		UUIHorizontalLayout? horizontalLayout2 = GetHorizontalLayout(6);
		Func<MechaDyeColorItem> gridProxyCreateFunction2 = CreateDyeColorItem;
		UUIItem? item2 = GetItem(7);
		AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		DyeColorLayout = new GenericLayout<MechaDyeColorItem, MechaDyeColorItemData>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((obj2 is AUIBaseActor) ? obj2 : null));
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(14);
		UUIItem? item3 = GetItem(15);
		AActor obj3 = ((item3 != null) ? ((UActorComponent)item3).GetOwner() : null);
		PartScrollView = new LoopScrollView<MechaPartSelectItem, MechaPartSelectItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((obj3 is AUIBaseActor) ? obj3 : null), CreatePartItem);
		UUIItem? item4 = GetItem(16);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		PanelSequence = new MechaDiyPanelSequence(GetRootItem());
	}

	protected override void OnBeforeShow()
	{
		PlayStartSequence();
	}

	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return PlayCloseSequenceAsync();
	}

	protected override void OnBeforeDestroy()
	{
		PanelSequence?.Clear();
		PanelSequence = null;
		PartTypeLayout = null;
		DyeColorLayout = null;
		PartScrollView = null;
		PartTypeDataList.Clear();
		DyeColorDataList.Clear();
		PartDataList.Clear();
		ViewModel = null;
		JumpAction = null;
		DiyEntranceCallback = null;
		PartTypeChangeCallback = null;
		PreviewStateChangeCallback = null;
	}

	public void SetDiyEntranceCallback(Action callback)
	{
		DiyEntranceCallback = callback;
	}

	public void SetPartTypeChangeCallback(Action<EMechaPartType> callback)
	{
		PartTypeChangeCallback = callback;
	}

	public void SetPreviewStateChangeCallback(Action callback)
	{
		PreviewStateChangeCallback = callback;
	}

	public UUIItem? GetBlurRoot()
	{
		return GetItem(19);
	}

	public void PlayStartSequence()
	{
		PanelSequence?.PlayStart();
	}

	public UniTask PlayCloseSequenceAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return PanelSequence?.PlayCloseAsync() ?? UniTask.CompletedTask;
	}

	public void RefreshByData(MechaPartRootViewModel viewModel)
	{
		ViewModel = viewModel;
		MechaId = viewModel.MechaId;
		CurPartType = viewModel.PartType;
		MechaSystemModel.Instance.MarkPartTypePartRedDotViewed(MechaId, (int)CurPartType);
		RefreshPartTypeList();
		RefreshPartList();
	}

	public void RefreshRedDot()
	{
		RefreshPartTypeList();
	}

	private void RefreshPartTypeList()
	{
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		PartTypeDataList.Clear();
		for (int i = 1; i <= 5; i++)
		{
			if (MechaSystemConfig.Instance.GetPartTypeConfig(i).HasValue)
			{
				PartTypeDataList.Add(new MechaPartTypeItemData
				{
					PartType = (EMechaPartType)i,
					EquippedPartId = suitData.GetPartId(i),
					IsSelected = (i == (int)CurPartType),
					EditTagState = ViewModel.GetPartTypePartEditTagState((EMechaPartType)i),
					HasRedDot = MechaSystemModel.Instance.HasPartTypeRedDot(MechaId, i)
				});
			}
		}
		if (PartTypeDataList.Count > 0)
		{
			List<MechaPartTypeItemData> partTypeDataList = PartTypeDataList;
			partTypeDataList[partTypeDataList.Count - 1].IsLast = true;
		}
		PartTypeLayout?.RefreshByData(PartTypeDataList);
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(MechaSystemModel.Instance.HasPartTypePaintRedDot(MechaId, (int)CurPartType));
		}
	}

	private void RefreshPartList()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int partId = suitData.GetPartId((int)CurPartType);
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		int defaultPartId = MechaSystemConfig.Instance.GetDefaultPartId(MechaId, (int)CurPartType);
		PartDataList.Clear();
		IReadOnlyList<MechaPart> partConfigListByPartType = MechaSystemConfig.Instance.GetPartConfigListByPartType((int)CurPartType);
		for (int i = 0; i < (partConfigListByPartType?.Count ?? 0); i++)
		{
			MechaPart partConfig = partConfigListByPartType[i];
			if (IsPartMatchMecha(partConfig))
			{
				bool flag = diyData.IsPartOwned(partConfig.Id);
				int conflictPartId = MechaSystemUtil.GetConflictPartId(suitData, (int)CurPartType, partConfig.Id, ViewModel.GetPreviewedPartIds());
				PartDataList.Add(new MechaPartSelectItemData
				{
					PartId = partConfig.Id,
					IsEquipped = (partConfig.Id == partId),
					IsOwned = flag,
					IsConflict = (conflictPartId != 0),
					ConflictPartId = conflictPartId,
					IsNew = (flag && InventoryModel.Instance.IsNewCommonItem(partConfig.Id)),
					IsDefault = (partConfig.Id == defaultPartId),
					HasAppliedPaint = MechaSystemUtil.HasAppliedPartPaint(suitData, partConfig.Id),
					QualityId = partConfig.QualityId
				});
			}
		}
		PartDataList.Sort(PartSelectItemComparison);
		int previewedPartId = ViewModel.GetPreviewedPartId(CurPartType);
		int num = ((previewedPartId != 0) ? previewedPartId : partId);
		int selectedIndex = GetGridIndexByPartId(num);
		CurPartId = ((selectedIndex >= 0) ? PartDataList[selectedIndex].PartId : num);
		PartScrollView?.ClearSelectInfo();
		PartScrollView?.RefreshByData(PartDataList, keepContentPosition: false, () =>
		{
			SelectGrid(selectedIndex);
		});
		RefreshPartDetail();
	}

	private int GetGridIndexByPartId(int partId)
	{
		for (int i = 0; i < PartDataList.Count; i++)
		{
			if (PartDataList[i].PartId == partId)
			{
				return i;
			}
		}
		return -1;
	}

	private void SelectGrid(int gridIndex)
	{
		if (gridIndex >= 0)
		{
			PartScrollView?.SelectGridProxy(gridIndex);
		}
	}

	private static int PartSelectItemComparison(MechaPartSelectItemData x, MechaPartSelectItemData y)
	{
		if (x.IsNew != y.IsNew)
		{
			if (!x.IsNew)
			{
				return 1;
			}
			return -1;
		}
		int partStateOrder = GetPartStateOrder(x);
		int partStateOrder2 = GetPartStateOrder(y);
		if (partStateOrder != partStateOrder2)
		{
			return partStateOrder - partStateOrder2;
		}
		if (x.QualityId != y.QualityId)
		{
			return y.QualityId - x.QualityId;
		}
		return x.PartId - y.PartId;
	}

	private static int GetPartStateOrder(MechaPartSelectItemData data)
	{
		if (!data.IsOwned)
		{
			return 2;
		}
		return data.IsConflict ? 1 : 0;
	}

	private bool IsPartMatchMecha(MechaPart partConfig)
	{
		for (int i = 0; i < partConfig.LimitModelsLength; i++)
		{
			if (partConfig.LimitModels(i) == MechaId)
			{
				return true;
			}
		}
		return partConfig.LimitModelsLength == 0;
	}

	private void RefreshPartDetail()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(CurPartId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(17);
		object obj;
		MechaPart valueOrDefault;
		if (!partConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = partConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(1);
		object obj2;
		if (!partConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = partConfig.GetValueOrDefault();
			obj2 = valueOrDefault.Desc;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		instance2.SetLocalTextNew(text2, (string?)obj2);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			int uIActive;
			if (partConfig.HasValue)
			{
				valueOrDefault = partConfig.GetValueOrDefault();
				uIActive = ((valueOrDefault.LimitModelsLength > 0) ? 1 : 0);
			}
			else
			{
				uIActive = 0;
			}
			item.SetUIActive((byte)uIActive != 0);
		}
		RefreshLimitModelText(partConfig);
		bool supportDye = RefreshDyeColorList(partConfig);
		bool hasChroma = RefreshChroma(partConfig);
		RefreshJumpButton();
		RefreshDiyEmpty(partConfig, supportDye, hasChroma);
	}

	private void RefreshLimitModelText(Nullable partConfig)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!partConfig.HasValue)
		{
			return;
		}
		MechaPart val = partConfig.GetValueOrDefault();
		if (val.LimitModelsLength > 0)
		{
			MechaSystemConfig instance = MechaSystemConfig.Instance;
			val = partConfig.Value;
			Nullable mechaModelConfig = instance.GetMechaModelConfig(val.LimitModels(0));
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(20);
			object textKey;
			if (!mechaModelConfig.HasValue)
			{
				textKey = null;
			}
			else
			{
				MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
				textKey = valueOrDefault.Name;
			}
			instance2.SetLocalTextNew(text, "PrefabTextItem_914083552_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew((string?)textKey)));
		}
	}

	private bool RefreshDyeColorList(Nullable partConfig)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		MechaPartPaintData mechaPartPaintData = ViewModel?.GetSuitData().GetPartPaint(CurPartId);
		bool flag = MechaSystemUtil.CanDyePart(MechaId, partConfig);
		DyeColorDataList.Clear();
		bool flag2 = false;
		int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
		int num = 1;
		while (flag && num <= dyeZoneCount)
		{
			MechaSystemConfig instance = MechaSystemConfig.Instance;
			MechaPart value = partConfig.Value;
			IReadOnlyList<MechaDyeColor> dyeColorConfigList = instance.GetDyeColorConfigList(value.PartTypeId, num);
			if (dyeColorConfigList != null && dyeColorConfigList.Count != 0)
			{
				int defaultZoneColorId = MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, num);
				int num2 = mechaPartPaintData?.GetZoneColor(num) ?? 0;
				if (num2 == 0)
				{
					num2 = defaultZoneColorId;
				}
				if (num2 != 0)
				{
					if (num2 != defaultZoneColorId)
					{
						flag2 = true;
					}
					DyeColorDataList.Add(new MechaDyeColorItemData
					{
						ZoneId = num,
						DyeColorId = num2
					});
				}
			}
			num++;
		}
		if (!flag2)
		{
			DyeColorDataList.Clear();
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(6);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(DyeColorDataList.Count > 0);
			}
		}
		DyeColorLayout?.RefreshByData(DyeColorDataList);
		return flag;
	}

	private bool RefreshChroma(Nullable partConfig)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = (ViewModel?.GetSuitData().GetPartPaint(CurPartId)?.GetChromaId()).GetValueOrDefault();
		bool flag = MechaSystemUtil.CanChromaPart(MechaId, partConfig) && valueOrDefault != 0;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			return false;
		}
		Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(valueOrDefault);
		object path;
		if (!chromaConfig.HasValue)
		{
			path = null;
		}
		else
		{
			MechaChroma valueOrDefault2 = chromaConfig.GetValueOrDefault();
			path = valueOrDefault2.IconTexture;
		}
		TrySetTextureByPath((string?)path, GetTexture(9));
		return true;
	}

	private void RefreshDiyEmpty(Nullable partConfig, bool supportDye, bool hasChroma)
	{
		bool flag = DyeColorDataList.Count > 0;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!flag && !hasChroma);
		}
		if (!(flag | hasChroma))
		{
			bool flag2 = MechaSystemUtil.CanChromaPart(MechaId, partConfig);
			string textStringId;
			if (!supportDye && !flag2)
			{
				textStringId = "MechaDiy_EmptyUnsupported";
			}
			else if (MechaSystemModel.Instance.GetDiyData().IsPartOwned(CurPartId))
			{
				textStringId = ((!supportDye) ? "MechaDiy_EmptyNoChroma" : "MechaDiy_EmptyNoDyeColor");
			}
			else
			{
				textStringId = "MechaDiy_EmptyUnowned";
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(5), textStringId);
		}
	}

	private void RefreshJumpButton()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		List<IGetWayItemData> list = ((CurPartId != 0 && !MechaSystemModel.Instance.GetDiyData().IsPartOwned(CurPartId)) ? InventoryModel.Instance.GetGetWayDataList(CurPartId) : null);
		object obj;
		if (list != null)
		{
			List<IGetWayItemData> list2 = list;
			obj = NoLinq.FirstOrDefault<IGetWayItemData>((IEnumerable<IGetWayItemData>)list2, (Func<IGetWayItemData, bool>)((IGetWayItemData data) => data.Type == EGetWayItemType.CanJump));
		}
		else
		{
			obj = null;
		}
		JumpAction = ((IGetWayItemData)obj)?.Function;
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(JumpAction != null);
			}
		}
	}

	private void OnClickJump()
	{
		JumpAction?.Invoke();
	}

	private void OnSelectPartType(EMechaPartType partType)
	{
		if (partType != CurPartType && ViewModel != null)
		{
			CurPartType = partType;
			ViewModel.PartType = partType;
			MechaSystemModel.Instance.MarkPartTypePartRedDotViewed(MechaId, (int)CurPartType);
			RefreshPartTypeList();
			RefreshPartList();
			PartTypeChangeCallback?.Invoke(partType);
			PreviewStateChangeCallback?.Invoke();
		}
	}

	private void OnSelectPart(int gridIndex)
	{
		if (ViewModel == null || gridIndex < 0 || gridIndex >= PartDataList.Count)
		{
			return;
		}
		MechaPartSelectItemData mechaPartSelectItemData = PartDataList[gridIndex];
		if (mechaPartSelectItemData.PartId == CurPartId)
		{
			return;
		}
		CurPartId = mechaPartSelectItemData.PartId;
		SelectGrid(gridIndex);
		if (mechaPartSelectItemData.IsOwned)
		{
			EMechaPartType partType = CurPartType;
			int prevPartId = ViewModel.GetSuitData().GetPartId((int)partType);
			MoveEquippedFlag(gridIndex);
			ViewModel.EquipPart(partType, mechaPartSelectItemData.PartId);
			if (prevPartId != mechaPartSelectItemData.PartId)
			{
				MechaSystemController.Instance.RequestChangePart(MechaId, (int)partType, mechaPartSelectItemData.PartId, (bool isSuccess) =>
				{
					OnChangePartFinish(isSuccess, partType, prevPartId);
				});
			}
		}
		else
		{
			ViewModel.PreviewPart(CurPartType, mechaPartSelectItemData.PartId);
		}
		RefreshPartTypeList();
		RefreshPartDetail();
		PreviewStateChangeCallback?.Invoke();
	}

	private void OnChangePartFinish(bool isSuccess, EMechaPartType partType, int prevPartId)
	{
		if (!isSuccess && ViewModel != null)
		{
			ViewModel.EquipPart(partType, prevPartId);
			RefreshPartTypeList();
			if (partType == CurPartType)
			{
				RefreshPartList();
			}
			PreviewStateChangeCallback?.Invoke();
		}
	}

	private void MoveEquippedFlag(int gridIndex)
	{
		for (int i = 0; i < PartDataList.Count; i++)
		{
			MechaPartSelectItemData mechaPartSelectItemData = PartDataList[i];
			bool flag = i == gridIndex;
			if (mechaPartSelectItemData.IsEquipped != flag)
			{
				mechaPartSelectItemData.IsEquipped = flag;
				PartScrollView?.RefreshGridProxy(i);
			}
		}
	}

	private void OnClickConflictPart(int partId, int conflictPartId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		ScrollingTipsController instance = ScrollingTipsController.Instance;
		object[] array = new object[2];
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		object textKey;
		MechaPart valueOrDefault;
		if (!partConfig.HasValue)
		{
			textKey = null;
		}
		else
		{
			valueOrDefault = partConfig.GetValueOrDefault();
			textKey = valueOrDefault.Name;
		}
		array[0] = new TableTextArgNew((string?)textKey);
		partConfig = MechaSystemConfig.Instance.GetPartConfig(conflictPartId);
		object textKey2;
		if (!partConfig.HasValue)
		{
			textKey2 = null;
		}
		else
		{
			valueOrDefault = partConfig.GetValueOrDefault();
			textKey2 = valueOrDefault.Name;
		}
		array[1] = new TableTextArgNew((string?)textKey2);
		instance.ShowTipsByTextId("MechaDiy_PartConflictTips", array);
	}

	private void OnClickDiyEntrance()
	{
		if (!MechaSystemUtil.CanPaintPart(MechaId, CurPartId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_EmptyUnsupported");
		}
		else if (!MechaSystemModel.Instance.GetDiyData().IsPartOwned(CurPartId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_EmptyUnowned");
		}
		else
		{
			DiyEntranceCallback?.Invoke();
		}
	}

	private MechaPartTypeItem CreatePartTypeItem()
	{
		MechaPartTypeItem mechaPartTypeItem = new MechaPartTypeItem();
		mechaPartTypeItem.SetClickCallback(OnSelectPartType);
		return mechaPartTypeItem;
	}

	private MechaDyeColorItem CreateDyeColorItem()
	{
		return new MechaDyeColorItem();
	}

	private MechaPartSelectItem CreatePartItem()
	{
		MechaPartSelectItem mechaPartSelectItem = new MechaPartSelectItem();
		mechaPartSelectItem.SetClickCallback(OnSelectPart);
		mechaPartSelectItem.SetConflictClickCallback(OnClickConflictPart);
		return mechaPartSelectItem;
	}
}
