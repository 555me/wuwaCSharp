using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoFilterPanel : PhotoDetailPanelBase
{
	private enum EComponents
	{
		ItemFilterListPanel,
		LoopScrollFilters,
		ItemFilterTemplate,
		ItemDetailAdjustPanel,
		ItemSubTabMenu,
		BtnBack,
		ScrollSubTab,
		ItemSubTabTemplate,
		ItemPointArea,
		ItemSeniorParamPanel,
		BtnResetAllSeniorParam,
		ScrollSeniorParam,
		ItemSeniorParamTemplate,
		ItemStrengthPanel,
		ItemStrengthSlider,
		ItemEmpty,
		ItemTabLockPanel,
		TextTabLockTips,
		ItemSubTabLockPanel,
		TextSubTabLockTips,
		TextFilterName
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoFilterPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoFilterPanel photoFilterPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoFilterPanel.FilterViewModel = FilterSettingController.Instance.CreatePhotoFilterViewModel();
					UUILoopScrollViewComponent? loopScrollViewComponent = photoFilterPanel.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)photoFilterPanel.GetItem(2)).GetOwner();
					photoFilterPanel.FilterScroll = new LoopScrollView<PhotoFilterSetItem, FilterSetting>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), photoFilterPanel.CreateFilterItem);
					photoFilterPanel.SubTabScroll = new GenericScrollViewNew<PhotoFilterSubTabItem, PhotoSubTab>(photoFilterPanel.GetScrollViewWithScrollbar(6), photoFilterPanel.CreateSubTabItem);
					photoFilterPanel.SeniorParamScroll = new GenericScrollViewNew<PhotoFilterSeniorSliderItem, FilterSeniorSetting>(photoFilterPanel.GetScrollViewWithScrollbar(11), photoFilterPanel.CreateSeniorParamItem);
					List<UniTask> list = new List<UniTask>();
					photoFilterPanel.PointItem = new PhotoFilterPointItem();
					photoFilterPanel.PointItem.SetViewModel(photoFilterPanel.FilterViewModel);
					list.Add(photoFilterPanel.PointItem.CreateThenShowByActorAsync(((UActorComponent)photoFilterPanel.GetItem(8)).GetOwner()));
					photoFilterPanel.StrengthSlider = new PhotoFilterStrengthSliderItem();
					photoFilterPanel.StrengthSlider.OpenParam = photoFilterPanel.FilterViewModel;
					list.Add(photoFilterPanel.StrengthSlider.CreateThenShowByActorAsync(((UActorComponent)photoFilterPanel.GetItem(14)).GetOwner()));
					list.Add(photoFilterPanel.RefreshFilterList());
					list.Add(photoFilterPanel.RefreshSubTabList());
					list.Add(photoFilterPanel.RefreshSeniorParamList());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshFilterList_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoFilterPanel _003C_003E4__this;

		private List<FilterSetting> _003CdataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoFilterPanel photoFilterPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdataList_003E5__2 = new List<FilterSetting>();
					if (photoFilterPanel.FilterViewModel != null)
					{
						_003CdataList_003E5__2.AddRange(photoFilterPanel.FilterViewModel.FilterList);
					}
					UniTask val = photoFilterPanel.FilterScroll.RefreshByDataAsync(_003CdataList_003E5__2, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshFilterList_003Ed__20>(ref val2, ref this);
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
				photoFilterPanel.OnFilterClick(_003CdataList_003E5__2.Find((FilterSetting setting) => setting.Id == MenuModel.Instance.FilterSettingIdCache));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdataList_003E5__2 = null;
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
	private struct _003CRefreshSeniorParamList_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoFilterPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoFilterPanel photoFilterPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<FilterSeniorSetting> list = new List<FilterSeniorSetting>();
					IReadOnlyList<FilterSeniorSetting> configList = ConfigFilterSeniorSettingAll.GetConfigList(true);
					if (configList != null)
					{
						list.AddRange(configList);
						list.Sort((FilterSeniorSetting a, FilterSeniorSetting b) => a.SortId - b.SortId);
					}
					UniTask val = photoFilterPanel.SeniorParamScroll.RefreshByDataAsync(list, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSeniorParamList_003Ed__23>(ref val2, ref this);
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
				photoFilterPanel.RefreshResetAllSeniorParamBtn();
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
	private struct _003CRefreshSubTabList_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoFilterPanel _003C_003E4__this;

		private List<PhotoSubTab> _003CdataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoFilterPanel photoFilterPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdataList_003E5__2 = new List<PhotoSubTab>();
					Nullable photoTabConfigByType = PhotographConfig.Instance.GetPhotoTabConfigByType(2);
					if (photoTabConfigByType.HasValue)
					{
						PhotoTab value = photoTabConfigByType.Value;
						int photoSubTabListLength = value.PhotoSubTabListLength;
						for (int i = 0; i < photoSubTabListLength; i++)
						{
							value = photoTabConfigByType.Value;
							int id = value.PhotoSubTabList(i);
							Nullable photoSubTabConfigById = PhotographConfig.Instance.GetPhotoSubTabConfigById(id);
							if (photoSubTabConfigById.HasValue)
							{
								_003CdataList_003E5__2.Add(photoSubTabConfigById.Value);
							}
						}
					}
					UniTask val = photoFilterPanel.SubTabScroll.RefreshByDataAsync(_003CdataList_003E5__2, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubTabList_003Ed__21>(ref val2, ref this);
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
				photoFilterPanel.OnSubTabClick(_003CdataList_003E5__2[0], playSwitchAnim: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdataList_003E5__2 = null;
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

	private LoopScrollView<PhotoFilterSetItem, FilterSetting>? FilterScroll;

	private FilterSettingViewModel? FilterViewModel;

	private PhotoFilterPointItem? PointItem;

	private GenericScrollViewNew<PhotoFilterSeniorSliderItem, FilterSeniorSetting>? SeniorParamScroll;

	private PhotoFilterStrengthSliderItem? StrengthSlider;

	private GenericScrollViewNew<PhotoFilterSubTabItem, PhotoSubTab>? SubTabScroll;

	private bool IsFilterListPanel = true;

	protected override int TabLockPanelIndex => 16;

	protected override int SubTabLockPanelIndex => 18;

	protected override string SubTabSwitchSequenceName => "Switch";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIScrollViewWithScrollbarComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIText)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(10, new Action(OnResetAllSenoirParamClick)),
			(5, new Action(OnBackClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnTick(float delta)
	{
		PointItem?.OnPointTick(delta);
	}

	public override void RefreshDetail()
	{
		RefreshPanel();
	}

	private void RefreshPanel()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(IsFilterListPanel);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!IsFilterListPanel);
		}
	}

	private void SetFilterListMode(bool isListMode)
	{
		IsFilterListPanel = isListMode;
		RefreshPanel();
		ViewModel.OnFilterDetailModeChanged?.Invoke(!isListMode);
	}

	[AsyncStateMachine(typeof(_003CRefreshFilterList_003Ed__20))]
	private UniTask RefreshFilterList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshFilterList_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshFilterList_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSubTabList_003Ed__21))]
	private UniTask RefreshSubTabList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubTabList_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubTabList_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowSubTabContent(EPhotoFilterSubTabType subTabType)
	{
		bool flag = subTabType == EPhotoFilterSubTabType.Point;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		PointItem?.SetPointSubTabActive(flag);
		if (flag)
		{
			PointItem?.RefreshTitle();
			PointItem?.RefreshResetBtn();
		}
		else
		{
			SeniorParamScroll.RefreshByData(new List<FilterSeniorSetting>(SeniorParamScroll.GetGenericLayout().GetDatas()), null, playGridAnim: true);
			RefreshResetAllSeniorParamBtn();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshSeniorParamList_003Ed__23))]
	private UniTask RefreshSeniorParamList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSeniorParamList_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSeniorParamList_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		FilterViewModel.OnViewDestroy();
	}

	private void OnResetAllSenoirParamClick()
	{
		FilterViewModel?.OnResetAllSeniorParamClick?.Invoke();
		SeniorParamScroll.RefreshByData(new List<FilterSeniorSetting>(SeniorParamScroll.GetGenericLayout().GetDatas()), null, playGridAnim: true);
		RefreshResetAllSeniorParamBtn();
	}

	public override void HideDetail()
	{
		if (!IsFilterListPanel)
		{
			BackToFilterListPanel();
		}
		base.HideDetail();
	}

	private void OnBackClick()
	{
		BackToFilterListPanel();
	}

	private void BackToFilterListPanel()
	{
		SetFilterListMode(isListMode: true);
		FilterScroll?.RefreshAllGridProxies();
	}

	private void OnFilterClick(FilterSetting data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		int gridIndex = Array.FindIndex(FilterViewModel.FilterList, (FilterSetting setting) => setting.Id == data.Id);
		FilterScroll.SelectGridProxy(gridIndex);
		FilterViewModel?.OnIndexChanged?.Invoke(data.Id);
		bool flag = data.Id == 1;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (!flag)
		{
			StrengthSlider?.RefreshByViewModel();
		}
		PointItem?.RefreshTitle();
		PointItem?.RefreshResetBtn();
		RefreshFilterName();
		RefreshResetAllSeniorParamBtn();
	}

	private void RefreshFilterName()
	{
		if (FilterViewModel?.FilterNameTextId != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(20), FilterViewModel.FilterNameTextId);
		}
	}

	private PhotoFilterSetItem CreateFilterItem()
	{
		return new PhotoFilterSetItem
		{
			OnFilterClick = OnFilterClick,
			OnEditClick = OnFilterEditClick
		};
	}

	private void OnFilterEditClick(FilterSetting data)
	{
		PlaySequence("Switch2");
		SetFilterListMode(isListMode: false);
	}

	private void OnSubTabClick(PhotoSubTab data, bool playSwitchAnim = true)
	{
		SubTabScroll?.GetGenericLayout()?.SelectGridProxyByKey(data.Id);
		SetSubTabId(data.Id, playSwitchAnim);
		ShowSubTabContent((EPhotoFilterSubTabType)data.Type);
	}

	private PhotoFilterSubTabItem CreateSubTabItem()
	{
		return new PhotoFilterSubTabItem
		{
			OnSubTabClick = (PhotoSubTab data) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				OnSubTabClick(data);
			}
		};
	}

	private PhotoFilterSeniorSliderItem CreateSeniorParamItem()
	{
		return new PhotoFilterSeniorSliderItem
		{
			ParentViewModel = FilterViewModel,
			OnParamValueChanged = RefreshResetAllSeniorParamBtn
		};
	}

	private void RefreshResetAllSeniorParamBtn()
	{
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(FilterSettingController.Instance.IsAnySeniorParamChanged());
		}
	}
}
