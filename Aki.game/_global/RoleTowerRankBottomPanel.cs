using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerRankBottomPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TexLeftDecoBg = 0;

		public const int SprIcon = 1;

		public const int BtnRankRewardPreview = 2;

		public const int TexRewardIcon = 3;

		public const int PnlRedDot = 4;

		public const int UiItemSelfRankItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerRankBottomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerRankBottomPanel CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals5.SelfRankItem = new RoleTowerRankItem
					{
						RowMode = ERoleTowerRankRowMode.SelfServer
					};
					CS_0024_003C_003E8__locals5.SelfRankItem.OnClickFuncCallback = (RoleTowerRankData data) =>
					{
						CS_0024_003C_003E8__locals5.OnClickRecordDetailCallback?.Invoke(data);
					};
					UniTask val = CS_0024_003C_003E8__locals5.SelfRankItem.CreateThenShowByActorAsync((AActor)(AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals5.GetItem(5)).GetOwner());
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

	private RoleTowerRankItem? SelfRankItem;

	public Action? OnClickRewardPreviewCallback;

	public Action<RoleTowerRankData>? OnClickRecordDetailCallback;

	public Func<int, bool>? NewRecordTagFilter;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickRewardPreview)) };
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

	public void Refresh(int levelId)
	{
		RefreshSelfRank(levelId);
		RefreshRewardPreview(levelId);
	}

	private void RefreshSelfRank(int levelId)
	{
		if (SelfRankItem != null)
		{
			RoleTowerRankData selfRank = RoleTowerModel.Instance.GetSelfRank(levelId);
			SelfRankItem.CanGetServerReward = RoleTowerModel.Instance.GetRankCanGetServerReward(levelId);
			SelfRankItem.NewRecordTagFilter = () => NewRecordTagFilter?.Invoke(levelId) ?? true;
			SelfRankItem.Refresh(selfRank ?? new RoleTowerRankData(), isSelected: false, 0);
		}
	}

	private void RefreshRewardPreview(int levelId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(RoleTowerModel.Instance.GetRankCanGetServerReward(levelId));
		}
		UUITexture texture = GetTexture(3);
		if (texture != null)
		{
			Nullable levelById = RoleTowerConfig.Instance.GetLevelById(levelId);
			int num;
			if (!levelById.HasValue)
			{
				num = 0;
			}
			else
			{
				RoleTowerLevel valueOrDefault = levelById.GetValueOrDefault();
				num = valueOrDefault.RoleTowerRankRewardItemId;
			}
			int num2 = num;
			ItemConfig itemConfig = ((num2 > 0) ? InventoryConfig.Instance.GetItemConfigData(num2) : null);
			((UUIItem)texture).SetUIActive(itemConfig != null);
			if (itemConfig != null)
			{
				SetTextureByPath(itemConfig.IconMiddle ?? string.Empty, texture);
			}
		}
	}

	private void OnClickRewardPreview()
	{
		OnClickRewardPreviewCallback?.Invoke();
	}
}
