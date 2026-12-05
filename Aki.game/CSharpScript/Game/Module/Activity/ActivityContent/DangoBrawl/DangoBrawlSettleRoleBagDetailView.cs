using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlSettleRoleBagDetailView : UiViewBase
{
	private enum EComponents
	{
		BtnCloseMask,
		BtnClose,
		BackpackPanel,
		TxtPrice,
		TxtWeight,
		TexRole,
		BtnTipsMask,
		BackpackTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlSettleRoleBagDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlSettleRoleBagDetailView dangoBrawlSettleRoleBagDetailView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					dangoBrawlSettleRoleBagDetailView.ItemTips = new DangoBrawlItemTipsBase();
					dangoBrawlSettleRoleBagDetailView.ItemTips.SetMaskAttach(dangoBrawlSettleRoleBagDetailView.GetButton(6));
					dangoBrawlSettleRoleBagDetailView.ItemTips.OnCombineInfoClick = dangoBrawlSettleRoleBagDetailView.OnItemTipsCombineInfoClick;
					UUIButtonComponent? button = dangoBrawlSettleRoleBagDetailView.GetButton(6);
					if (button != null)
					{
						UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
						if (val != null)
						{
							val.SetUIActive(false);
						}
					}
					dangoBrawlSettleRoleBagDetailView.BackpackPanel = new DangoBrawlOutBackpackPanel();
					dangoBrawlSettleRoleBagDetailView.BackpackPanel.SetEnableWeaponQualityFx(enable: true);
					dangoBrawlSettleRoleBagDetailView.BackpackPanel.OnItemClick = dangoBrawlSettleRoleBagDetailView.OnBackpackItemClick;
					dangoBrawlSettleRoleBagDetailView.BackpackPanel.OnItemDeselect = dangoBrawlSettleRoleBagDetailView.OnBackpackItemDeselect;
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlSettleRoleBagDetailView.BackpackPanel.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlSettleRoleBagDetailView.GetItem(2)).GetOwner()),
						dangoBrawlSettleRoleBagDetailView.ItemTips.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlSettleRoleBagDetailView.GetItem(7)).GetOwner())
					});
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				dangoBrawlSettleRoleBagDetailView.ItemTips.SetTipsVisible(isVisible: false);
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
	private struct _003CRefreshInfo_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlSettleRoleBagDetailView _003C_003E4__this;

		private DangoBrawlFighterServerData _003CselfFighter_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlSettleRoleBagDetailView dangoBrawlSettleRoleBagDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d8;
				}
				ActivityDangoBrawlData actData = dangoBrawlSettleRoleBagDetailView.ActData;
				if (actData != null && dangoBrawlSettleRoleBagDetailView.BackpackPanel != null)
				{
					_003CselfFighter_003E5__2 = actData.FightersServerData.GetSelfFighter();
					dangoBrawlSettleRoleBagDetailView.BackpackPanel.SetGridSize(136f);
					dangoBrawlSettleRoleBagDetailView.BackpackPanel.SetIconScale(EDangoBrawlOutIconScale.RoleDetail);
					dangoBrawlSettleRoleBagDetailView.BackpackPanel.SetMaxWeight(_003CselfFighter_003E5__2?.Cost ?? 0);
					UniTask val2 = dangoBrawlSettleRoleBagDetailView.BackpackPanel.RefreshByBagpackData(actData.BagpackData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshInfo_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00d8;
				}
				goto end_IL_000e;
				IL_00d8:
				val.GetResult();
				UUIText? text = dangoBrawlSettleRoleBagDetailView.GetText(3);
				if (text != null)
				{
					text.SetText(dangoBrawlSettleRoleBagDetailView.BackpackPanel.GetTotalPrice().ToString(), true);
				}
				UUIText? text2 = dangoBrawlSettleRoleBagDetailView.GetText(4);
				if (text2 != null)
				{
					text2.SetText($"{dangoBrawlSettleRoleBagDetailView.BackpackPanel.GetTotalCost()}/{dangoBrawlSettleRoleBagDetailView.BackpackPanel.GetMaxWeight()}", true);
				}
				dangoBrawlSettleRoleBagDetailView.RefreshRoleIcon(_003CselfFighter_003E5__2?.RoleConfigId ?? 0);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CselfFighter_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CselfFighter_003E5__2 = null;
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

	private const float GRID_SIZE_DIST = 0.8f;

	private const float FINAL_GRID_SIZE = 108.8f;

	private DangoBrawlOutBackpackPanel? BackpackPanel;

	private DangoBrawlItemTipsBase? ItemTips;

	private ActivityDangoBrawlData? ActData => ActivityDangoBrawlController.Instance?.MyActivityData;

	public DangoBrawlSettleRoleBagDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		num++;
		span2[num] = (1, new Action(OnClickClose));
		num++;
		span2[num] = (6, new Action(OnClickTipsMask));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshInfo());
	}

	[AsyncStateMachine(typeof(_003CRefreshInfo_003Ed__11))]
	private UniTask RefreshInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshInfo_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshInfo_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRoleIcon(int roleConfigId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (roleConfigId > 0)
		{
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleConfigId);
			if (roleConfigById.HasValue)
			{
				DangoBrawlRole value = roleConfigById.Value;
				SetTextureByPath(value.RoleBigIcon, GetTexture(5));
			}
		}
	}

	private void OnBackpackItemClick(DangoBrawlOutBackpackItemBase item)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (ItemTips != null && item.MyItemData != null)
		{
			UniTaskExtensions.Forget(ItemTips.RefreshAndShow(new DangoBrawlItemTipsData
			{
				ItemId = item.MyItemData.MyConfigId,
				From = EDangoBrawlItemTipsFrom.Fixed,
				GridItem = item.GetRootItem(),
				GridSize = 108.8f,
				ShowCombine = true,
				OperationMode = EDangoBrawlTipsOperationMode.Selected
			}));
		}
	}

	private void OnItemTipsCombineInfoClick(DangoBrawlItemTipsData data)
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlCombineView, new DangoBrawlCombineViewOpenData
		{
			FocusConfigId = data.ItemId,
			AllowCombine = false,
			UseActData = false,
			ShowIntoSelf = true,
			ShowSelfIntoOther = true
		});
	}

	private void OnBackpackItemDeselect()
	{
		ItemTips?.SetTipsVisible(isVisible: false);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickTipsMask()
	{
		ItemTips?.SetTipsVisible(isVisible: false);
		BackpackPanel?.ClearItemSelected();
	}
}
