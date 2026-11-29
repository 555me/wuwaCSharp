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

public class ShipTowerTeamRecommendItem : GridProxyAbstract<ShipTowerTeamRecommendItemData>
{
	private static class EChildType
	{
		public const int TextName = 0;

		public const int TextUseRate = 1;

		public const int HLayoutTeam1 = 2;

		public const int HLayoutTeam2 = 3;

		public const int BtnUse = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerTeamRecommendItem _003C_003E4__this;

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
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerTeamRecommendItem CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)CS_0024_003C_003E8__locals12).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals12.LayoutTeam1 = new GenericLayout<ShipTowerMediumItem, ShipTowerMediumItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals12.GetHorizontalLayout(2), CS_0024_003C_003E8__locals12.CreateRecommendRoleItem);
				CS_0024_003C_003E8__locals12.LayoutTeam2 = new GenericLayout<ShipTowerMediumItem, ShipTowerMediumItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals12.GetHorizontalLayout(3), CS_0024_003C_003E8__locals12.CreateRecommendRoleItem);
				UUIButtonComponent? button = CS_0024_003C_003E8__locals12.GetButton(4);
				CS_0024_003C_003E8__locals12.BtnUse = new ButtonItem((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
				CS_0024_003C_003E8__locals12.BtnUse.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals12.OnClickUse();
				});
				CS_0024_003C_003E8__locals12.BtnUse.SetShowText("GhostShipTeamUsedBtn_Text");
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

	private ShipTowerTeamRecommendItemData ItemData;

	private GenericLayout<ShipTowerMediumItem, ShipTowerMediumItemData>? LayoutTeam1;

	private GenericLayout<ShipTowerMediumItem, ShipTowerMediumItemData>? LayoutTeam2;

	public Action<ShipTowerTeamRecommendItemData>? ClickCallBack;

	private ButtonItem? BtnUse;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIButtonComponent))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	public override void Refresh(ShipTowerTeamRecommendItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		List<ShipTowerMediumItemData> list = new List<ShipTowerMediumItemData>();
		for (int i = 0; i < data.RoleIdList1.Count; i++)
		{
			list.Add(data.RoleIdList1[i]);
		}
		list.Add(new ShipTowerMediumItemData
		{
			Id = data.Buff1,
			Count = 1,
			IsBuff = true,
			SkillBranchId = 0
		});
		List<ShipTowerMediumItemData> list2 = new List<ShipTowerMediumItemData>();
		for (int j = 0; j < data.RoleIdList2.Count; j++)
		{
			list2.Add(data.RoleIdList2[j]);
		}
		list2.Add(new ShipTowerMediumItemData
		{
			Id = data.Buff2,
			Count = 1,
			IsBuff = true,
			SkillBranchId = 0
		});
		LayoutTeam1?.RefreshByData(list);
		LayoutTeam2?.RefreshByData(list2);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data.Name, true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(data.UseRate + "%", true);
		}
		bool enableClick = ItemData.StageData != null && ItemData.StageData.IsCanApplyTeamRecommend(ItemData);
		BtnUse.SetEnableClick(enableClick);
	}

	private void OnClickUse()
	{
		ClickCallBack?.Invoke(ItemData);
	}

	private ShipTowerMediumItem CreateRecommendRoleItem()
	{
		ShipTowerMediumItem shipTowerMediumItem = new ShipTowerMediumItem();
		shipTowerMediumItem.RefreshCallBack = shipTowerMediumItem.RefreshRecommend;
		shipTowerMediumItem.GetStageIdCallback = GetStageIdCallback;
		return shipTowerMediumItem;
	}

	private int? GetStageIdCallback()
	{
		return ItemData.StageData?.Id;
	}
}
