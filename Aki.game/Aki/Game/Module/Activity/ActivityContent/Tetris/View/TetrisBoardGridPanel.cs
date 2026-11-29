using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisBoardGridPanel(int row = 0, int column = 0) : UiPanelBase
{
	private static class EComponents
	{
		public const int GridBg = 0;

		public const int GridFrame = 1;

		public const int GridMask = 2;

		public const int GridIcon = 3;

		public const int Highlight = 4;

		public const int BigSeal = 5;

		public const int SmallSeal = 6;

		public const int EffectItem = 7;

		public const int MaskSprite = 8;

		public const int BigSealTexture = 9;

		public const int SmallSealTexture = 10;

		public const int GridIconBg = 11;

		public const int GridDecoration = 12;

		public const int GridIconGlow = 13;
	}

	public int Row = row;

	public int Column = column;

	public int ColorId = -1;

	private bool IsHighlightFrame;

	private LevelSequencePlayer ViewSequencePlayer;

	private readonly Dictionary<string, Action> SequenceCallbackMap = new Dictionary<string, Action>();

	private readonly Dictionary<string, Dictionary<string, Action>> SequencePlayEventCallbackMap = new Dictionary<string, Dictionary<string, Action>>();

	private static readonly string[][] SequencePriorityList;

	static TetrisBoardGridPanel()
	{
		SequencePriorityList = new string[3][]
		{
			new string[2] { "Bomb", "Bomb2" },
			new string[2] { "Remove", "Remove2" },
			new string[1] { "Up" }
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
		ViewSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (SequenceCallbackMap.Remove(sequenceName, out Action value))
		{
			value();
		}
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (SequencePlayEventCallbackMap.TryGetValue(sequenceName, out Dictionary<string, Action> value) && value.Remove(eventName, out var value2))
		{
			value2();
		}
	}

	public void Refresh(TetrisCellData data)
	{
		ColorId = data.ColorId;
		RefreshAttachment(data);
		RefreshBg(data);
		RefreshSeal(data);
	}

	public void RefreshWithColorId(int colorId, EBombType bombType = EBombType.None)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		if (colorId == -1)
		{
			return;
		}
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(colorId);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			UUISprite sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
				SetSpriteByPath(valueOrDefault.BgPath, sprite, setSize: false);
				((UUIItem)sprite).SetAlpha((bombType == EBombType.None) ? 1f : 0.3f);
			}
			UUISprite sprite2 = GetSprite(3);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(true);
				((UUIItem)sprite2).SetUIItemScale(FVector.OneVector);
				SetSpriteByPath(bombType switch
				{
					EBombType.Bomb => valueOrDefault.BombLargeIconPath, 
					EBombType.SuperBomb => valueOrDefault.SuperBombLargeIconPath, 
					_ => valueOrDefault.IconPath, 
				}, sprite2, setSize: false);
			}
			UUISprite? sprite3 = GetSprite(8);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetUIActive(false);
			}
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(6);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUISprite sprite4 = GetSprite(11);
			UUISprite sprite5 = GetSprite(12);
			UUISprite sprite6 = GetSprite(13);
			switch (bombType)
			{
			case EBombType.Bomb:
				((UUIItem)sprite4).SetUIActive(true);
				SetSpriteByPath(valueOrDefault.BombBgPath, sprite4, setSize: false);
				((UUIItem)sprite5).SetUIActive(true);
				((UUIItem)sprite5).SetColor(FColor.FromHex(valueOrDefault.BombDecorationChargeColorValue));
				((UUIItem)sprite6).SetUIActive(true);
				SetSpriteByPath(valueOrDefault.BombLargeIconPath, sprite6, setSize: false);
				break;
			case EBombType.SuperBomb:
				((UUIItem)sprite4).SetUIActive(true);
				SetSpriteByPath(valueOrDefault.SuperBombBgPath, sprite4, setSize: false);
				((UUIItem)sprite5).SetUIActive(true);
				((UUIItem)sprite5).SetColor(FColor.FromHex(valueOrDefault.BombDecorationChargeColorValue));
				((UUIItem)sprite6).SetUIActive(true);
				SetSpriteByPath(valueOrDefault.SuperBombLargeIconPath, sprite6, setSize: false);
				break;
			default:
				((UUIItem)sprite4).SetUIActive(false);
				((UUIItem)sprite5).SetUIActive(false);
				((UUIItem)sprite6).SetUIActive(false);
				break;
			}
		}
	}

	private void RefreshSeal(TetrisCellData data)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(data.ColorId);
		TetrisGem value;
		if (data.SealState == ESealState.Layer1)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUISprite sprite = GetSprite(3);
			if (sprite != null)
			{
				bool flag = data.BombType != EBombType.None || data.GemType != EGemType.None;
				((UUIItem)sprite).SetUIActive(flag);
				if (flag)
				{
					((UUIItem)sprite).SetUIItemScale(FVector.OneVector);
				}
			}
			value = gemConfig.Value;
			SetTextureByPath(value.OneSealPath, GetTexture(10));
		}
		else if (data.SealState == ESealState.Layer2)
		{
			UUIItem? item3 = GetItem(5);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(6);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUISprite sprite2 = GetSprite(3);
			if (sprite2 != null)
			{
				bool flag2 = data.BombType != EBombType.None || data.GemType != EGemType.None;
				((UUIItem)sprite2).SetUIActive(flag2);
				if (flag2)
				{
					((UUIItem)sprite2).SetUIItemScale(FVector.OneVector);
				}
			}
			value = gemConfig.Value;
			SetTextureByPath(value.TwoSealPath, GetTexture(9));
		}
		else
		{
			UUIItem? item5 = GetItem(6);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUIItem? item6 = GetItem(5);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
		}
	}

	private void RefreshAttachment(TetrisCellData data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(3);
		if (sprite != null)
		{
			string largeIconPath = data.GetLargeIconPath();
			if (!string.IsNullOrWhiteSpace(largeIconPath))
			{
				((UUIItem)sprite).SetUIActive(true);
				((UUIItem)sprite).SetUIItemScale(FVector.OneVector);
				((UUIItem)sprite).SetAlpha(1f);
				SetSpriteByPath(largeIconPath, sprite, setSize: false);
				UUISprite sprite2 = GetSprite(13);
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetUIActive(false);
					if (data.BombType != EBombType.None)
					{
						((UUIItem)sprite2).SetAlpha(1f);
						SetSpriteByPath(largeIconPath, sprite2, setSize: false);
					}
				}
			}
			else
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		UUISprite sprite3 = GetSprite(11);
		if (sprite3 != null)
		{
			string bombBgPath = data.GetBombBgPath();
			if (!string.IsNullOrWhiteSpace(bombBgPath))
			{
				((UUIItem)sprite3).SetUIActive(true);
				SetSpriteByPath(bombBgPath, sprite3, setSize: false);
			}
			else
			{
				((UUIItem)sprite3).SetUIActive(false);
			}
		}
		UUISprite sprite4 = GetSprite(12);
		if (sprite4 != null)
		{
			string bombDecorationColor = data.GetBombDecorationColor(isBombCharging: false);
			if (!string.IsNullOrWhiteSpace(bombDecorationColor))
			{
				((UUIItem)sprite4).SetUIActive(true);
				((UUIItem)sprite4).SetColor(FColor.FromHex(bombDecorationColor));
			}
			else
			{
				((UUIItem)sprite4).SetUIActive(false);
			}
		}
	}

	private void RefreshBg(TetrisCellData data)
	{
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			string bgPath = data.GetBgPath();
			if (!string.IsNullOrWhiteSpace(bgPath))
			{
				((UUIItem)sprite).SetUIActive(true);
				((UUIItem)sprite).SetAlpha(1f);
				SetSpriteByPath(bgPath, sprite, setSize: false);
			}
			else
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
	}

	public void ShowDragFrame(int colorId)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		IsHighlightFrame = true;
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		UUISprite? sprite3 = GetSprite(3);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUISprite? sprite4 = GetSprite(11);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetUIActive(false);
		}
		UUISprite? sprite5 = GetSprite(12);
		if (sprite5 != null)
		{
			((UUIItem)sprite5).SetUIActive(false);
		}
		UUISprite? sprite6 = GetSprite(13);
		if (sprite6 != null)
		{
			((UUIItem)sprite6).SetUIActive(false);
		}
		UUISprite frameSprite = GetSprite(1);
		if (frameSprite == null)
		{
			return;
		}
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(colorId);
		if (!gemConfig.HasValue)
		{
			return;
		}
		TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
		((UUIItem)frameSprite).SetUIActive(false);
		SetSpriteByPath(valueOrDefault.FramePath, frameSprite, setSize: false, null, (bool success) =>
		{
			if (success && IsHighlightFrame && ((UnrealObject)frameSprite).IsValid())
			{
				((UUIItem)frameSprite).SetUIActive(true);
			}
		});
	}

	public void HideDragFrame()
	{
		IsHighlightFrame = false;
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	public void SetMaskItemActive(bool active)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!active || ColorId == -1)
		{
			UUISprite? sprite = GetSprite(8);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(ColorId);
		TetrisGem value = gemConfig.Value;
		SetSpriteByPath(value.BgPath, GetSprite(8), setSize: false);
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(true);
		}
	}

	public void HideGrid()
	{
		IsHighlightFrame = false;
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		UUISprite? sprite3 = GetSprite(3);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
		UUISprite? sprite4 = GetSprite(1);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetUIActive(false);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUISprite? sprite5 = GetSprite(11);
		if (sprite5 != null)
		{
			((UUIItem)sprite5).SetUIActive(false);
		}
		UUISprite? sprite6 = GetSprite(12);
		if (sprite6 != null)
		{
			((UUIItem)sprite6).SetUIActive(false);
		}
		UUISprite? sprite7 = GetSprite(13);
		if (sprite7 != null)
		{
			((UUIItem)sprite7).SetUIActive(false);
		}
		ColorId = -1;
	}

	public void PlayAnim(string sequenceName, Action? onComplete = null)
	{
		if (onComplete != null)
		{
			SequenceCallbackMap[sequenceName] = onComplete;
		}
		string currentSequence = ViewSequencePlayer.GetCurrentSequence();
		if (currentSequence == sequenceName)
		{
			ViewSequencePlayer.ReplaySequenceByKey(sequenceName);
		}
		else if (CanSequenceOverride(sequenceName, currentSequence))
		{
			ViewSequencePlayer.StopPlayingSequence();
			ViewSequencePlayer.PlayLevelSequenceByName(sequenceName);
		}
	}

	public void PlayLevelSequenceByName(string sequenceName)
	{
		ViewSequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	public void StopPlayingSequence(string sequenceName)
	{
		if (ViewSequencePlayer.GetCurrentSequence() == sequenceName)
		{
			ViewSequencePlayer.StopPlayingSequence();
		}
	}

	public void PlaySequenceWithEvent(string sequenceName, string eventName, Action? onEvent = null, Action? onComplete = null)
	{
		if (onEvent != null)
		{
			if (SequencePlayEventCallbackMap.TryGetValue(sequenceName, out Dictionary<string, Action> value))
			{
				value[eventName] = onEvent;
			}
			else
			{
				SequencePlayEventCallbackMap[sequenceName] = new Dictionary<string, Action> { { eventName, onEvent } };
			}
		}
		PlayAnim(sequenceName, onComplete);
	}

	private bool CanSequenceOverride(string sequenceName1, string? sequenceName2)
	{
		if (sequenceName2 == null)
		{
			return true;
		}
		return GetSequencePriority(sequenceName1) <= GetSequencePriority(sequenceName2);
	}

	private int GetSequencePriority(string sequenceName)
	{
		for (int i = 0; i < SequencePriorityList.Length; i++)
		{
			if (Array.IndexOf(SequencePriorityList[i], sequenceName) >= 0)
			{
				return i + 1;
			}
		}
		return 0;
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		ViewSequencePlayer.Clear();
		ViewSequencePlayer = null;
		SequenceCallbackMap.Clear();
		foreach (Dictionary<string, Action> value in SequencePlayEventCallbackMap.Values)
		{
			value.Clear();
		}
		SequencePlayEventCallbackMap.Clear();
	}
}
