using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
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
		LimitModelText,
		SavePresetBtn,
		AccessText,
		EditTagPnl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshJumpButton_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartSelectPanel _003C_003E4__this;

		private List<IGetWayItemData> _003CgetWayDataList_003E5__2;

		private bool _003ChasAny_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPartSelectPanel mechaPartSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaPartSelectPanel.JumpAction = null;
					bool flag = mechaPartSelectPanel.CurPartId != 0 && !MechaSystemModel.Instance.GetDiyData().IsPartOwned(mechaPartSelectPanel.CurPartId);
					_003CgetWayDataList_003E5__2 = (flag ? InventoryModel.Instance.GetGetWayDataList(mechaPartSelectPanel.CurPartId) : null);
					_003ChasAny_003E5__3 = _003CgetWayDataList_003E5__2 != null && _003CgetWayDataList_003E5__2.Count > 0;
					if (!_003ChasAny_003E5__3)
					{
						goto IL_0137;
					}
					List<int> list = new List<int>();
					List<IGetWayItemData>.Enumerator enumerator = _003CgetWayDataList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IGetWayItemData current = enumerator.Current;
							list.Add(current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = SkipInterfaceModel.Instance.PreloadResolvedAccessPathIds(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshJumpButton_003Ed__53>(ref val2, ref this);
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
				goto IL_0137;
				IL_0137:
				UUIButtonComponent? button = mechaPartSelectPanel.GetButton(11);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(_003ChasAny_003E5__3);
					}
				}
				IGetWayItemData getWayItemData = null;
				if (_003ChasAny_003E5__3)
				{
					List<IGetWayItemData>.Enumerator enumerator = _003CgetWayDataList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IGetWayItemData current2 = enumerator.Current;
							int? resolvedAccessPathId = SkipInterfaceModel.Instance.GetResolvedAccessPathId(current2.Id);
							Nullable configById = GetWayConfig.Instance.GetConfigById(resolvedAccessPathId ?? current2.Id);
							int num2;
							if (configById.HasValue)
							{
								AccessPath value = configById.Value;
								num2 = ((value.Type == 2) ? 1 : 0);
							}
							else
							{
								num2 = 0;
							}
							if (getWayItemData == null)
							{
								getWayItemData = current2;
							}
							if (num2 != 0)
							{
								getWayItemData = current2;
								mechaPartSelectPanel.JumpAction = current2.Function;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UUIButtonComponent? button2 = mechaPartSelectPanel.GetButton(11);
					if (button2 != null)
					{
						((UUISelectableComponent)button2).SetSelfInteractive(mechaPartSelectPanel.JumpAction != null);
					}
				}
				UUIText text = mechaPartSelectPanel.GetText(22);
				bool flag2 = !string.IsNullOrEmpty(getWayItemData?.Text);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(flag2);
				}
				if (flag2)
				{
					LguiUtil.Instance.SetLocalTextNew(text, getWayItemData.Text);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgetWayDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgetWayDataList_003E5__2 = null;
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

	private const string LIMIT_MODEL_TEXT_ID = "PrefabTextItem_914083552_Text";

	private int MechaId;

	private EMechaPartType CurPartType = EMechaPartType.Head;

	private int CurPartId;

	private MechaPartRootViewModel? ViewModel;

	private Action? DiyEntranceCallback;

	private Action<EMechaPartType>? PartTypeChangeCallback;

	private Action? PreviewStateChangeCallback;

	private Action? SaveCallback;

	private Action<Action>? JumpCallback;

	private GenericLayout<MechaPartTypeItem, MechaPartTypeItemData>? PartTypeLayout;

	private GenericLayout<MechaDyeColorItem, MechaDyeColorItemData>? DyeColorLayout;

	private LoopScrollView<MechaPartSelectItem, MechaPartSelectItemData>? PartScrollView;

	private Action? JumpAction;

	private readonly List<MechaPartTypeItemData> PartTypeDataList = new List<MechaPartTypeItemData>();

	private readonly List<MechaDyeColorItemData> DyeColorDataList = new List<MechaDyeColorItemData>();

	private readonly List<MechaPartSelectItemData> PartDataList = new List<MechaPartSelectItemData>();

	private readonly HashSet<int> NewUnlockPartIds = new HashSet<int>();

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
			(20, typeof(UUIText)),
			(21, typeof(UUIButtonComponent)),
			(22, typeof(UUIText)),
			(23, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickDiyEntrance)),
			(11, new Action(OnClickJump)),
			(21, new Action(OnClickSave))
		};
	}

	protected override void OnStart()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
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
		UUIButtonComponent? button = GetButton(21);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		if (button != null)
		{
			((UUISelectableComponent)button).SetCanClickWhenDisable(true);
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
		NewUnlockPartIds.Clear();
		ViewModel = null;
		JumpAction = null;
		DiyEntranceCallback = null;
		PartTypeChangeCallback = null;
		PreviewStateChangeCallback = null;
		SaveCallback = null;
		JumpCallback = null;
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

	public void SetSaveCallback(Action callback)
	{
		SaveCallback = callback;
	}

	public void SetJumpCallback(Action<Action> callback)
	{
		JumpCallback = callback;
	}

	public void RefreshSaveButton(bool canSave)
	{
		UUIButtonComponent? button = GetButton(21);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(canSave);
		}
	}

	public void RefreshEditTagState()
	{
		RefreshPartTypeList();
		RefreshPaintEditTag();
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
		NewUnlockPartIds.UnionWith(MechaSystemModel.Instance.MarkPartTypePartRedDotViewed(MechaId, (int)CurPartType));
		RefreshPartTypeList();
		RefreshPartList(rebuild: true);
	}

	public void RefreshOnShow()
	{
		if (ViewModel != null)
		{
			NewUnlockPartIds.UnionWith(MechaSystemModel.Instance.MarkPartTypePartRedDotViewed(MechaId, (int)CurPartType));
			RefreshPartTypeList();
			RefreshPartList();
		}
	}

	public void RefreshRedDot()
	{
		RefreshPartTypeList();
	}

	private void RefreshPartTypeList(bool rebuild = false)
	{
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		List<MechaPartTypeItemData> list = new List<MechaPartTypeItemData>();
		for (int i = 1; i <= 5; i++)
		{
			if (MechaSystemConfig.Instance.GetPartTypeConfig(i).HasValue)
			{
				list.Add(new MechaPartTypeItemData
				{
					PartType = (EMechaPartType)i,
					EquippedPartId = suitData.GetPartId(i),
					IsSelected = (i == (int)CurPartType),
					EditTagState = ViewModel.GetPartTypePartEditTagState((EMechaPartType)i),
					HasRedDot = (MechaSystemModel.Instance.HasPartTypePartRedDot(MechaId, i) || HasPartTypePaintRedDot((EMechaPartType)i))
				});
			}
		}
		if (list.Count > 0)
		{
			list[list.Count - 1].IsLast = true;
		}
		MechaSystemUtil.RefreshLayoutData(PartTypeLayout, PartTypeDataList, list, rebuild, (MechaPartTypeItemData left, MechaPartTypeItemData right) => left.IsSameItem(right), (MechaPartTypeItemData left, MechaPartTypeItemData right) =>
		{
			left.CopyFrom(right);
		});
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(HasPartTypePaintRedDot(CurPartType));
		}
	}

	private bool HasPartTypePaintRedDot(EMechaPartType partType)
	{
		if (ViewModel != null && ViewModel.IsPartTypeOwned(partType))
		{
			return MechaSystemModel.Instance.HasPartTypePaintRedDot(MechaId, (int)partType, ViewModel.GetSuitData().GetPartId((int)partType));
		}
		return false;
	}

	private void RefreshPartList(bool rebuild = false)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int partId = suitData.GetPartId((int)CurPartType);
		int num = (ViewModel.IsPartTypeOwned(CurPartType) ? partId : ViewModel.GetSavedSuitData().GetPartId((int)CurPartType));
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		int defaultPartId = MechaSystemConfig.Instance.GetDefaultPartId(MechaId, (int)CurPartType);
		List<MechaPartSelectItemData> list = new List<MechaPartSelectItemData>();
		IReadOnlyList<MechaPart> partConfigListByPartType = MechaSystemConfig.Instance.GetPartConfigListByPartType((int)CurPartType);
		for (int i = 0; i < (partConfigListByPartType?.Count ?? 0); i++)
		{
			MechaPart partConfig = partConfigListByPartType[i];
			if (IsPartMatchMecha(partConfig))
			{
				bool flag = diyData.IsPartOwned(partConfig.Id);
				int conflictPartId = MechaSystemUtil.GetConflictPartId(suitData, (int)CurPartType, partConfig.Id);
				list.Add(new MechaPartSelectItemData
				{
					PartId = partConfig.Id,
					IsEquipped = (partConfig.Id == num),
					IsOwned = flag,
					IsConflict = (conflictPartId != 0),
					ConflictPartId = conflictPartId,
					IsNew = (flag && InventoryModel.Instance.IsNewCommonItem(partConfig.Id)),
					IsNewUnlock = (flag && NewUnlockPartIds.Contains(partConfig.Id)),
					IsDefault = (partConfig.Id == defaultPartId),
					HasAppliedPaint = MechaSystemUtil.HasAppliedPartPaint(suitData, partConfig.Id),
					HasAppliedChroma = MechaSystemUtil.HasAppliedPartChroma(suitData, partConfig.Id),
					HasAppliedDye = MechaSystemUtil.HasAppliedPartDye(suitData, partConfig.Id),
					QualityId = partConfig.QualityId
				});
			}
		}
		list.Sort(PartSelectItemComparison);
		if (!rebuild && PartScrollView != null && IsSamePartList(PartDataList, list))
		{
			for (int j = 0; j < PartDataList.Count; j++)
			{
				PartDataList[j].CopyFrom(list[j]);
			}
			PartScrollView.RefreshAllGridProxies();
			RefreshPartDetail();
			return;
		}
		PartDataList.Clear();
		PartDataList.AddRange(list);
		int selectedIndex = GetGridIndexByPartId(partId);
		CurPartId = ((selectedIndex >= 0) ? PartDataList[selectedIndex].PartId : partId);
		PartScrollView?.ClearSelectInfo();
		PartScrollView?.RefreshByData(PartDataList, keepContentPosition: false, () =>
		{
			SelectGrid(selectedIndex);
		});
		RefreshPartDetail();
	}

	private static bool IsSamePartList(List<MechaPartSelectItemData> currentList, List<MechaPartSelectItemData> newList)
	{
		if (currentList.Count != newList.Count)
		{
			return false;
		}
		for (int i = 0; i < currentList.Count; i++)
		{
			if (currentList[i].PartId != newList[i].PartId)
			{
				return false;
			}
		}
		return true;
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
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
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
		UniTaskExtensions.Forget(RefreshJumpButton());
		RefreshDiyEmpty(partConfig, supportDye, hasChroma);
		RefreshPaintEditTag();
	}

	private void RefreshPaintEditTag()
	{
		UUIItem? item = GetItem(23);
		if (item != null)
		{
			item.SetUIActive(ViewModel?.IsPartPaintChanged(CurPartId) ?? false);
		}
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
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		MechaPartPaintData mechaPartPaintData = ViewModel?.GetSuitData().GetPartPaint(CurPartId);
		bool flag = MechaSystemUtil.CanDyePart(MechaId, partConfig);
		List<MechaDyeColorItemData> list = new List<MechaDyeColorItemData>();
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
					list.Add(new MechaDyeColorItemData
					{
						ZoneId = num,
						DyeColorId = num2,
						IsDefault = (num2 == defaultZoneColorId)
					});
				}
			}
			num++;
		}
		if (!flag2)
		{
			list.Clear();
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(6);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(list.Count > 0);
			}
		}
		MechaSystemUtil.RefreshLayoutData(DyeColorLayout, DyeColorDataList, list, rebuild: false, (MechaDyeColorItemData left, MechaDyeColorItemData right) => left.IsSameItem(right), (MechaDyeColorItemData left, MechaDyeColorItemData right) =>
		{
			left.CopyFrom(right);
		});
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

	[AsyncStateMachine(typeof(_003CRefreshJumpButton_003Ed__53))]
	private UniTask RefreshJumpButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshJumpButton_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshJumpButton_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickJump()
	{
		if (JumpAction != null)
		{
			if (JumpCallback != null)
			{
				JumpCallback(JumpAction);
			}
			else
			{
				JumpAction();
			}
		}
	}

	private void OnClickSave()
	{
		SaveCallback?.Invoke();
	}

	private void OnSelectPartType(EMechaPartType partType)
	{
		if (partType != CurPartType && ViewModel != null)
		{
			CurPartType = partType;
			ViewModel.PartType = partType;
			NewUnlockPartIds.UnionWith(MechaSystemModel.Instance.MarkPartTypePartRedDotViewed(MechaId, (int)CurPartType));
			RefreshPartTypeList();
			RefreshPartList(rebuild: true);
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
		if (mechaPartSelectItemData.PartId != CurPartId)
		{
			CurPartId = mechaPartSelectItemData.PartId;
			SelectGrid(gridIndex);
			if (mechaPartSelectItemData.IsOwned)
			{
				MoveEquippedFlag(gridIndex);
			}
			ViewModel.SetPart(CurPartType, mechaPartSelectItemData.PartId);
			RefreshPartTypeList();
			RefreshPartDetail();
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
		mechaPartSelectItem.SetUnlockAnimPlayedCallback(OnPartUnlockAnimPlayed);
		return mechaPartSelectItem;
	}

	private void OnPartUnlockAnimPlayed(int partId)
	{
		NewUnlockPartIds.Remove(partId);
		int gridIndexByPartId = GetGridIndexByPartId(partId);
		if (gridIndexByPartId >= 0)
		{
			PartDataList[gridIndexByPartId].IsNewUnlock = false;
		}
	}
}
