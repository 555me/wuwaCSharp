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

public class ShipTowerRecordItem : GridProxyAbstract<ShipTowerRecordItemData>
{
	private static class EChildType
	{
		public const int TextName = 0;

		public const int TextScore = 1;

		public const int TextWave = 2;

		public const int HLayoutTeam = 3;

		public const int TextureBuffIcon = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerRecordItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerRecordItem shipTowerRecordItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)shipTowerRecordItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				shipTowerRecordItem.RewardLayout = new GenericLayout<ShipTowerMediumItem, ShipTowerMediumItemData>((UUILayoutBase)(object)shipTowerRecordItem.GetHorizontalLayout(3), shipTowerRecordItem.CreateMediumItem);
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

	private ShipTowerRecordItemData ItemData;

	private GenericLayout<ShipTowerMediumItem, ShipTowerMediumItemData>? RewardLayout;

	public Action<ShipTowerRecordItemData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUITexture))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(ShipTowerRecordItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(ShipTowerRecordItemData data)
	{
		ItemData = data;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(ItemData.Title, true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(ItemData.Score.ToString(), true);
		}
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.SetText(ItemData.Wave.ToString(), true);
		}
		List<ShipTowerMediumItemData> list = ((ItemData.TeamList != null) ? new List<ShipTowerMediumItemData>(ItemData.TeamList) : new List<ShipTowerMediumItemData>());
		list.Add(new ShipTowerMediumItemData
		{
			Id = ItemData.BuffId,
			Count = 1,
			IsBuff = true,
			SkillBranchId = 0
		});
		RewardLayout?.RefreshByData(list);
	}

	private ShipTowerMediumItem CreateMediumItem()
	{
		ShipTowerMediumItem shipTowerMediumItem = new ShipTowerMediumItem();
		shipTowerMediumItem.RefreshCallBack = shipTowerMediumItem.RefreshRecord;
		return shipTowerMediumItem;
	}
}
