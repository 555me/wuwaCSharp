using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle.View;

public class EncirclePlayMapItemView : UiPanelBase
{
	private int? PosX;

	private int? PosY;

	private LevelSequencePlayer? ViewSequencePlayer;

	private Nullable Type;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickedMapButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Type = null;
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void SetPos(int x, int y)
	{
		PosX = x;
		PosY = y;
	}

	public Nullable GetType2()
	{
		return Type;
	}

	private void SetTexture(string? path)
	{
		UUISprite sprite = GetSprite(1);
		SetSpriteByPath(path, sprite, setSize: false);
	}

	public void ChangeNorMap(int mapId, int? posKey = null)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		string bgPath = ActivityEncircleConfig.Instance.GetMapItemResource(mapId);
		Nullable oldType = Type;
		Nullable type = ActivityEncircleConfig.Instance.GetMapItemType(mapId);
		Type = type;
		bool flag = type == (Nullable)0;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)((!flag) ? 2 : 0), false, false, false);
		}
		TTimerAction val = (float _) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			InitSequenceState();
			bool flag2 = HandlePlainState(type.Value, oldType);
			HandleWallState(type.Value, oldType);
			HandleTrapState(type.Value, oldType);
			HandleDifficultyWallState(type.Value, oldType);
			if (type == (Nullable)4 && posKey.HasValue)
			{
				int currentRound = EncirclePlayLevelController.Instance.GetCurrentRound();
				int limitRound = EncirclePlayLevelController.Instance.GetLimitWallByPosKey(posKey.Value).LimitRound;
				string limitWallPath = GetLimitWallPath(limitRound - currentRound);
				SetTexture(limitWallPath);
			}
			else if (!flag2)
			{
				SetTexture(bgPath);
			}
		};
		if (type == (Nullable)2 && oldType == (Nullable)3)
		{
			TimerSystem.GameplayTimeInstance.Delay(val, 500f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			val.Invoke(0f);
		}
	}

	private bool HandlePlainState(EncircleHexType type, Nullable oldType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if ((int)type == 0 && oldType == (Nullable)4)
		{
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetAlpha(0f);
			}
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			ViewSequencePlayer.PlayLevelSequenceByName("Ice");
			result = true;
		}
		return result;
	}

	private void HandleWallState(EncircleHexType type, Nullable oldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)type == 1)
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			ViewSequencePlayer.PlayLevelSequenceByName("Start");
		}
	}

	private void HandleTrapState(EncircleHexType type, Nullable oldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)type == 3)
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
	}

	private void HandleDifficultyWallState(EncircleHexType type, Nullable oldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)type == 6)
		{
			UUISprite? sprite = GetSprite(5);
			if (sprite != null)
			{
				((UUIItem)sprite).SetAlpha(1f);
			}
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			EncirclePlayLevelController.Instance.IncreaseDifficultyRound();
		}
	}

	private void InitSequenceState()
	{
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha(0f);
		}
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetAlpha(0f);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetAlpha(1f);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		ViewSequencePlayer?.StopSequenceByKey("Next", needEvent: true, toLastFrame: true);
	}

	public void ShowMonsterMoveEffect(bool value)
	{
		if (value)
		{
			ViewSequencePlayer?.PlayOrReplaySequenceByName("Next");
		}
		else
		{
			ViewSequencePlayer?.StopSequenceByKey("Next", needEvent: true, toLastFrame: true);
		}
	}

	private string? GetLimitWallPath(int round)
	{
		return round switch
		{
			1 => "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity31/Encircle/Map/SP_EncircleMapBarrierInitialLimited1.SP_EncircleMapBarrierInitialLimited1", 
			2 => "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity31/Encircle/Map/SP_EncircleMapBarrierInitialLimited2.SP_EncircleMapBarrierInitialLimited2", 
			_ => null, 
		};
	}

	protected override void OnBeforeDestroy()
	{
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	private void OnClickedMapButton(EToggleState state)
	{
		if (!EncirclePlayLevelController.Instance.ClickMapItem(PosX, PosY))
		{
			SetTabToggle((EToggleState)0);
		}
	}

	public void ShowSuccess()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (Type.HasValue && Type == (Nullable)1)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
	}

	public void SetTabToggle(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, false, false, false);
	}
}
