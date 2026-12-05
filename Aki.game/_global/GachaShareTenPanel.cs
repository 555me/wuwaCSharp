using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaShareTenPanel : UiPanelBase
{
	private enum EComponent
	{
		GachaResultGridLayout
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaShareTenPanel _003C_003E4__this;

		private void MoveNext()
		{
			GachaShareTenPanel gachaShareTenPanel = _003C_003E4__this;
			try
			{
				gachaShareTenPanel.GachaResultLayout = new GenericLayout<GachaShareResultItem, GachaResult>((UUILayoutBase)(object)gachaShareTenPanel.GetGridLayout(0), gachaShareTenPanel.InitGachaResultItem);
				GachaResult[] dataList = gachaShareTenPanel.OpenParam as GachaResult[];
				gachaShareTenPanel.Refresh(dataList);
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

	private GenericLayout<GachaShareResultItem, GachaResult>? GachaResultLayout;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(GachaResult[] dataList)
	{
		List<GachaResult> list = new List<GachaResult>(dataList);
		list.Sort((GachaResult a, GachaResult b) =>
		{
			if (a.Proto_GachaReward == null || b.Proto_GachaReward == null)
			{
				return 0;
			}
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.Proto_GachaReward.ItemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.Proto_GachaReward.ItemId);
			int num = itemConfigData?.QualityId ?? 0;
			int num2 = itemConfigData2?.QualityId ?? 0;
			if (num == num2)
			{
				int num3 = RevertType(GachaConfig.Instance.GetItemIdType(a.Proto_GachaReward.ItemId));
				return RevertType(GachaConfig.Instance.GetItemIdType(b.Proto_GachaReward.ItemId)) - num3;
			}
			return num2 - num;
		});
		GachaResultLayout.RefreshByData(list.ToArray());
		static int RevertType(InventoryDefine.EItemDataType type)
		{
			return type switch
			{
				InventoryDefine.EItemDataType.RoleItem => 2, 
				InventoryDefine.EItemDataType.WeaponItem => 1, 
				_ => 0, 
			};
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIGridLayout)) };
	}

	public UUIGridLayout? GetGachaResultItemLayout()
	{
		return GetGridLayout(0);
	}

	private GachaShareResultItem InitGachaResultItem()
	{
		return new GachaShareResultItem();
	}

	protected override void OnBeforeDestroy()
	{
		GachaResultLayout?.ClearChildren();
	}
}
