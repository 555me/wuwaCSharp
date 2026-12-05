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

public class DangoMonopolyRoundRewardItem : GridProxyAbstract<IDangoMonopolyRoundRewardItemData>
{
	private enum EChildType
	{
		SpriteCurrent,
		ItemReward,
		TxtCount,
		SpriteFinish
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyRoundRewardItem _003C_003E4__this;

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
			DangoMonopolyRoundRewardItem dangoMonopolyRoundRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)dangoMonopolyRoundRewardItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				dangoMonopolyRoundRewardItem.RewardItem = new SmallItemGrid();
				dangoMonopolyRoundRewardItem.RewardItem.Initialize(((UActorComponent)dangoMonopolyRoundRewardItem.GetItem(1)).GetOwner());
				dangoMonopolyRoundRewardItem.RewardItem.BindOnExtendToggleClicked(dangoMonopolyRoundRewardItem.OnClickReward);
				dangoMonopolyRoundRewardItem.RewardItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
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

	private IDangoMonopolyRoundRewardItemData ItemData;

	public SmallItemGrid RewardItem;

	public Action<IDangoMonopolyRoundRewardItemData>? ClickCallBack;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite))
		};
	}

	public override void Refresh(IDangoMonopolyRoundRewardItemData data, bool isSelected, int gridIndex)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		bool isReceived = ItemData.IsReceived;
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(isReceived);
		}
		UUIText text = GetText(2);
		text.SetText(ItemData.Position.ToString(), true);
		bool flag = isReceived;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = ItemData,
			ItemConfigId = ItemData.ItemId,
			IsRedDotVisible = ItemData.IsCanReceived,
			IsReceivedVisible = ItemData.IsReceived,
			IsReceivableVisible = ItemData.IsCanReceived,
			BottomText = GetCountStr()
		};
		RewardItem.Apply(parameters);
	}

	public string GetCountStr()
	{
		if (ItemData.Count > 0)
		{
			return $"x {ItemData.Count}";
		}
		return "";
	}

	private void OnClickReward(MediumItemGridExtendCallback _)
	{
		ClickCallBack?.Invoke(ItemData);
	}
}
