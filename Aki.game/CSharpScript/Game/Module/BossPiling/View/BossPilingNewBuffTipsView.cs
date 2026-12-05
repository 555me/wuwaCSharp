using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BossPiling.View.Item;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingNewBuffTipsView(UiViewInfo info) : UiViewBase(info)
{
	private enum ENewItemTipsViewCom
	{
		MainTypeIconTexture,
		ItemNameText,
		BuffItem,
		ItemDescribeText,
		QualityTexture,
		QualityNiagara,
		NewPanel,
		FlowTexture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingNewBuffTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingNewBuffTipsView bossPilingNewBuffTipsView = _003C_003E4__this;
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
						goto IL_0102;
					}
					bossPilingNewBuffTipsView.CountPanel = new BossPilingBuffCountPanel();
					val2 = bossPilingNewBuffTipsView.CountPanel.CreateThenShowByResourceIdAsync("UiItem_BossPilingGameLevel", bossPilingNewBuffTipsView.GetRootItem());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				bossPilingNewBuffTipsView.BuffItem = new BossPilingBuffSimpleItem();
				val2 = bossPilingNewBuffTipsView.BuffItem.CreateThenShowByActorAsync(((UActorComponent)bossPilingNewBuffTipsView.GetItem(2)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0102;
				IL_0102:
				val.GetResult();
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsGolden;

	private BossPilingBuffCountPanel? CountPanel;

	protected BossPilingBuffSimpleItem BuffItem;

	protected float PlayRate = 1f;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		BossPilingNewBuffInfo bossPilingNewBuffInfo = OpenParam as BossPilingNewBuffInfo;
		(int, int) tipsPlayRate = BossPilingConfig.Instance.GetTipsPlayRate();
		int item = tipsPlayRate.Item1;
		int item2 = tipsPlayRate.Item2;
		PlayRate = ((BossPilingModel.Instance.InstBuffAcquireCount > 1) ? item2 : item);
		BossPilingBuff value = BossPilingConfig.Instance.GetBuffInfo(bossPilingNewBuffInfo.BuffId).Value;
		CountPanel?.Refresh(bossPilingNewBuffInfo.OldValue, bossPilingNewBuffInfo.NewValue, value.BuffId);
		QualityInfo value2 = InventoryConfig.Instance.GetItemQualityConfig(value.Quality).Value;
		FColor color = FColor.FromHex(value2.TextColor);
		IsGolden = value2.Id >= 5;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(IsGolden ? "NS_Fx_LGUI_Item_Golden" : "NS_Fx_LGUI_Item_Other");
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(resourcePath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagaraSystem, string _) =>
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			if (niagaraSystem != null && UiManager.Instance.IsViewOpen(EUiViewName.BossPilingNewBuffTipsView) && RootItem != null)
			{
				UUINiagara uiNiagara = GetUiNiagara(5);
				uiNiagara.SetNiagaraSystem(niagaraSystem);
				if (!IsGolden)
				{
					uiNiagara.ColorParameter.Get("Color").Constant = FLinearColor.FromSRGBColor(ref color);
				}
			}
		}), (EResourceLoadPriority)100, MemoryTag);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), value.Desc, value.DescArgs());
		BuffItem.Refresh(bossPilingNewBuffInfo.BuffId, isSelected: false, 0);
		RefreshQualityTexture(value2.TextureAcquireBg, value2.TextureAcquireFlow);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Golden" || sequenceName == "Start01")
			{
				CloseMe();
			}
		});
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(bossPilingNewBuffInfo.OldValue == 0);
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private void RefreshQualityTexture(string bgPath, string flowPath)
	{
		SetTextureByPath(bgPath, GetTexture(4));
		SetTextureByPath(flowPath, GetTexture(7));
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName(IsGolden ? "Golden" : "Start01", blockClick: false, PlayRate);
		CountPanel?.PlaySequence(PlayRate);
	}

	protected override void OnBeforeDestroy()
	{
		BossPilingModel.Instance.InstBuffAcquireCount--;
		ItemModel.Instance.LastCloseTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
	}
}
