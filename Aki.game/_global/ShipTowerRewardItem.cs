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

public class ShipTowerRewardItem : GridProxyAbstract<ShipTowerRewardItemData>
{
	private static class EChildType
	{
		public const int TextName = 0;

		public const int BtnReceive = 1;

		public const int TextProgress = 2;

		public const int HLayoutReward = 3;

		public const int ItemLock = 4;

		public const int SpriteMask = 5;

		public const int SpriteCompleted = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerRewardItem _003C_003E4__this;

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
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerRewardItem CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)CS_0024_003C_003E8__locals8).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals8.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)CS_0024_003C_003E8__locals8.GetHorizontalLayout(3), () => new CommonItemSmallItemGrid());
				UUIItem? item = CS_0024_003C_003E8__locals8.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				CS_0024_003C_003E8__locals8.BtnReceive = new ButtonItem(((ULGUIBehaviour)CS_0024_003C_003E8__locals8.GetButton(1)).RootUIComp.Get());
				CS_0024_003C_003E8__locals8.BtnReceive.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals8.OnClickBtnReceive();
				});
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

	private ShipTowerRewardItemData ItemData;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	public Action<ShipTowerRewardItemData>? ClickCallBack;

	public ButtonItem? BtnReceive;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(ShipTowerRewardItemData data, bool isSelected, int gridIndex)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(ItemData.TitleKey);
		}
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(ItemData.IsReceive);
			}
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(ItemData.IsProgress);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(ItemData.IsCompleted);
		}
		UUISprite? sprite2 = GetSprite(6);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(ItemData.IsCompleted);
		}
		BtnReceive?.SetRedDotVisible(ItemData.IsReceive);
		RewardLayout?.RefreshByData(ItemData.RewardList);
	}

	private void OnClickBtnReceive()
	{
		ClickCallBack?.Invoke(ItemData);
	}
}
