using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerTokenView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EChildType
	{
		public const int UiItemCaption = 0;

		public const int ZoneScroll = 1;

		public const int UiItemZone = 2;

		public const int UiItemTips = 3;

		public const int NextPageRedDotItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerTokenView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			RoleTowerTokenView CS_0024_003C_003E8__locals28 = _003C_003E4__this;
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
						goto IL_018e;
					}
					CS_0024_003C_003E8__locals28.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals28.GetItem(0));
					CS_0024_003C_003E8__locals28.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals28.CloseMe();
					});
					RoleTowerModel.Instance.AddHomeBtnLeaveDungeonCallback(CS_0024_003C_003E8__locals28.UiBehaviourHomeBtn);
					CS_0024_003C_003E8__locals28.Caption.SetHelpBtnActive(state: false);
					CS_0024_003C_003E8__locals28.Caption.SetHomeBtnShowState(CS_0024_003C_003E8__locals28.Mode == ERoleTowerTokenViewMode.Codex);
					CS_0024_003C_003E8__locals28.ScrollView = new GenericScrollViewNew<RoleTowerTokenZoneItem, RoleTowerTokenZoneItemData>(CS_0024_003C_003E8__locals28.GetScrollViewWithScrollbar(1), CS_0024_003C_003E8__locals28.CreateZoneItem, null, isRefreshAsync: true);
					CS_0024_003C_003E8__locals28.TipsComponent = new ItemTipsWithButtonComponent();
					val2 = CS_0024_003C_003E8__locals28.TipsComponent.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals28.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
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
				CS_0024_003C_003E8__locals28.TipsComponent.SetVisible(isShow: false);
				CS_0024_003C_003E8__locals28.BuildZoneList();
				val2 = CS_0024_003C_003E8__locals28.ScrollView.RefreshByDataAsync(CS_0024_003C_003E8__locals28.ZoneList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_018e;
				IL_018e:
				val.GetResult();
				List<RoleTowerTokenZoneItem> scrollItemList = CS_0024_003C_003E8__locals28.ScrollView.GetScrollItemList();
				if (scrollItemList != null)
				{
					for (int num2 = 0; num2 < scrollItemList.Count; num2++)
					{
						scrollItemList[num2].UpdateTokenInfo();
					}
				}
				int jumpId = CS_0024_003C_003E8__locals28.OpenParam?.JumpTokenId ?? 0;
				RoleTowerTokenItemData roleTowerTokenItemData = CS_0024_003C_003E8__locals28.FindDefaultSelect(jumpId);
				if (roleTowerTokenItemData != null)
				{
					CS_0024_003C_003E8__locals28.OnItemClick(roleTowerTokenItemData);
				}
				CS_0024_003C_003E8__locals28.ScrollView.BindScrollValueChange(CS_0024_003C_003E8__locals28.OnScrollValueChange);
				UUIItem? item = CS_0024_003C_003E8__locals28.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				CS_0024_003C_003E8__locals28.RedDotDelayHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					CS_0024_003C_003E8__locals28.RedDotDelayHandle = null;
					CS_0024_003C_003E8__locals28.RefreshNextPageRedDot();
				}), 100f, (Stat)null, (string)null, true, 1f);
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

	private const int EquipBtnIndex = 0;

	private const float NextPageRedDotTolerance = 0.1f;

	private const int NextPageRedDotDelayMs = 100;

	private PopupCaptionItem? Caption;

	private GenericScrollViewNew<RoleTowerTokenZoneItem, RoleTowerTokenZoneItemData>? ScrollView;

	private ItemTipsWithButtonComponent? TipsComponent;

	private RoleTowerTokenItemData? SelectedData;

	private List<RoleTowerTokenZoneItemData> ZoneList = new List<RoleTowerTokenZoneItemData>();

	private TimerHandle? RedDotDelayHandle;

	private new RoleTowerTokenViewParams? OpenParam => base.OpenParam as RoleTowerTokenViewParams;

	private ERoleTowerTokenViewMode Mode => OpenParam?.Mode ?? ERoleTowerTokenViewMode.Codex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (Mode != ERoleTowerTokenViewMode.Codex)
		{
			RoleTowerModel.Instance.ClearAllTokenNew();
		}
		if (RedDotDelayHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RedDotDelayHandle);
			RedDotDelayHandle = null;
		}
		ScrollView?.UnBindScrollValueChange();
		TipsComponent?.Destroy();
		TipsComponent = null;
		Caption = null;
	}

	private void OnScrollValueChange(FVector2D _)
	{
		RefreshNextPageRedDot();
	}

	private void RefreshNextPageRedDot()
	{
		UUIItem item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(HasNewTokenBelow());
		}
	}

	private bool HasNewTokenBelow()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		if (ScrollView == null)
		{
			return false;
		}
		for (int i = 0; i < ZoneList.Count; i++)
		{
			List<RoleTowerTokenItemData> tokenList = ZoneList[i].TokenList;
			for (int j = 0; j < tokenList.Count; j++)
			{
				if (IsNewTagVisible(tokenList[j]))
				{
					UUIItem val = ScrollView.GetScrollItemByIndex(i)?.GetTokenUiItemByIndex(j);
					if (val == null || (int)ScrollView.IsItemInViewport(val, 0.1f) == 2)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool IsNewTagVisible(RoleTowerTokenItemData data)
	{
		if (data.Mode != ERoleTowerTokenViewMode.Codex && !data.IsRecommend)
		{
			return RoleTowerModel.Instance.GetTokenState(data.TokenId)?.IsNew ?? false;
		}
		return false;
	}

	private void BuildZoneList()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		bool isCodex = Mode == ERoleTowerTokenViewMode.Codex;
		HashSet<int> recommendTokenSet = GetRecommendTokenSet();
		ZoneList = new List<RoleTowerTokenZoneItemData>();
		foreach (RoleTowerTokenZone tokenZoneCfg in RoleTowerModel.Instance.GetTokenZoneCfgList())
		{
			RoleTowerTokenZone current = tokenZoneCfg;
			IReadOnlyList<RoleTowerToken> tokenCfgListByZone = RoleTowerModel.Instance.GetTokenCfgListByZone(current.Id);
			List<RoleTowerTokenItemData> list = new List<RoleTowerTokenItemData>();
			foreach (RoleTowerToken item in tokenCfgListByZone)
			{
				RoleTowerToken current2 = item;
				list.Add(new RoleTowerTokenItemData
				{
					TokenId = current2.Id,
					Mode = Mode,
					IsRecommend = (!isCodex && recommendTokenSet.Contains(current2.Id))
				});
			}
			list.Sort((RoleTowerTokenItemData a, RoleTowerTokenItemData b) =>
			{
				if (!isCodex)
				{
					int tokenCount = RoleTowerModel.Instance.GetTokenCount(a.TokenId);
					int tokenCount2 = RoleTowerModel.Instance.GetTokenCount(b.TokenId);
					int num = ((tokenCount <= 0) ? 1 : 0);
					int num2 = ((tokenCount2 <= 0) ? 1 : 0);
					if (num != num2)
					{
						return num - num2;
					}
				}
				return a.TokenId - b.TokenId;
			});
			if (list.Count > 0)
			{
				ZoneList.Add(new RoleTowerTokenZoneItemData
				{
					ZoneId = current.Id,
					Title = current.Title,
					TokenList = list
				});
			}
		}
	}

	private HashSet<int> GetRecommendTokenSet()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		if (Mode == ERoleTowerTokenViewMode.Codex)
		{
			return hashSet;
		}
		Nullable stageCfgByFloor = RoleTowerModel.Instance.GetStageCfgByFloor(OpenParam?.FloorId ?? 0);
		if (!stageCfgByFloor.HasValue)
		{
			return hashSet;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			RoleTowerStage value = stageCfgByFloor.Value;
			if (num2 >= value.RecommendTokenIdsLength)
			{
				break;
			}
			value = stageCfgByFloor.Value;
			hashSet.Add(value.RecommendTokenIds(num));
			num++;
		}
		return hashSet;
	}

	private RoleTowerTokenItemData? FindDefaultSelect(int jumpId)
	{
		RoleTowerTokenItemData roleTowerTokenItemData = null;
		foreach (RoleTowerTokenZoneItemData zone in ZoneList)
		{
			foreach (RoleTowerTokenItemData token in zone.TokenList)
			{
				if (roleTowerTokenItemData == null)
				{
					roleTowerTokenItemData = token;
				}
				if (jumpId > 0 && token.TokenId == jumpId)
				{
					return token;
				}
			}
		}
		return roleTowerTokenItemData;
	}

	private RoleTowerTokenZoneItem CreateZoneItem()
	{
		return new RoleTowerTokenZoneItem
		{
			OnItemClickCallback = OnItemClick
		};
	}

	private void OnItemClick(RoleTowerTokenItemData data)
	{
		bool flag = SelectedData == null;
		bool flag2 = !flag && SelectedData != data;
		foreach (RoleTowerTokenZoneItemData zone in ZoneList)
		{
			foreach (RoleTowerTokenItemData token in zone.TokenList)
			{
				token.IsSelected = token == data;
			}
		}
		SelectedData = data;
		RefreshTips(data);
		RefreshEquipButton(data);
		RoleTowerTokenData tokenState = RoleTowerModel.Instance.GetTokenState(data.TokenId);
		if (!flag && tokenState != null && tokenState.IsNew)
		{
			tokenState.IsNew = false;
			RefreshNextPageRedDot();
		}
		List<RoleTowerTokenZoneItem> list = ScrollView?.GetScrollItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].UpdateTokenInfo();
				list[i].UpdateTokenSelected();
			}
		}
		if (flag2)
		{
			PlaySequence("Switch");
		}
	}

	private void RefreshTips(RoleTowerTokenItemData data)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(data.TokenId);
		if (!tokenCfg.HasValue)
		{
			return;
		}
		RoleTowerToken value = tokenCfg.Value;
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(value.ItemId);
		if (tipsDataById != null)
		{
			bool flag = Mode == ERoleTowerTokenViewMode.Codex;
			int tokenId = data.TokenId;
			if (tipsDataById is TipsMaterialData tipsMaterialData)
			{
				tipsMaterialData.Num = RoleTowerModel.Instance.GetTokenCount(tokenId);
			}
			TipsComponent.RefreshTips(tipsDataById);
			TipsComponent.SetTipsNumShow(!flag);
			TipsComponent.SetVisible(isShow: true);
		}
	}

	private void RefreshEquipButton(RoleTowerTokenItemData data)
	{
		TipsComponent.ClearButtonList();
		TipsComponent.SetLockStateVisible();
		if (Mode == ERoleTowerTokenViewMode.Codex)
		{
			return;
		}
		if (RoleTowerModel.Instance.GetEquipTokenId() > 0 && data.TokenId == RoleTowerModel.Instance.GetEquipTokenId())
		{
			TipsComponent.RefreshButton(BuildUnequipButtons());
		}
		else if (RoleTowerModel.Instance.IsOutOfBattleNoSave())
		{
			if (!RoleTowerModel.Instance.CanEquipToken(data.TokenId))
			{
				TipsComponent.SetLockStateVisible(isShow: true);
				TipsComponent.SetLockStateData(new ItemTipsLockStateData
				{
					TipsTextKey = "RoleTowerTokenCannotEquip_Text"
				});
			}
			else
			{
				TipsComponent.RefreshButton(BuildEquipButtons());
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoleTowerTokenViewConfirmBtn");
			}
		}
		else if (RoleTowerModel.Instance.GetTokenCount(data.TokenId) <= 0)
		{
			TipsComponent.SetLockStateVisible(isShow: true);
			TipsComponent.SetLockStateData(new ItemTipsLockStateData
			{
				TipsTextKey = "RoleTowerTokenNotEnough_Text"
			});
		}
		else
		{
			TipsComponent.RefreshButton(BuildEquipButtons());
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoleTowerTokenViewConfirmBtn");
		}
	}

	private List<IButtonInfo> BuildEquipButtons()
	{
		return new List<IButtonInfo>
		{
			new ButtonInfo
			{
				Function = OnClickEquip,
				Text = "RoleTowerEquipToken_Text",
				Index = 0
			}
		};
	}

	private void OnClickEquip(int _)
	{
		if (SelectedData != null && RoleTowerModel.Instance.CanEquipToken(SelectedData.TokenId))
		{
			RoleTowerModel.Instance.SetEquipToken(SelectedData.TokenId);
			CloseMe();
		}
	}

	private List<IButtonInfo> BuildUnequipButtons()
	{
		return new List<IButtonInfo>
		{
			new ButtonInfo
			{
				Function = OnClickUnequip,
				Text = "RoleTowerUnequipToken_Text",
				Index = 0
			}
		};
	}

	private void OnClickUnequip(int _)
	{
		RoleTowerModel.Instance.SetEquipToken(0);
		CloseMe();
	}
}
