using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerCoverItem : UiPanelBase
{
	private static class EChildType
	{
		public const int HLayoutRoleList1 = 0;

		public const int HLayoutRoleList2 = 1;

		public const int ItemBuff1 = 2;

		public const int ItemBuff2 = 3;

		public const int TxtScore = 4;

		public const int TextureGrade = 5;

		public const int ItemConfirm = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerCoverItem _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerCoverItem shipTowerCoverItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = shipTowerCoverItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerCoverItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerCoverItem CS_0024_003C_003E8__locals21 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)CS_0024_003C_003E8__locals21).OnBeforeStartAsync();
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
				CS_0024_003C_003E8__locals21.BtnConfirm = new ButtonItem(CS_0024_003C_003E8__locals21.GetItem(6));
				CS_0024_003C_003E8__locals21.BtnConfirm.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals21.OnBtnConfirmClick();
				});
				CS_0024_003C_003E8__locals21.LayoutRoleList1 = new GenericLayout<ShipTowerCoverRoleItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals21.GetHorizontalLayout(0), CS_0024_003C_003E8__locals21.CreateRoleItem);
				CS_0024_003C_003E8__locals21.LayoutRoleList2 = new GenericLayout<ShipTowerCoverRoleItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals21.GetHorizontalLayout(1), CS_0024_003C_003E8__locals21.CreateRoleItem);
				CS_0024_003C_003E8__locals21.BuffItem1 = new SmallItemGrid();
				CS_0024_003C_003E8__locals21.BuffItem1.Initialize(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(2)).GetOwner());
				CS_0024_003C_003E8__locals21.BuffItem1.BindOnExtendToggleClicked(CS_0024_003C_003E8__locals21.OnClickBuff);
				CS_0024_003C_003E8__locals21.BuffItem2 = new SmallItemGrid();
				CS_0024_003C_003E8__locals21.BuffItem2.Initialize(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(3)).GetOwner());
				CS_0024_003C_003E8__locals21.BuffItem2.BindOnExtendToggleClicked(CS_0024_003C_003E8__locals21.OnClickBuff);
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

	private ShipTowerStageData ItemData;

	private bool IsCover;

	private ButtonItem BtnConfirm;

	private GenericLayout<ShipTowerCoverRoleItem, int> LayoutRoleList1;

	private GenericLayout<ShipTowerCoverRoleItem, int> LayoutRoleList2;

	private SmallItemGrid BuffItem1;

	private SmallItemGrid BuffItem2;

	public Action<ShipTowerStageData, bool>? ConfirmCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__9))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUITexture)),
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

	public void UpdateData(ShipTowerStageData data, bool isCover = false)
	{
		ItemData = data;
		IsCover = isCover;
		List<int> data2;
		List<int> data3;
		ShipTowerBuffData shipTowerBuffData;
		ShipTowerBuffData shipTowerBuffData2;
		if (IsCover)
		{
			data2 = data.TeamDataList[0].GetRoleIdListEdit();
			data3 = data.TeamDataList[1].GetRoleIdListEdit();
			shipTowerBuffData = data.TeamDataList[0].BuffDataEdit;
			shipTowerBuffData2 = data.TeamDataList[1].BuffDataEdit;
			BtnConfirm.SetShowText("ConfirmBox_132_ButtonText_1");
		}
		else
		{
			BtnConfirm.SetShowText("ConfirmBox_132_ButtonText_0");
			data2 = data.TeamDataList[0].GetRoleIdList();
			data3 = data.TeamDataList[1].GetRoleIdList();
			shipTowerBuffData = data.TeamDataList[0].BuffData;
			shipTowerBuffData2 = data.TeamDataList[1].BuffData;
		}
		LayoutRoleList1.RefreshByData(data2);
		LayoutRoleList2.RefreshByData(data3);
		BuffItem1.Apply(new PropSmallItemGrid
		{
			Data = shipTowerBuffData,
			ItemConfigId = (shipTowerBuffData?.ItemId ?? 1)
		});
		BuffItem2.Apply(new PropSmallItemGrid
		{
			Data = shipTowerBuffData2,
			ItemConfigId = (shipTowerBuffData2?.ItemId ?? 1)
		});
		int score = (IsCover ? data.NewChallengeScore : data.CurrentScore);
		GetText(4).SetText(score.ToString(), true);
		UUITexture texture = GetTexture(5);
		string stageGradeResIdByStageId = ShipTowerModel.Instance.GetStageGradeResIdByStageId(data.Id, score);
		((UUIItem)texture).SetUIActive(stageGradeResIdByStageId != null);
		if (stageGradeResIdByStageId != null)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(stageGradeResIdByStageId);
			SetTextureByPath(resourcePath, texture);
		}
	}

	private void OnBtnConfirmClick()
	{
		ConfirmCallback?.Invoke(ItemData, IsCover);
	}

	private ShipTowerCoverRoleItem CreateRoleItem()
	{
		return new ShipTowerCoverRoleItem();
	}

	private void OnClickBuff(MediumItemGridExtendCallback param)
	{
	}
}
