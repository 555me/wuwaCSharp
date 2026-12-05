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

public class PhotoDecorationPanel : PhotoDetailPanelBase
{
	private enum EComponents
	{
		ItemTabMenu,
		LoopScrollDeco,
		ItemDecoTemplate,
		ItemImmersiveModePanel,
		ToggleImmersiveMode,
		ItemTabLockPanel,
		TextTabLockTips,
		ItemSubTabLockPanel,
		TextSubTabLockTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoDecorationPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoDecorationPanel CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012f;
					}
					CS_0024_003C_003E8__locals12.TabMenuPanel = new PhotoSubTabPanel();
					CS_0024_003C_003E8__locals12.TabMenuPanel.OnSubTabClick = (PhotoSubTab data) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						CS_0024_003C_003E8__locals12.OnSubTabClick(data);
					};
					val2 = CS_0024_003C_003E8__locals12.TabMenuPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals12.GetLoopScrollViewComponent(1);
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(2)).GetOwner();
				CS_0024_003C_003E8__locals12.DecoScroll = new LoopScrollView<PhotoDecoItem, PhotoDecoData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals12.CreateDecoItem);
				val2 = CS_0024_003C_003E8__locals12.RefreshSubTabList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_012f;
				IL_012f:
				val.GetResult();
				PhotoMainViewModel viewModel = CS_0024_003C_003E8__locals12.ViewModel;
				viewModel.OnStickerRemoved = (Action)Delegate.Combine(viewModel.OnStickerRemoved, new Action(CS_0024_003C_003E8__locals12.OnStickerRemoved));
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
	private struct _003CRefreshDecoList_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EPhotoDecorationSubTabType subTabType;

		public PhotoDecorationPanel _003C_003E4__this;

		private bool _003CisFrame_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoDecorationPanel photoDecorationPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CisFrame_003E5__2 = subTabType == EPhotoDecorationSubTabType.Frame;
					photoDecorationPanel.DecoDataList = (_003CisFrame_003E5__2 ? photoDecorationPanel.GetFrameDataList() : photoDecorationPanel.GetStickerDataList());
					photoDecorationPanel.DecoScroll.ClearSelectInfo();
					UniTask val = photoDecorationPanel.DecoScroll.RefreshByDataAsync(photoDecorationPanel.DecoDataList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDecoList_003Ed__17>(ref val2, ref this);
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
				if (_003CisFrame_003E5__2)
				{
					photoDecorationPanel.SelectCurrentFrame();
				}
				else
				{
					photoDecorationPanel.SelectCurrentSticker();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshSubTabList_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoDecorationPanel _003C_003E4__this;

		private List<PhotoSubTab> _003CdataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoDecorationPanel photoDecorationPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdataList_003E5__2 = new List<PhotoSubTab>();
					Nullable photoTabConfigByType = PhotographConfig.Instance.GetPhotoTabConfigByType(6);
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
					UniTask val = photoDecorationPanel.TabMenuPanel.RefreshByDataAsync(_003CdataList_003E5__2, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubTabList_003Ed__15>(ref val2, ref this);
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
				if (_003CdataList_003E5__2.Count > 0)
				{
					photoDecorationPanel.OnSubTabClick(_003CdataList_003E5__2[0], playSwitchAnim: false);
				}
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

	private PhotoSubTabPanel? TabMenuPanel;

	private LoopScrollView<PhotoDecoItem, PhotoDecoData>? DecoScroll;

	private List<PhotoDecoData> DecoDataList = new List<PhotoDecoData>();

	private List<PhotoDecoData>? FrameDataCache;

	private List<PhotoDecoData>? StickerDataCache;

	private bool IsStickerSubTab;

	protected override int TabLockPanelIndex => 5;

	protected override int SubTabLockPanelIndex => 7;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action<EToggleState>(OnImmersiveModeChanged)) };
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

	protected override void OnBeforeDestroy()
	{
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnStickerRemoved = (Action)Delegate.Remove(viewModel.OnStickerRemoved, new Action(OnStickerRemoved));
		base.OnBeforeDestroy();
	}

	private void OnStickerRemoved()
	{
		if (IsStickerSubTab)
		{
			SelectDefaultSticker();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshSubTabList_003Ed__15))]
	private UniTask RefreshSubTabList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubTabList_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubTabList_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSubTabClick(PhotoSubTab data, bool playSwitchAnim = true)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		TabMenuPanel?.SelectByKey(data.Id);
		SetSubTabId(data.Id, playSwitchAnim);
		EPhotoDecorationSubTabType type = (EPhotoDecorationSubTabType)data.Type;
		IsStickerSubTab = type == EPhotoDecorationSubTabType.Sticker;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(IsStickerSubTab);
		}
		UniTaskExtensions.Forget(RefreshDecoList(type));
	}

	[AsyncStateMachine(typeof(_003CRefreshDecoList_003Ed__17))]
	private UniTask RefreshDecoList(EPhotoDecorationSubTabType subTabType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDecoList_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.subTabType = subTabType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDecoList_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectCurrentFrame()
	{
		int currentFrameId = ViewModel.CurrentFrameId;
		for (int i = 0; i < DecoDataList.Count; i++)
		{
			if (DecoDataList[i].Id == currentFrameId)
			{
				DecoScroll?.SelectGridProxy(i);
				break;
			}
		}
	}

	private void SelectCurrentSticker()
	{
		int currentStickerId = ViewModel.CurrentStickerId;
		if (currentStickerId > 0)
		{
			for (int i = 0; i < DecoDataList.Count; i++)
			{
				if (DecoDataList[i].Id == currentStickerId)
				{
					DecoScroll?.SelectGridProxy(i);
					return;
				}
			}
		}
		SelectDefaultSticker();
	}

	private void SelectDefaultSticker()
	{
		for (int i = 0; i < DecoDataList.Count; i++)
		{
			if (DecoDataList[i].IsDefault)
			{
				DecoScroll?.SelectGridProxy(i);
				break;
			}
		}
	}

	private List<PhotoDecoData> GetFrameDataList()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (FrameDataCache != null)
		{
			return FrameDataCache;
		}
		FrameDataCache = new List<PhotoDecoData>();
		IReadOnlyList<PhotoFrame> configList = ConfigPhotoFrameAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (PhotoFrame item in configList)
			{
				FrameDataCache.Add(PhotoDecoData.FromFrame(item));
			}
		}
		return FrameDataCache;
	}

	private List<PhotoDecoData> GetStickerDataList()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (StickerDataCache != null)
		{
			return StickerDataCache;
		}
		StickerDataCache = new List<PhotoDecoData>();
		IReadOnlyList<PhotoSticker> configList = ConfigPhotoStickerAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (PhotoSticker item in configList)
			{
				StickerDataCache.Add(PhotoDecoData.FromSticker(item));
			}
		}
		return StickerDataCache;
	}

	private void OnDecoClick(int gridIndex)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (gridIndex < 0 || gridIndex >= DecoDataList.Count)
		{
			return;
		}
		DecoScroll?.SelectGridProxy(gridIndex);
		PhotoDecoData photoDecoData = DecoDataList[gridIndex];
		if (photoDecoData.DecoType == EPhotoDecorationSubTabType.Sticker)
		{
			if (photoDecoData.IsDefault)
			{
				ViewModel.OnRequestRemoveSticker?.Invoke();
			}
			else if (photoDecoData.StickerConfig.HasValue)
			{
				ViewModel.OnRequestCreateSticker?.Invoke(photoDecoData.StickerConfig.Value);
			}
		}
		else if (photoDecoData.DecoType == EPhotoDecorationSubTabType.Frame)
		{
			ViewModel.SetFrameId(photoDecoData.Id);
		}
	}

	private void OnImmersiveModeChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ViewModel.OnRequestHideUi?.Invoke();
			UUIExtendToggle? extendToggle = GetExtendToggle(4);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
	}

	private PhotoDecoItem CreateDecoItem()
	{
		return new PhotoDecoItem
		{
			OnDecoClick = OnDecoClick
		};
	}
}
