using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankItemV2 : GridProxyAbstract<TowerDefenseRankItemData>
{
	protected class ERankItemComponent
	{
		public const int RankBgTex = 0;

		public const int TopThreeRankTxt = 1;

		public const int OtherRankTxt = 2;

		public const int EmptyItem = 3;

		public const int NameTxt = 4;

		public const int OnlineLayout = 5;

		public const int OnlineItem = 6;

		public const int TimeTxt = 7;

		public const int FormationLayout = 8;

		public const int FormationItem = 9;

		public const int EmptyTxt = 10;

		public const int ReviewButton = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshFormation_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankItemV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankItemV2 towerDefenseRankItemV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIText? text = towerDefenseRankItemV.GetText(10);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(false);
					}
					UUIItem? rootUiItem = towerDefenseRankItemV.FormationLayout.GetRootUiItem();
					if (rootUiItem != null)
					{
						rootUiItem.SetUIActive(true);
					}
					UniTask val = towerDefenseRankItemV.FormationLayout.RefreshByDataAsync(towerDefenseRankItemV.RankItemData.RoleDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshFormation_003Ed__12>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshPlayerName_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankItemV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankItemV2 towerDefenseRankItemV = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				bool isOnline = towerDefenseRankItemV.RankItemData.IsOnline;
				UUIText text = towerDefenseRankItemV.GetText(4);
				((UUIItem)text).SetUIActive(!isOnline);
				UUIItem? rootUiItem = towerDefenseRankItemV.OnlineNameLayout.GetRootUiItem();
				if (rootUiItem != null)
				{
					rootUiItem.SetUIActive(isOnline);
				}
				if (isOnline)
				{
					UniTask val2 = towerDefenseRankItemV.OnlineNameLayout.RefreshByDataAsync(towerDefenseRankItemV.RankItemData.GetPlayerNameList());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPlayerName_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00c2;
				}
				string playerName = towerDefenseRankItemV.RankItemData.GetPlayerNameList()[0].PlayerName;
				if (StringUtils.IsBlank(playerName))
				{
					LguiUtil.Instance.SetLocalTextNew(text, "OnlineGymnasium_AnonymityName");
				}
				else
				{
					text.SetText(playerName, true);
				}
				goto end_IL_000e;
				IL_00c2:
				val.GetResult();
				end_IL_000e:;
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

	private GenericLayout<TowerDefenseRankOnlineItem, ITowerDefenseRankPlayerName> OnlineNameLayout;

	private GenericLayout<TowerDefenseRankFormationItemV2, TowerDefenseRankRoleData> FormationLayout;

	protected TowerDefenseRankItemData RankItemData;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUILayoutBase));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUILayoutBase));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (11, new Action(OnReviewClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(5);
		Func<TowerDefenseRankOnlineItem> gridProxyCreateFunction = InitOnlineItem;
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		OnlineNameLayout = new GenericLayout<TowerDefenseRankOnlineItem, ITowerDefenseRankPlayerName>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUILayoutBase? layoutBase2 = GetLayoutBase(8);
		Func<TowerDefenseRankFormationItemV2> gridProxyCreateFunction2 = InitFormationItem;
		AActor owner2 = ((UActorComponent)GetItem(9)).GetOwner();
		FormationLayout = new GenericLayout<TowerDefenseRankFormationItemV2, TowerDefenseRankRoleData>(layoutBase2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
	}

	private TowerDefenseRankOnlineItem InitOnlineItem()
	{
		return new TowerDefenseRankOnlineItem();
	}

	private TowerDefenseRankFormationItemV2 InitFormationItem()
	{
		return new TowerDefenseRankFormationItemV2();
	}

	private void RefreshEmpty()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(1)).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		GetItem(3).SetUIActive(true);
		UUIItem? rootUiItem = OnlineNameLayout.GetRootUiItem();
		if (rootUiItem != null)
		{
			rootUiItem.SetUIActive(false);
		}
		string text = PlayerInfoModel.Instance.GetAccountName() ?? string.Empty;
		UUIText? text2 = GetText(4);
		text2.SetText(text, true);
		((UUIItem)text2).SetUIActive(true);
		((UUIItem)GetText(7)).SetUIActive(false);
		UUIItem? rootUiItem2 = FormationLayout.GetRootUiItem();
		if (rootUiItem2 != null)
		{
			rootUiItem2.SetUIActive(false);
		}
		UUIText? text3 = GetText(10);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(true);
		}
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		RefreshRankBg();
	}

	protected virtual void RefreshRankBg()
	{
		UUITexture texture = GetTexture(0);
		if (!RankItemData.IsTopThree)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(RankItemData.RankBg);
		SetTextureByPath(resourcePath, texture);
	}

	private void RefreshRankNum()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		bool isTopThree = RankItemData.IsTopThree;
		UUIText text = GetText(1);
		UUIText text2 = GetText(2);
		((UUIItem)text).SetUIActive(isTopThree);
		((UUIItem)text2).SetUIActive(!isTopThree && RankItemData.IsInRank);
		GetItem(3).SetUIActive(!RankItemData.IsInRank);
		if (isTopThree)
		{
			text.SetText(RankItemData.Rank.ToString(), true);
			text.outlineColor = FColor.FromHex(RankItemData.TopThreeNumColor);
		}
		else if (RankItemData.IsInRank)
		{
			text2.SetText(RankItemData.Rank.ToString(), true);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerName_003Ed__10))]
	public UniTask RefreshPlayerName()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPlayerName_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPlayerName_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTimeScore()
	{
		UUIText? text = GetText(7);
		((UUIItem)text).SetUIActive(true);
		string timeDataFormat = TimeUtil.Instance.GetTimeDataFormat(RankItemData.PassTime);
		text.SetText(timeDataFormat, true);
	}

	[AsyncStateMachine(typeof(_003CRefreshFormation_003Ed__12))]
	private UniTask RefreshFormation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshFormation_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshFormation_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(TowerDefenseRankItemData data, bool isSelected, int gridIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		RankItemData = data;
		if (data.IsEmpty)
		{
			RefreshEmpty();
			return;
		}
		RefreshRankBg();
		RefreshRankNum();
		RefreshPlayerName();
		RefreshTimeScore();
		RefreshFormation();
		RefreshReviewButton();
	}

	protected virtual void RefreshReviewButton()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(RankItemData.IsOnline);
		}
	}

	private void OnReviewClick()
	{
		List<ISolarSpeedRolePanelData> list = new List<ISolarSpeedRolePanelData>();
		int? id = PlayerInfoModel.Instance.GetId();
		RepeatedField<TowerDefencePassPlayerInfo> playerPassInfo = RankItemData.ServerData.PlayerPassInfo;
		int i = 0;
		for (int count = playerPassInfo.Count; i < count; i++)
		{
			TowerDefencePassPlayerInfo val = playerPassInfo[i];
			int playerId = val.PlayerId;
			bool flag = playerId == id;
			foreach (TowerDefenceRolePassInfo role in val.RoleList)
			{
				List<ITowerDefenseRoleDescData> list2 = new List<ITowerDefenseRoleDescData>();
				foreach (TowerDefenceBattleScoreInfo score in role.ScoreList)
				{
					list2.Add(new TowerDefenseRoleDescData
					{
						Title = score.Id,
						Count = score.Score
					});
				}
				TowerDefenseRolePanelData item = new TowerDefenseRolePanelData
				{
					Rank = 0,
					PlayerId = playerId,
					IsAddButtonAvailable = (!flag && !FriendModel.Instance.IsMyFriend(playerId)),
					IsSelf = flag,
					BgPath = SolarSpeedDefine.rankBgPathMap[0],
					MedalColorHex = SolarSpeedDefine.medalColorHex[0],
					FxColorHex = SolarSpeedDefine.fxColorHex[0],
					PlayerIndexIconPath = (flag ? SolarSpeedDefine.playerIndexSelfIconMap[i] : SolarSpeedDefine.playerIndexIconMap[i]),
					NameText = val.Name,
					IconData = new SolarSpeedRoleIconPanelData
					{
						IconPath = PersonalModel.Instance.GetPlayerHeadData(val.HeadId, needLog: false).GetRoleHeadIconCircle()
					},
					BestTitle = role.Title,
					DescDataList = list2
				};
				list.Add(item);
			}
		}
		SolarSpeedResultViewData param = new SolarSpeedResultViewData
		{
			TitleId = "TowerDefenceSettlement01",
			RoleDataList = list,
			PanelType = () => new TowerDefenseRolePanel(),
			ConfirmClick = () =>
			{
				UiManager.Instance.CloseView(EUiViewName.SolarSpeedResultView);
			}
		};
		UiManager.Instance.OpenView(EUiViewName.SolarSpeedResultView, param);
	}

	public bool IsSelfItem()
	{
		return RankItemData.IsSelfInData;
	}
}
