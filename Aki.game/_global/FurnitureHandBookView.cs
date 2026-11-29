using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FurnitureHandBookView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public int oldSelectedFurnitureId;

		internal bool _003COnBeforeShowAsyncImplementImplement_003Eb__0(IFurnitureHandBookItemData data)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Furniture furnitureConfig = data.FurnitureConfig;
			return furnitureConfig.Id == oldSelectedFurnitureId;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureHandBookView _003C_003E4__this;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureHandBookView furnitureHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
					IFurnitureHandBookItemData curSelectedFurnitureData = furnitureHandBookView.CurSelectedFurnitureData;
					_003C_003Ec__DisplayClass12_0 obj = _003C_003E8__1;
					int oldSelectedFurnitureId;
					if (curSelectedFurnitureData == null)
					{
						oldSelectedFurnitureId = 0;
					}
					else
					{
						Furniture furnitureConfig = curSelectedFurnitureData.FurnitureConfig;
						oldSelectedFurnitureId = furnitureConfig.Id;
					}
					obj.oldSelectedFurnitureId = oldSelectedFurnitureId;
					furnitureHandBookView.UpdateAllDataList();
					furnitureHandBookView.UpdateCurShowDataList();
					UniTask val = furnitureHandBookView.ItemLoopScrollView.RefreshByDataAsync(furnitureHandBookView.CurShowDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__12>(ref val2, ref this);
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
				int num2 = 0;
				if (_003C_003E8__1.oldSelectedFurnitureId > 0)
				{
					num2 = furnitureHandBookView.CurShowDataList.FindIndex((IFurnitureHandBookItemData data) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						Furniture furnitureConfig2 = data.FurnitureConfig;
						return furnitureConfig2.Id == _003C_003E8__1.oldSelectedFurnitureId;
					});
					if (num2 == -1)
					{
						num2 = 0;
					}
				}
				furnitureHandBookView.ItemLoopScrollView?.ScrollToGridIndex(num2);
				furnitureHandBookView.SelectFurniture(furnitureHandBookView.CurShowDataList[num2]);
				furnitureHandBookView.RefreshNumText();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureHandBookView furnitureHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					furnitureHandBookView.PopupCaption = new PopupCaptionItem(furnitureHandBookView.GetItem(6));
					furnitureHandBookView.PopupCaption.SetCloseCallBack(furnitureHandBookView.OnClickBack);
					furnitureHandBookView.PopupCaption.SetHelpBtnActive(state: false);
					furnitureHandBookView.FilterConfigList = FurnitureConfig.Instance.GetFurnitureFilterConfigList();
					furnitureHandBookView.FilterDropDownList = new CommonDropDown<TableTextArgNew, FurnitureFilterConfig>(furnitureHandBookView.GetItem(4), (UUIItem uiItem, FurnitureFilterConfig _) => new OneTextDropDownItem(uiItem), (UUIItem uiItem) => new OneTextTitleItem(uiItem));
					furnitureHandBookView.FilterDropDownList.SetOnSelectCall(furnitureHandBookView.OnDropDownSelect);
					furnitureHandBookView.FilterDropDownList.SetShowType(ECommonDropDownShowType.Down);
					UUILoopScrollViewComponent? loopScrollViewComponent = furnitureHandBookView.GetLoopScrollViewComponent(0);
					AActor owner = ((UActorComponent)furnitureHandBookView.GetItem(2)).GetOwner();
					furnitureHandBookView.ItemLoopScrollView = new LoopScrollView<FurnitureHandBookItem, IFurnitureHandBookItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), furnitureHandBookView.CreateItemProxy);
					furnitureHandBookView.DetailItem = new FurnitureDetailTipItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						furnitureHandBookView.FilterDropDownList.Init(),
						furnitureHandBookView.DetailItem.CreateThenShowByActorAsync(((UActorComponent)furnitureHandBookView.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				furnitureHandBookView.FilterDropDownList.InitScroll(furnitureHandBookView.FilterConfigList, (FurnitureFilterConfig data) => new TableTextArgNew(data.Name ?? ""));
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

	protected IFurnitureHandBookItemData? CurSelectedFurnitureData;

	private readonly List<IFurnitureHandBookItemData> AllDataList = new List<IFurnitureHandBookItemData>();

	protected List<IFurnitureHandBookItemData> CurShowDataList = new List<IFurnitureHandBookItemData>();

	private Nullable CurrentFilterConfig;

	private IReadOnlyList<FurnitureFilterConfig> FilterConfigList = new List<FurnitureFilterConfig>();

	private PopupCaptionItem? PopupCaption;

	private CommonDropDown<TableTextArgNew, FurnitureFilterConfig>? FilterDropDownList;

	private LoopScrollView<FurnitureHandBookItem, IFurnitureHandBookItemData>? ItemLoopScrollView;

	private FurnitureDetailTipItem? DetailItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__12))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		FurnitureController.Instance.SetAllFurnitureHandBookItemRedDotAsRead();
	}

	protected virtual void UpdateAllDataList()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		int handleId = FurnitureModel.Instance.HandleId;
		IReadOnlyList<Furniture>? furnitureConfigListByHandleId = FurnitureConfig.Instance.GetFurnitureConfigListByHandleId(handleId);
		AllDataList.Clear();
		foreach (Furniture item2 in furnitureConfigListByHandleId)
		{
			Furniture current = item2;
			bool isLock = !FurnitureModel.Instance.GetIsFurnitureUnlockById(current.Id);
			FurnitureHandBookItemData item = new FurnitureHandBookItemData
			{
				FurnitureConfig = current,
				IsLock = isLock,
				RedDotVisible = FurnitureModel.Instance.CheckFurnitureHandBookItemRedDot(current.Id)
			};
			AllDataList.Add(item);
		}
	}

	private void UpdateCurShowDataList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable currentFilterConfig = ref CurrentFilterConfig;
		object obj;
		if (!currentFilterConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			FurnitureFilterConfig valueOrDefault = currentFilterConfig.GetValueOrDefault();
			obj = valueOrDefault.TagList();
		}
		int[] tagList = (int[])obj;
		if (tagList == null)
		{
			CurShowDataList = AllDataList;
		}
		else
		{
			CurShowDataList = AllDataList.FindAll((IFurnitureHandBookItemData data) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				int[] array = tagList;
				Furniture furnitureConfig = data.FurnitureConfig;
				return Array.IndexOf(array, furnitureConfig.TagId) >= 0;
			});
		}
		SortCurShowDataList();
	}

	private void SortCurShowDataList()
	{
		CurShowDataList.Sort((IFurnitureHandBookItemData a, IFurnitureHandBookItemData b) =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			if (a.IsLock != b.IsLock)
			{
				if (!a.IsLock)
				{
					return -1;
				}
				return 1;
			}
			Furniture furnitureConfig = a.FurnitureConfig;
			int qualityId = furnitureConfig.QualityId;
			furnitureConfig = b.FurnitureConfig;
			if (qualityId != furnitureConfig.QualityId)
			{
				furnitureConfig = b.FurnitureConfig;
				int qualityId2 = furnitureConfig.QualityId;
				furnitureConfig = a.FurnitureConfig;
				return qualityId2 - furnitureConfig.QualityId;
			}
			furnitureConfig = a.FurnitureConfig;
			int id = furnitureConfig.Id;
			furnitureConfig = b.FurnitureConfig;
			if (id != furnitureConfig.Id)
			{
				furnitureConfig = a.FurnitureConfig;
				int id2 = furnitureConfig.Id;
				furnitureConfig = b.FurnitureConfig;
				return id2 - furnitureConfig.Id;
			}
			return 0;
		});
	}

	public void RefreshGrid()
	{
		ItemLoopScrollView.RefreshByData(CurShowDataList);
	}

	public void RefreshDetail()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectedFurnitureData != null)
		{
			FurnitureDetailTipItem? detailItem = DetailItem;
			Furniture furnitureConfig = CurSelectedFurnitureData.FurnitureConfig;
			detailItem.RefreshByFurnitureId(furnitureConfig.Id, showBottomEmptyItem: true);
		}
	}

	public void RefreshNumText()
	{
		int num = 0;
		int count = AllDataList.Count;
		foreach (IFurnitureHandBookItemData allData in AllDataList)
		{
			if (!allData.IsLock)
			{
				num++;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "DIY_FurnitureDic_Process", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, count }));
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnDropDownSelect(int index, FurnitureFilterConfig data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		CurrentFilterConfig = FilterConfigList[index];
		UpdateCurShowDataList();
		RefreshGrid();
		SelectProxy();
	}

	private FurnitureHandBookItem CreateItemProxy()
	{
		FurnitureHandBookItem furnitureHandBookItem = new FurnitureHandBookItem();
		furnitureHandBookItem.BindOnExtendToggleStateChanged((MediumItemGridExtendCallback callbackParameter) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			EToggleState state = callbackParameter.State;
			IFurnitureHandBookItemData data = callbackParameter.Data as IFurnitureHandBookItemData;
			OnFurnitureItemToggleChanged(state, data);
		});
		furnitureHandBookItem.BindOnCanExecuteChange(CanExecuteChangeFunctionForFurniture);
		return furnitureHandBookItem;
	}

	private void OnFurnitureItemToggleChanged(EToggleState state, IFurnitureHandBookItemData data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectFurniture(data);
		}
	}

	private bool CanExecuteChangeFunctionForFurniture(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Furniture furnitureConfig = (data as IFurnitureHandBookItemData).FurnitureConfig;
		int id = furnitureConfig.Id;
		if ((int)state == 1)
		{
			IFurnitureHandBookItemData? curSelectedFurnitureData = CurSelectedFurnitureData;
			int num;
			if (curSelectedFurnitureData == null)
			{
				num = 0;
			}
			else
			{
				furnitureConfig = curSelectedFurnitureData.FurnitureConfig;
				num = ((furnitureConfig.Id == id) ? 1 : 0);
			}
			return num == 0;
		}
		return true;
	}

	public void SelectFurniture(IFurnitureHandBookItemData data)
	{
		CurSelectedFurnitureData = data;
		SelectProxy();
		RefreshDetail();
	}

	public void SelectProxy()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IFurnitureHandBookItemData? curSelectedFurnitureData = CurSelectedFurnitureData;
		int? num;
		if (curSelectedFurnitureData == null)
		{
			num = null;
		}
		else
		{
			Furniture furnitureConfig = curSelectedFurnitureData.FurnitureConfig;
			num = furnitureConfig.Id;
		}
		int? furnitureId = num;
		if (furnitureId.HasValue)
		{
			int num2 = CurShowDataList.FindIndex((IFurnitureHandBookItemData item) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				Furniture furnitureConfig2 = item.FurnitureConfig;
				return furnitureConfig2.Id == furnitureId;
			});
			if (num2 != -1)
			{
				ItemLoopScrollView?.SelectGridProxy(num2);
			}
		}
	}
}
