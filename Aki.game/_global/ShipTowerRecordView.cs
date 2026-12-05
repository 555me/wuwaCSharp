using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerRecordView : UiViewBase
{
	private static class EChildType
	{
		public const int ItemCaption = 0;

		public const int ButtonHelp = 1;

		public const int LoopViewPeriod = 2;

		public const int ItemEmpty = 3;

		public const int ItemDescRoot = 4;

		public const int TextDungeonName = 5;

		public const int TextMaxScore = 6;

		public const int TextMaxWave = 7;

		public const int TextureGrade = 8;

		public const int VLayoutTeamRecord = 9;

		public const int ItemPeriod = 10;

		public const int ShareItem = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerRecordView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerRecordView shipTowerRecordView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				switch (num)
				{
				default:
					shipTowerRecordView.InitDataParam();
					val2 = ((UiPanelBase)shipTowerRecordView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0081;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e3;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e9;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00e3:
					val.GetResult();
					shipTowerRecordView.PopupCaption = new PopupCaptionItem(shipTowerRecordView.GetItem(0));
					shipTowerRecordView.PopupCaption.SetCloseCallBack(shipTowerRecordView.CloseSelf);
					shipTowerRecordView.PopupCaption.SetHelpBtnActive(state: false);
					loopScrollViewComponent = shipTowerRecordView.GetLoopScrollViewComponent(2);
					owner = ((UActorComponent)shipTowerRecordView.GetItem(10)).GetOwner();
					shipTowerRecordView.AreaLoopView = new LoopScrollView<ShipTowerAreaItem, ShipTowerAreaItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), shipTowerRecordView.CreateAreaItem, isAsync: true);
					shipTowerRecordView.LayoutInfo = new GenericLayout<ShipTowerRecordItem, ShipTowerRecordItemData>((UUILayoutBase)(object)shipTowerRecordView.GetVerticalLayout(9), shipTowerRecordView.CreateRecordItem);
					shipTowerRecordView.ShareBtnItem = new ShareBtnItem();
					val2 = shipTowerRecordView.ShareBtnItem.CreateThenShowByActorAsync(((UActorComponent)shipTowerRecordView.GetItem(11)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01e9;
					IL_0081:
					val.GetResult();
					val2 = ShipTowerModel.Instance.RequestRecord();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00e3;
					IL_01e9:
					val.GetResult();
					shipTowerRecordView.ShareBtnItem.SetClickCallBack(shipTowerRecordView.OnShareBtnClicked);
					val2 = shipTowerRecordView.AreaLoopView.RefreshByDataAsync(shipTowerRecordView.AreaList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				shipTowerRecordView.AreaLoopView.SelectGridProxy(shipTowerRecordView.GetSelectAreaIndex());
				if (shipTowerRecordView.AreaList.Count <= 0)
				{
					shipTowerRecordView.SetEmptyState(isShow: true);
					shipTowerRecordView.RefreshShareBtn();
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

	private PopupCaptionItem? PopupCaption;

	private LoopScrollView<ShipTowerAreaItem, ShipTowerAreaItemData>? AreaLoopView;

	private List<ShipTowerAreaItemData> AreaList;

	private ShipTowerAreaItemData? SelectData;

	private GenericLayout<ShipTowerRecordItem, ShipTowerRecordItemData>? LayoutInfo;

	private ShipTowerStageData? StageData;

	private ShareBtnItem? ShareBtnItem;

	public ShipTowerRecordView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void InitDataParam()
	{
		AreaList = ShipTowerModel.Instance.RecordList;
		StageData = ShipTowerModel.Instance.GetEndlessStageData();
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

	protected override void OnStart()
	{
		string text = StageData?.TitleKey ?? "";
		GetText(5).ShowTextNew(text);
	}

	private ShipTowerAreaItem CreateAreaItem()
	{
		return new ShipTowerAreaItem
		{
			ClickCallBack = OnAreaItemClick
		};
	}

	private void OnAreaItemClick(ShipTowerAreaItemData data)
	{
		SelectData = data;
		bool flag = false;
		if (data.RecordList != null)
		{
			for (int i = 0; i < data.RecordList.Count; i++)
			{
				if (data.RecordList[i].TeamList.Count > 0)
				{
					flag = true;
					break;
				}
			}
		}
		bool flag2 = false;
		if (data.RecordList != null)
		{
			for (int j = 0; j < data.RecordList.Count; j++)
			{
				if (data.RecordList[j].BuffId > 0)
				{
					flag2 = true;
					break;
				}
			}
		}
		bool flag3 = flag & flag2;
		SetEmptyState(!flag3);
		if (flag3 && data.RecordList != null)
		{
			LayoutInfo?.RefreshByData(data.RecordList, null, playGridAnim: true);
		}
		int num = 0;
		if (data.RecordList != null)
		{
			for (int k = 0; k < data.RecordList.Count; k++)
			{
				num += data.RecordList[k].Score;
			}
		}
		int num2 = 0;
		if (data.RecordList != null)
		{
			for (int l = 0; l < data.RecordList.Count; l++)
			{
				num2 += data.RecordList[l].Wave;
			}
		}
		GetText(6).SetText(num.ToString(), true);
		GetText(7).SetText(num2.ToString(), true);
		UUITexture texture = GetTexture(8);
		string text = StageData?.GetStageGradeResIdByScore(num);
		bool flag4 = text != null;
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag4);
		}
		if (flag4 && text != null)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
			SetTextureByPath(resourcePath, texture);
		}
		PlaySequence("Switch");
		RefreshShareBtn();
	}

	private void SetEmptyState(bool isShow)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!isShow);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(isShow);
		}
	}

	private int GetSelectAreaIndex()
	{
		return 0;
	}

	private void OnShareBtnClicked()
	{
		ShipTowerAreaItemData selectData = SelectData;
		if (selectData == null || selectData.RecordList == null || selectData.RecordList.Count <= 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (ShipTowerRecordItemData record in selectData.RecordList)
		{
			num += record.Score;
			num2 += record.Wave;
		}
		string gradeResId = StageData?.GetShareStageGradeResIdByScore(num);
		ShipTowerRecordShareData shipTowerRecordShareData = new ShipTowerRecordShareData
		{
			AreaTitle = selectData.Name,
			TotalScore = num,
			TotalWave = num2,
			GradeResId = gradeResId,
			RecordList = selectData.RecordList,
			DateText = selectData.TimeContent
		};
		PhotoSaveViewParam param = new PhotoSaveViewParam
		{
			ScreenShot = false,
			PrepareFullScreenShot = false,
			IsHiddenBattleView = false,
			HandBookPhotoData = null,
			GachaData = null,
			FragmentMemory = null,
			RoleSkinData = null,
			ShareId = 13,
			ShipTowerRecordShareData = shipTowerRecordShareData
		};
		UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
	}

	private void RefreshShareBtn()
	{
		ShipTowerStageData? stageData = StageData;
		bool flag = stageData != null && stageData.IsEndLess && AreaList.Count > 0;
		ShareBtnItem?.SetUiActive(flag);
		if (flag)
		{
			ShareBtnItem?.SetShareActionId(EShareActionId.ChallengeRecord);
		}
	}

	private ShipTowerRecordItem CreateRecordItem()
	{
		return new ShipTowerRecordItem();
	}
}
