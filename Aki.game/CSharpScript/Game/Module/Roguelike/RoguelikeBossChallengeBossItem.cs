using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeBossItem : GridProxyAbstract<RoguelikeBossChallengeBossData>
{
	private class EComponents
	{
		public const int PnlUnlock = 0;

		public const int TexIcon = 1;

		public const int PnlFinished = 2;

		public const int TexBossAvatar = 3;

		public const int TexCurrArrow = 4;

		public const int SprSerialNum = 5;

		public const int SprArrow = 6;

		public const int PnlNorState = 7;

		public const int PnlRedState = 8;

		public const int TexEmptyIconRed = 9;

		public const int TexCurrArrowRed = 10;
	}

	public bool ShowCurrentArrow;

	protected RoguelikeBossChallengeBossData? CurrentData;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(RoguelikeBossChallengeBossData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		RefreshSpecialState(data.IsSpecial);
		RefreshState(data.State, data.IsSpecial);
		RefreshBossAvatar(data.Id, gridIndex);
		RefreshCurrentArrow(data.State, data.IsSpecial);
		RefreshSerialNum(gridIndex);
	}

	public void SetArrowVisible(bool visible)
	{
		((UUIItem)GetSprite(6)).SetUIActive(visible);
	}

	public bool IsCurrentBoss(int bossId)
	{
		RoguelikeBossChallengeBossData? currentData = CurrentData;
		if (currentData == null)
		{
			return false;
		}
		return currentData.Id == bossId;
	}

	public void PlaySwitchSequence()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Switch");
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		CurrentData = null;
	}

	private void RefreshSpecialState(bool isSpecial)
	{
		GetItem(7).SetUIActive(!isSpecial);
		GetItem(8).SetUIActive(isSpecial);
	}

	private void RefreshState(ERoguelikeBossChallengeBossState state, bool isSpecial)
	{
		BossChallengeStateVisibility stateVisibility = GetStateVisibility(state);
		if (stateVisibility != null)
		{
			GetItem(0).SetUIActive(stateVisibility.ShowUnlock);
			GetItem(2).SetUIActive(stateVisibility.ShowFinished);
			if (isSpecial)
			{
				((UUIItem)GetTexture(9)).SetUIActive(stateVisibility.ShowEmptyIcon);
			}
			else
			{
				((UUIItem)GetTexture(1)).SetUIActive(stateVisibility.ShowEmptyIcon);
			}
		}
	}

	private void RefreshBossAvatar(int bossId, int gridIndex)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (bossId == 0)
		{
			((UUIItem)GetTexture(3)).SetUIActive(false);
			return;
		}
		Nullable rogueTowerConfig = RoguelikeConfig.Instance.GetRogueTowerConfig(bossId);
		if (rogueTowerConfig.HasValue)
		{
			RogueTower value = rogueTowerConfig.Value;
			if (!string.IsNullOrEmpty(value.PreviewIcon))
			{
				value = rogueTowerConfig.Value;
				SetTextureShowUntilLoaded(value.PreviewIcon, GetTexture(3));
			}
		}
	}

	private void RefreshCurrentArrow(ERoguelikeBossChallengeBossState state, bool isSpecial)
	{
		bool flag = state == ERoguelikeBossChallengeBossState.Processing;
		((UUIItem)GetTexture(4)).SetUIActive((ShowCurrentArrow && !isSpecial) & flag);
		((UUIItem)GetTexture(10)).SetUIActive(ShowCurrentArrow & isSpecial & flag);
	}

	private void RefreshSerialNum(int gridIndex)
	{
		if (gridIndex >= 0)
		{
			string bossChallengeIndexResourceId = GetBossChallengeIndexResourceId(gridIndex);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(bossChallengeIndexResourceId);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetSpriteByPath(resourcePath, GetSprite(5), setSize: false);
			}
		}
	}

	private BossChallengeStateVisibility? GetStateVisibility(ERoguelikeBossChallengeBossState state)
	{
		return state switch
		{
			ERoguelikeBossChallengeBossState.Locked => new BossChallengeStateVisibility
			{
				ShowUnlock = false,
				ShowEmptyIcon = true,
				ShowFinished = false
			}, 
			ERoguelikeBossChallengeBossState.Processing => new BossChallengeStateVisibility
			{
				ShowUnlock = true,
				ShowEmptyIcon = false,
				ShowFinished = false
			}, 
			ERoguelikeBossChallengeBossState.Finished => new BossChallengeStateVisibility
			{
				ShowUnlock = true,
				ShowEmptyIcon = false,
				ShowFinished = true
			}, 
			_ => null, 
		};
	}

	private string GetBossChallengeIndexResourceId(int gridIndex)
	{
		return $"SP_RoguelikeBossChallengeIndex{gridIndex}";
	}
}
