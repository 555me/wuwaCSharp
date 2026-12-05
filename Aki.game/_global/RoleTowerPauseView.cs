using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerPauseView : UiViewBase
{
	private static class EChildType
	{
		public const int TxtLevelValue = 0;

		public const int TxtRemainTime = 1;

		public const int BtnBuffLook = 2;

		public const int PnlTeamLayout = 3;

		public const int UiItemRoleAvatarBtn = 4;

		public const int BtnLook = 5;

		public const int PnlStar = 6;

		public const int UiItemStarNow = 7;

		public const int TxtVisionLevel = 8;

		public const int UiItemRestar = 9;

		public const int UiItemSaveCurr = 10;

		public const int UiItemExit = 11;

		public const int UiItemCaption = 12;

		public const int UiItemToken = 13;

		public const int BtnSaveLeave = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPauseView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals7.GetItem(12));
					CS_0024_003C_003E8__locals7.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals7.CloseMe();
					});
					CS_0024_003C_003E8__locals7.TokenItem = new RoleTowerPauseTokenItem();
					UniTask val = CS_0024_003C_003E8__locals7.TokenItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals7.GetItem(13)).GetOwner());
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

	private GenericLayout<RoleTowerPauseAvatarItem, int>? TeamLayout;

	private GenericLayout<RoleTowerPauseStarItem, bool>? StarLayout;

	private PopupCaptionItem? Caption;

	private RoleTowerPauseTokenItem? TokenItem;

	public RoleTowerPauseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickBuffLook)),
			(5, new Action(OnClickLook)),
			(9, new Action(OnClickRetry)),
			(10, new Action(OnClickSaveExit)),
			(11, new Action(OnClickSettleExit)),
			(14, new Action(OnClickSaveLeave))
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
		TeamLayout = new GenericLayout<RoleTowerPauseAvatarItem, int>((UUILayoutBase)(object)GetHorizontalLayout(3), () => new RoleTowerPauseAvatarItem());
		StarLayout = new GenericLayout<RoleTowerPauseStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(6), () => new RoleTowerPauseStarItem());
	}

	protected override void OnBeforeShow()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		RefreshOverview();
		RefreshTeam();
		RefreshStar();
		TokenItem?.Refresh();
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(RoleTowerModel.Instance.GetEquipTokenId() > 0);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TokenItem?.Destroy();
		TokenItem = null;
	}

	private void RefreshOverview()
	{
		RoleTowerModel.Instance.GetCurBattleFloorId();
		int currentFloorIndex = RoleTowerModel.Instance.GetCurrentFloorIndex();
		int levelTotalFloorCount = RoleTowerModel.Instance.GetLevelTotalFloorCount(RoleTowerModel.Instance.CurSelectLevel);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"{currentFloorIndex}/{levelTotalFloorCount}", true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(RoleTowerTimeUtil.Format(RoleTowerModel.Instance.GetDungeonRemainTime()), true);
		}
		UUIText? text3 = GetText(8);
		if (text3 != null)
		{
			text3.SetText($"Lv.{RoleTowerModel.Instance.GetCurEchoLevel()}", true);
		}
	}

	private void RefreshTeam()
	{
		List<int> list = new List<int>();
		ERoleTowerSlotType[] array = new ERoleTowerSlotType[3]
		{
			ERoleTowerSlotType.Main,
			ERoleTowerSlotType.Assist1,
			ERoleTowerSlotType.Assist2
		};
		foreach (ERoleTowerSlotType slot in array)
		{
			int slotRoleId = RoleTowerModel.Instance.GetSlotRoleId(slot);
			if (slotRoleId > 0)
			{
				list.Add(slotRoleId);
			}
		}
		TeamLayout?.RefreshByData(list);
	}

	private void RefreshStar()
	{
		int curTeamStar = RoleTowerModel.Instance.GetCurTeamStar();
		int slotRoleId = RoleTowerModel.Instance.GetSlotRoleId(ERoleTowerSlotType.Main);
		int num = 0;
		if (slotRoleId > 0)
		{
			num = RoleTowerModel.Instance.GetStarCfgListByRole(slotRoleId).Count;
		}
		List<bool> list = new List<bool>();
		for (int i = 0; i < num; i++)
		{
			list.Add(i < curTeamStar);
		}
		StarLayout?.RefreshByData(list);
	}

	private void OnClickBuffLook()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		int equipTokenId = RoleTowerModel.Instance.GetEquipTokenId();
		if (equipTokenId > 0)
		{
			Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(equipTokenId);
			if (tokenCfg.HasValue)
			{
				ItemController instance = ItemController.Instance;
				RoleTowerToken value = tokenCfg.Value;
				instance.OpenItemTipsByItemId(value.ItemId, canSkip: true, null, hideNum: true);
			}
		}
	}

	private void OnClickLook()
	{
		RoleTowerModel.Instance.OpenStarEchoView(ERoleTowerStarEchoTab.Star);
	}

	private void OnClickRetry()
	{
		RoleTowerModel.Instance.ConfirmStageRetry(() =>
		{
			CloseMe();
		});
	}

	private void OnClickSaveExit()
	{
		RoleTowerModel.Instance.OpenCheckPointView();
		CloseMe();
	}

	private void OnClickSettleExit()
	{
		RoleTowerModel.Instance.ConfirmSettleExit(() =>
		{
			CloseMe();
		});
	}

	private void OnClickSaveLeave()
	{
		RoleTowerModel.Instance.OpenSaveExitConfirmView();
	}
}
