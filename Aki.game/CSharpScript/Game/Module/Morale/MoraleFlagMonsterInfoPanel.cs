using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Morale.Data;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleFlagMonsterInfoPanel : UiPanelBase
{
	private class EChildType
	{
		public const int TextureDifficulty = 0;

		public const int ArtTxtLv = 1;

		public const int SpriteFinish = 2;

		public const int ItemTipsHighDifficulty = 3;

		public const int ItemDescPanel = 4;

		public const int ItemRewardPanel = 5;

		public const int ItemTipsRoot = 6;

		public const int ItemTipsWarning = 7;

		public const int ItemTipsCanReceived = 8;

		public const int ItemButtonComponent = 9;

		public const int TextTipsWarning = 10;

		public const int TextTipsCanReceived = 11;

		public const int TextureIcon = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleFlagMonsterInfoPanel _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleFlagMonsterInfoPanel moraleFlagMonsterInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = moraleFlagMonsterInfoPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__6>(ref val2, ref this);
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
				moraleFlagMonsterInfoPanel.Sequence = new LevelSequencePlayer(moraleFlagMonsterInfoPanel.RootItem);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleFlagMonsterInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleFlagMonsterInfoPanel moraleFlagMonsterInfoPanel = _003C_003E4__this;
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
						goto IL_0155;
					}
					val2 = ((UiPanelBase)moraleFlagMonsterInfoPanel).OnBeforeStartAsync();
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
				moraleFlagMonsterInfoPanel.GetItem(6).SetUIActive(true);
				UUIItem item = moraleFlagMonsterInfoPanel.GetItem(4);
				moraleFlagMonsterInfoPanel.DescriptionComponent = new ActivityDescriptionTypeA();
				UUIItem item2 = moraleFlagMonsterInfoPanel.GetItem(5);
				moraleFlagMonsterInfoPanel.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
				UUIItem item3 = moraleFlagMonsterInfoPanel.GetItem(9);
				moraleFlagMonsterInfoPanel.BtnTrackOrTeleportComponent = new ButtonItem(item3);
				val2 = UniTask.WhenAll(new UniTask[2]
				{
					moraleFlagMonsterInfoPanel.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
					moraleFlagMonsterInfoPanel.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0155;
				IL_0155:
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

	public MoraleAreaFlagData FlagData;

	public ActivityDescriptionTypeA DescriptionComponent;

	public ActivityRewardList<CommonItemSmallItemGrid, TItem> RewardListComponent;

	public ButtonItem BtnTrackOrTeleportComponent;

	public LevelSequencePlayer? Sequence;

	[AsyncStateMachine(typeof(_003CInit_003Ed__6))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUITexture))
		};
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

	public void OnBtnTrack()
	{
		int markId = FlagData.Config.MarkId;
		if (markId > 0)
		{
			if (MoraleConfig.Instance.GetMoraleMarkIsAutoTrack() && !MapModel.Instance.IsMarkTracking(markId))
			{
				MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
				{
					MarkType = EMarkType.CommonGamePlay,
					MarkId = markId,
					Track = true
				});
			}
			SkipTaskManager.Run(ESkipName.SkipToMapTempMark, markId);
		}
	}

	public void OnBtnTeleport()
	{
		WorldMapController.Instance.TryTeleport(FlagData.Config.MarkId, () =>
		{
			UiManager.Instance.ResetToBattleView();
		});
	}

	public void UpdateData(MoraleAreaFlagData flagData)
	{
		FlagData = flagData;
		UUITexture texture = GetTexture(12);
		string monsterIconPath = FlagData.Config.MonsterIconPath;
		SetTextureByPath(monsterIconPath, texture);
		GetArtText(1).SetText(FlagData.Config.MaxMonsterLv.ToString());
		UpdateLvDiffBg();
		UUISprite? sprite = GetSprite(2);
		bool isActive = FlagData.IsActive;
		((UUIItem)sprite).SetUIActive(isActive);
		DescriptionComponent.SetContentByTextId(FlagData.Config.MonsterDesc);
		UpdateRewardList();
		bool flag = FlagData.HasBoxCanGet();
		GetItem(8).SetUIActive(flag);
		if (flag)
		{
			GetText(11).ShowTextNew("Morale_title_9");
		}
		bool flag2 = FlagData.IsLowMoraleLv();
		GetItem(7).SetUIActive(flag2);
		if (flag2)
		{
			GetText(10).ShowTextNew("Morale_title_7");
		}
		bool uIActive = FlagData.IsHighDifficultyChallenge();
		GetItem(3).SetUIActive(uIActive);
		UpdateTrackOrTeleport();
	}

	public void UpdateLvDiffBg()
	{
		int maxMonsterLv = FlagData.Config.MaxMonsterLv;
		switch (MoraleBattleModel.Instance.GetMoraleLevelDiffType(maxMonsterLv))
		{
		case EMoraleLevelDiffType.Easy:
			SetLvDiffBg("T_EnemyMoraleLevelGrayBg");
			break;
		case EMoraleLevelDiffType.Normal:
			SetLvDiffBg("T_EnemyMoraleLevelYellowBg");
			break;
		case EMoraleLevelDiffType.Hard:
			SetLvDiffBg("T_EnemyMoraleLevelRedBg");
			break;
		}
	}

	public void SetLvDiffBg(string resId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		UUITexture texture = GetTexture(0);
		SetTextureByPath(resourcePath, texture);
	}

	public void UpdateRewardList()
	{
		List<TItem> rewardItemList = GetRewardItemList();
		if (rewardItemList.Count <= 0)
		{
			RewardListComponent.SetActive(visibility: false);
			return;
		}
		RewardListComponent.SetActive(visibility: true);
		RewardListComponent.SetTitleByTextId("Morale_title_18");
		RewardListComponent.InitGridLayout(InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(rewardItemList);
	}

	public List<TItem> GetRewardItemList()
	{
		int boxRewardId = FlagData.Config.BoxRewardId;
		if (boxRewardId <= 0)
		{
			return new List<TItem>();
		}
		return RewardConfig.Instance.GetDropPackagePreviewItemList(boxRewardId);
	}

	private CommonItemSmallItemGrid InitCommonGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = ShowReceivedCallBack
		};
	}

	private bool ShowReceivedCallBack(TItem data)
	{
		return FlagData.IsGetBox;
	}

	public void PlayEnter()
	{
		Sequence?.PlaySequencePurely("Start");
	}

	public void UpdateTrackOrTeleport()
	{
		bool flag = MoraleModel.Instance.IsMoraleGameOver();
		bool isGetBox = FlagData.IsGetBox;
		bool active = !(flag & isGetBox);
		BtnTrackOrTeleportComponent.SetActive(active);
		bool flag2 = FlagMarkIsCanTeleport();
		BtnTrackOrTeleportComponent.SetFunction(flag2 ? ((Action<int>)((int _) =>
		{
			OnBtnTeleport();
		})) : ((Action<int>)((int _) =>
		{
			OnBtnTrack();
		})));
		BtnTrackOrTeleportComponent.SetShowText(flag2 ? "Text_TeleportFastMove_Text" : "Morale_title_6");
	}

	public bool FlagMarkIsCanTeleport()
	{
		int markId = FlagData.Config.MarkId;
		return MapModel.Instance.MapMarkIsCanTeleport(markId);
	}
}
