using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerFightFinishView : UiViewBase
{
	private static class EChildType
	{
		public const int VLayoutContainer = 0;

		public const int ItemArea = 1;

		public const int ItemNewRecord = 2;

		public const int TextScore = 3;

		public const int TextureGrade = 4;

		public const int BtnRight = 5;

		public const int BtnLeft = 6;

		public const int TextRightBtnDesc = 7;

		public const int ShareItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerFightFinishView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerFightFinishView CS_0024_003C_003E8__locals19 = _003C_003E4__this;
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
						goto IL_017d;
					}
					val2 = ((UiPanelBase)CS_0024_003C_003E8__locals19).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				CS_0024_003C_003E8__locals19.InitDataParam();
				CS_0024_003C_003E8__locals19.AreaLayout = new GenericLayout<ShipTowerFightFinishItem, ShipTowerFightFinishItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals19.GetVerticalLayout(0), CS_0024_003C_003E8__locals19.CreateItem);
				CS_0024_003C_003E8__locals19.BtnLeft = new ButtonItem(((ULGUIBehaviour)CS_0024_003C_003E8__locals19.GetButton(6)).RootUIComp.Get());
				CS_0024_003C_003E8__locals19.BtnRight = new ButtonItem(((ULGUIBehaviour)CS_0024_003C_003E8__locals19.GetButton(5)).RootUIComp.Get());
				CS_0024_003C_003E8__locals19.BtnLeft.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals19.OnBtnLeftClicked();
				});
				CS_0024_003C_003E8__locals19.BtnRight.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals19.OnBtnRightClicked();
				});
				CS_0024_003C_003E8__locals19.ShareBtnItem = new ShareBtnItem();
				val2 = CS_0024_003C_003E8__locals19.ShareBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(8)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_017d;
				IL_017d:
				val.GetResult();
				CS_0024_003C_003E8__locals19.ShareBtnItem.SetClickCallBack(() =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals19.OnShareBtnClickedAsync());
				});
				CS_0024_003C_003E8__locals19.StageData = ShipTowerModel.Instance.GetEndlessStageData();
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
	private struct _003COnShareBtnClickedAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerFightFinishView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerFightFinishView shipTowerFightFinishView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ShipTowerModel.Instance.RequestRecord();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShareBtnClickedAsync_003Ed__18>(ref val2, ref this);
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
				ShipTowerAreaItemData shipTowerAreaItemData = ((ShipTowerModel.Instance.RecordList.Count > 0) ? ShipTowerModel.Instance.RecordList[0] : null);
				if (shipTowerAreaItemData != null && shipTowerAreaItemData.RecordList != null && shipTowerAreaItemData.RecordList.Count > 0)
				{
					string name = shipTowerAreaItemData.Name;
					int num2 = 0;
					int num3 = 0;
					List<ShipTowerRecordItemData>.Enumerator enumerator = shipTowerAreaItemData.RecordList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ShipTowerRecordItemData current = enumerator.Current;
							num2 += current.Score;
							num3 += current.Wave;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					string gradeResId = shipTowerFightFinishView.StageData?.GetShareStageGradeResIdByScore(num2);
					ShipTowerRecordShareData shipTowerRecordShareData = new ShipTowerRecordShareData
					{
						AreaTitle = name,
						TotalScore = num2,
						TotalWave = num3,
						GradeResId = gradeResId,
						RecordList = shipTowerAreaItemData.RecordList,
						DateText = shipTowerAreaItemData.TimeContent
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

	private GenericLayout<ShipTowerFightFinishItem, ShipTowerFightFinishItemData>? AreaLayout;

	private ButtonItem? BtnLeft;

	private ButtonItem? BtnRight;

	private ShareBtnItem? ShareBtnItem;

	private IRewardExploreConfirmButton? BtnLeftInfo;

	private IRewardExploreConfirmButton? BtnRightInfo;

	private ShipTowerStageData? StageData;

	public ShipTowerFightFinishView(UiViewInfo ViewInfo)
		: base(ViewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void InitDataParam()
	{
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

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	private ShipTowerFightFinishItem CreateItem()
	{
		return new ShipTowerFightFinishItem();
	}

	private void UpdateData()
	{
		ShipTowerFightFinishViewParams shipTowerFightFinishViewParams = OpenParam as ShipTowerFightFinishViewParams;
		AreaLayout?.RefreshByData(shipTowerFightFinishViewParams?.AreaList ?? new List<ShipTowerFightFinishItemData>());
		GetText(3).SetText(GetTotalScore().ToString(), true);
		UUITexture texture = GetTexture(4);
		bool flag = shipTowerFightFinishViewParams?.GradeResId != null;
		((UUIItem)texture).SetUIActive(flag);
		if (flag)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(shipTowerFightFinishViewParams.GradeResId);
			SetTextureByPath(resourcePath, texture);
		}
		GetItem(2).SetUIActive(shipTowerFightFinishViewParams?.IsNewRecord ?? false);
		bool flag2 = shipTowerFightFinishViewParams != null && shipTowerFightFinishViewParams.IsEndless && GetTotalScore() > 0;
		ShareBtnItem?.SetUiActive(flag2);
		if (flag2)
		{
			ShareBtnItem?.SetShareActionId(EShareActionId.ChallengeRecord);
		}
		UpdateBtn();
	}

	private int GetTotalScore()
	{
		if (OpenParam is ShipTowerFightFinishViewParams shipTowerFightFinishViewParams)
		{
			if (shipTowerFightFinishViewParams.TotalScore != 0)
			{
				return shipTowerFightFinishViewParams.TotalScore;
			}
			int num = 0;
			for (int i = 0; i < shipTowerFightFinishViewParams.AreaList.Count; i++)
			{
				num += shipTowerFightFinishViewParams.AreaList[i].ScoreA + shipTowerFightFinishViewParams.AreaList[i].ScoreB;
			}
			return num;
		}
		return 0;
	}

	private void OnBtnLeftClicked()
	{
		if (BtnLeftInfo?.OnClickedCallback != null)
		{
			BtnLeftInfo.OnClickedCallback(0);
		}
		if (BtnLeftInfo != null && BtnLeftInfo.IsClickedCloseView)
		{
			CloseMe();
		}
	}

	private void OnBtnRightClicked()
	{
		if (BtnRightInfo?.OnClickedCallback != null)
		{
			BtnRightInfo.OnClickedCallback(1);
		}
		if (BtnRightInfo != null && BtnRightInfo.IsClickedCloseView)
		{
			CloseMe();
		}
	}

	[AsyncStateMachine(typeof(_003COnShareBtnClickedAsync_003Ed__18))]
	private UniTask OnShareBtnClickedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShareBtnClickedAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShareBtnClickedAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateBtn()
	{
		UUIText text = GetText(7);
		_003C_003Ey__InlineArray2<ButtonItem> buffer = default;
		buffer[0] = BtnLeft;
		buffer[1] = BtnRight;
		Span<ButtonItem> span = buffer;
		_003C_003Ey__InlineArray2<UUIText> buffer2 = default;
		buffer2[0] = null;
		buffer2[1] = text;
		Span<UUIText> span2 = buffer2;
		ShipTowerFightFinishViewParams shipTowerFightFinishViewParams = OpenParam as ShipTowerFightFinishViewParams;
		for (int i = 0; i < span.Length; i++)
		{
			ButtonItem buttonItem = span[i];
			IRewardExploreConfirmButton rewardExploreConfirmButton = shipTowerFightFinishViewParams?.ButtonList[i];
			if (rewardExploreConfirmButton != null)
			{
				buttonItem?.SetShowText(rewardExploreConfirmButton.ButtonTextId);
				string descriptionTextId = rewardExploreConfirmButton.DescriptionTextId;
				if (descriptionTextId != null)
				{
					List<object> descriptionArgs = rewardExploreConfirmButton.DescriptionArgs;
					if (descriptionArgs != null && descriptionArgs.Count > 0)
					{
						object[] array = new object[descriptionArgs.Count];
						for (int j = 0; j < descriptionArgs.Count; j++)
						{
							array[j] = descriptionArgs[j];
						}
						LguiUtil.Instance.SetLocalTextNew(span2[i], descriptionTextId, array);
					}
					else
					{
						LguiUtil.Instance.SetLocalTextNew(span2[i], descriptionTextId);
					}
				}
				UUIText obj = span2[i];
				if (obj != null)
				{
					((UUIItem)obj).SetUIActive(descriptionTextId != null);
				}
			}
			buttonItem?.SetActive(rewardExploreConfirmButton != null);
		}
		BtnLeftInfo = ((shipTowerFightFinishViewParams != null) ? ListExtensions.GetValueOrDefault<IRewardExploreConfirmButton>((IReadOnlyList<IRewardExploreConfirmButton>)shipTowerFightFinishViewParams.ButtonList, 0) : null);
		BtnRightInfo = ((shipTowerFightFinishViewParams != null) ? ListExtensions.GetValueOrDefault<IRewardExploreConfirmButton>((IReadOnlyList<IRewardExploreConfirmButton>)shipTowerFightFinishViewParams.ButtonList, 1) : null);
	}
}
