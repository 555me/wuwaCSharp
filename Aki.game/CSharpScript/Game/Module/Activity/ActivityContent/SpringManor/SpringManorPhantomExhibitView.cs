using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorPhantomExhibitView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class Params
	{
		public required int TargetPhantomExhibitEntity;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaptionAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorPhantomExhibitView _003C_003E4__this;

		private PopupCaptionItem _003Ccaption_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorPhantomExhibitView springManorPhantomExhibitView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				UUIItem item = springManorPhantomExhibitView.GetItem(0);
				if (item != null)
				{
					_003Ccaption_003E5__2 = new PopupCaptionItem();
					UniTask val2 = _003Ccaption_003E5__2.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaptionAsync_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				goto end_IL_000e;
				IL_0092:
				val.GetResult();
				_003Ccaption_003E5__2.SetCloseCallBack(springManorPhantomExhibitView.OnClickCloseBtn);
				_003Ccaption_003E5__2.SetHelpCallBack(() =>
				{
					HelpController.Instance.OpenHelpById(497);
				});
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccaption_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccaption_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorPhantomExhibitView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorPhantomExhibitView springManorPhantomExhibitView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UiCameraModel.Instance.DisablePlayerActor();
					Params obj = springManorPhantomExhibitView.OpenParam as Params;
					springManorPhantomExhibitView.EntityId = obj.TargetPhantomExhibitEntity;
					UniTask val = springManorPhantomExhibitView.InitCaptionAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				UUIItem item = springManorPhantomExhibitView.GetItem(7);
				if (item != null)
				{
					springManorPhantomExhibitView.PlaceButtonItem = new ButtonItem(item);
					springManorPhantomExhibitView.PlaceButtonItem.SetFunction(springManorPhantomExhibitView.OnClickBtnPlace);
				}
				SceneItemExhibitComponent exhibitComponent = springManorPhantomExhibitView.GetExhibitComponent(springManorPhantomExhibitView.EntityId.Value);
				if (exhibitComponent != null)
				{
					Nullable size = springManorPhantomExhibitView.GetSize();
					springManorPhantomExhibitView.OriginItemId = exhibitComponent.GetItemId();
					springManorPhantomExhibitView.PlacedPhantomId = springManorPhantomExhibitView.OriginItemId;
					springManorPhantomExhibitView.PreviewPhantomId = springManorPhantomExhibitView.PlacedPhantomId;
					springManorPhantomExhibitView.PhantomBodySize = ((!size.HasValue) ? 1 : springManorPhantomExhibitView.phantomExhibitBodySizeRecord[size.Value]);
					springManorPhantomExhibitView.InitPhantomScrollView();
					springManorPhantomExhibitView.InitFilterSortEntrance();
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

	private LoopScrollView<SpringManorPhantomExhibitGrid, SpringManorPhantomDisplayItem>? PhantomScrollView;

	private List<SpringManorPhantomDisplayItem> PhantomGridDataSource = new List<SpringManorPhantomDisplayItem>();

	private FilterSortEntrance<int>? FilterSortComponent;

	private int? CurrentSelectedPhantomId;

	private int? PreviewPhantomId;

	private int? PlacedPhantomId;

	private int PhantomBodySize = 1;

	private int? EntityId;

	private int OriginItemId;

	private ButtonItem? PlaceButtonItem;

	private readonly Dictionary<EPhantomExhibitSizeType, int> phantomExhibitBodySizeRecord = new Dictionary<EPhantomExhibitSizeType, int>
	{
		{
			(EPhantomExhibitSizeType)0,
			1
		},
		{
			(EPhantomExhibitSizeType)1,
			2
		},
		{
			(EPhantomExhibitSizeType)2,
			3
		}
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickBtnRemove)) };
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

	protected override void OnBeforeShow()
	{
		RefreshPhantomList();
	}

	protected override void OnBeforeDestroy()
	{
		UiCameraModel.Instance.EnablePlayerActor();
		FilterSortComponent?.ClearData(EFilterSortGroupId.MonsterHandBook);
	}

	private void InitPhantomScrollView()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(2);
		UUIItem? item = GetItem(3);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (loopScrollViewComponent != null && val != null)
		{
			PhantomScrollView = new LoopScrollView<SpringManorPhantomExhibitGrid, SpringManorPhantomDisplayItem>(loopScrollViewComponent, val, CreatePhantomGrid);
		}
	}

	private SpringManorPhantomExhibitGrid CreatePhantomGrid()
	{
		return new SpringManorPhantomExhibitGrid
		{
			OnToggleClick = OnPhantomGridSelected
		};
	}

	private void InitFilterSortEntrance()
	{
		UUIItem item = GetItem(4);
		if (item != null)
		{
			FilterSortComponent = new FilterSortEntrance<int>(item, OnFilterSortRefresh);
		}
	}

	private void RefreshPhantomList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ExhibitPhantom> phantomExtraConfigByBodySize = SpringManorConfig.Instance.GetPhantomExtraConfigByBodySize(PhantomBodySize);
		List<int> list = new List<int>();
		foreach (ExhibitPhantom item in phantomExtraConfigByBodySize)
		{
			ExhibitPhantom current = item;
			if (CalabashModel.Instance.CheckCalabashMonsterUnlocked(current.Id))
			{
				Nullable val = HandBookConfig.Instance?.GetMonsterHandBookConfigByMonsterId(current.Id);
				if (val.HasValue)
				{
					MonsterHandBook value = val.Value;
					list.Add(value.Id);
				}
			}
		}
		if (FilterSortComponent != null)
		{
			FilterSortComponent.UpdateData(EFilterSortGroupId.SpringManorPhantomExhibit, list);
		}
		else
		{
			UpdatePhantomGridDataSource(list);
		}
	}

	private void UpdatePhantomGridDataSource(List<int> handbookIdList)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		bool flag = handbookIdList.Count > 0;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		SpringManorPhantomDisplayItem springManorPhantomDisplayItem = null;
		List<SpringManorPhantomDisplayItem> list = new List<SpringManorPhantomDisplayItem>();
		foreach (int handbookId in handbookIdList)
		{
			Nullable val = HandBookConfig.Instance?.GetMonsterHandBookConfigById(handbookId);
			if (!val.HasValue)
			{
				continue;
			}
			PhantomBattleConfig instance = PhantomBattleConfig.Instance;
			MonsterHandBook value = val.Value;
			IReadOnlyList<PhantomItem> phantomItemByMonsterId = instance.GetPhantomItemByMonsterId(value.MonsterId);
			if (phantomItemByMonsterId != null && phantomItemByMonsterId.Count != 0)
			{
				PhantomItem val2 = phantomItemByMonsterId[0];
				bool flag2 = PlacedPhantomId == val2.ItemId;
				SpringManorPhantomDisplayItem springManorPhantomDisplayItem2 = new SpringManorPhantomDisplayItem
				{
					PhantomId = val2.ItemId,
					IsSelected = flag2
				};
				if (flag2)
				{
					springManorPhantomDisplayItem = springManorPhantomDisplayItem2;
				}
				else
				{
					list.Add(springManorPhantomDisplayItem2);
				}
			}
		}
		if (springManorPhantomDisplayItem != null)
		{
			PhantomGridDataSource = new List<SpringManorPhantomDisplayItem> { springManorPhantomDisplayItem };
			PhantomGridDataSource.AddRange(list);
		}
		else
		{
			PhantomGridDataSource = list;
		}
		PhantomScrollView.RefreshByData(PhantomGridDataSource, keepContentPosition: false, null, playGridAnim: true);
		if (flag && PhantomGridDataSource.Count > 0)
		{
			int num = 0;
			PhantomScrollView.ScrollToGridIndex(num, playGridAnim: false);
			PhantomScrollView.SelectGridProxy(num);
			CurrentSelectedPhantomId = PhantomGridDataSource[num]?.PhantomId;
			PreviewPhantomSelection(CurrentSelectedPhantomId.Value);
		}
		else
		{
			PhantomScrollView.DeselectCurrentGridProxy();
			CurrentSelectedPhantomId = null;
		}
		RefreshOperationButtonState();
	}

	private void OnFilterSortRefresh(List<int> list, bool isOutSideChange, EFilterSortType operationType)
	{
		UpdatePhantomGridDataSource(list);
	}

	private void OnPhantomGridSelected(int phantomId, int gridIndex)
	{
		CurrentSelectedPhantomId = phantomId;
		PreviewPhantomSelection(phantomId);
		RefreshOperationButtonState();
		PhantomScrollView?.SelectGridProxy(gridIndex);
	}

	private void RefreshOperationButtonState()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		bool hasValue = CurrentSelectedPhantomId.HasValue;
		bool flag = hasValue && PlacedPhantomId.HasValue && PlacedPhantomId == CurrentSelectedPhantomId;
		PlaceButtonItem?.SetUiActive(hasValue && !flag);
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(hasValue & flag);
			}
		}
		int num;
		if (!flag)
		{
			int? placedPhantomId = PlacedPhantomId;
			num = ((placedPhantomId.HasValue && placedPhantomId.GetValueOrDefault() != 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		if (PlaceButtonItem != null)
		{
			if (flag2)
			{
				PlaceButtonItem.SetShowText("Text_PhantomExhibitionReplace_Text");
			}
			else
			{
				PlaceButtonItem.SetShowText("Text_PhantomExhibitionEquip_Text");
			}
		}
	}

	private void UpdatePhantomSelectionState(int phantomId, bool isSelected)
	{
		for (int i = 0; i < PhantomGridDataSource.Count; i++)
		{
			SpringManorPhantomDisplayItem springManorPhantomDisplayItem = PhantomGridDataSource[i];
			if (springManorPhantomDisplayItem != null && springManorPhantomDisplayItem.PhantomId == phantomId)
			{
				springManorPhantomDisplayItem.IsSelected = isSelected;
				PhantomScrollView?.RefreshGridProxy(i);
				break;
			}
		}
	}

	private void PreviewPhantomSelection(int phantomId)
	{
		if (EntityId.HasValue)
		{
			PreviewPhantomId = phantomId;
			RefreshSceneItemExhibit(EntityId.Value, phantomId);
		}
	}

	[AsyncStateMachine(typeof(_003CInitCaptionAsync_003Ed__27))]
	private UniTask InitCaptionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaptionAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaptionAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool RefreshSceneItemExhibit(int entityId, int itemId)
	{
		SceneItemExhibitComponent exhibitComponent = GetExhibitComponent(entityId);
		if (exhibitComponent == null)
		{
			return false;
		}
		if (itemId == 0)
		{
			GetExhibitComponent(entityId)?.HideSkeletalMeshComponent();
		}
		else
		{
			exhibitComponent.RefreshSkeletalMeshComponent(itemId);
		}
		return true;
	}

	private List<EntityItemBundleInfo> BuildPhantomBundleInfos(int? phantomId = null)
	{
		int? num = phantomId ?? PlacedPhantomId;
		if (!EntityId.HasValue || !num.HasValue)
		{
			return new List<EntityItemBundleInfo>();
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId.Value);
		if (entityById == null)
		{
			return new List<EntityItemBundleInfo>();
		}
		int value = num.Value;
		EntityItemBundleInfo val = EntityItemBundleInfo.Create();
		val.EntityId = MathUtils.Instance.NumberToLong(entityById.CreatureDataId);
		val.ItemId = value;
		return new List<EntityItemBundleInfo> { val };
	}

	private Nullable GetSize()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		IExhibitItemType? obj = GetExhibitComponent(EntityId.Value)?.GetExhibitConfig();
		IExhibitItemType? obj2 = ((obj is IPhantomExhibitConfig) ? obj : null);
		if (obj2 == null)
		{
			return null;
		}
		return ((IPhantomExhibitConfig)obj2).PhantomSize;
	}

	private SceneItemExhibitComponent? GetExhibitComponent(int entityId)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById == null)
		{
			return null;
		}
		SceneItemExhibitComponent component = ((Entity)entityById.Entity).GetComponent<SceneItemExhibitComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)59, $"刷新场景物品展示模型失败，PbDataId: {entityId}，Entity没有ActorComponent", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return component;
	}

	private void SaveIfChange()
	{
		int valueOrDefault = PlacedPhantomId.GetValueOrDefault();
		if (valueOrDefault != OriginItemId)
		{
			List<EntityItemBundleInfo> bundleInfos = BuildPhantomBundleInfos(valueOrDefault);
			SpringManorController.Instance.RequestExhibitionSave(bundleInfos);
		}
	}

	private void OnClickCloseBtn()
	{
		int valueOrDefault = PreviewPhantomId.GetValueOrDefault();
		int valueOrDefault2 = PlacedPhantomId.GetValueOrDefault();
		if (valueOrDefault == valueOrDefault2)
		{
			SaveIfChange();
			CloseMe();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SpringManorPhantomExhibitConfirm);
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			PreviewPhantomId = PlacedPhantomId;
			if (EntityId.HasValue)
			{
				RefreshSceneItemExhibit(EntityId.Value, PlacedPhantomId.GetValueOrDefault());
			}
			SaveIfChange();
			CloseMe();
		});
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			PlacedPhantomId = PreviewPhantomId;
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomDisplayUpdated_Tips");
			SaveIfChange();
			CloseMe();
		});
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickBtnPlace(int _)
	{
		if (CurrentSelectedPhantomId.HasValue && PlacedPhantomId != CurrentSelectedPhantomId)
		{
			if (PlacedPhantomId.HasValue)
			{
				UpdatePhantomSelectionState(PlacedPhantomId.Value, isSelected: false);
			}
			PlacedPhantomId = CurrentSelectedPhantomId;
			UpdatePhantomSelectionState(CurrentSelectedPhantomId.Value, isSelected: true);
			PreviewPhantomSelection(PlacedPhantomId.Value);
			RefreshOperationButtonState();
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomDisplayUpdated_Tips");
		}
	}

	private void OnClickBtnRemove()
	{
		if (CurrentSelectedPhantomId.HasValue && PlacedPhantomId == CurrentSelectedPhantomId)
		{
			PlacedPhantomId = null;
			PreviewPhantomId = null;
			UpdatePhantomSelectionState(CurrentSelectedPhantomId.Value, isSelected: false);
			GetExhibitComponent(EntityId.Value)?.HideSkeletalMeshComponent();
			RefreshOperationButtonState();
		}
	}
}
