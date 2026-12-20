using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

internal sealed class DiceGameEmotePanel : UiPanelBase
{
	private enum EComponents
	{
		EmoteGridLayout,
		EmoteItemTemplate,
		InstructionText
	}

	private GenericLayout<DiceGameEmoteButton, DiceGameEmoteItemData>? Emotes;

	internal Action<int>? OnSelect;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIGridLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UUIGridLayout? gridLayout = GetGridLayout(0);
		Func<DiceGameEmoteButton> gridProxyCreateFunction = () => new DiceGameEmoteButton();
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Emotes = new GenericLayout<DiceGameEmoteButton, DiceGameEmoteItemData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		return UniTask.CompletedTask;
	}

	internal void Refresh(IReadOnlyList<DiceGameEmoteConfig> emotes)
	{
		List<DiceGameEmoteItemData> list = new List<DiceGameEmoteItemData>();
		foreach (DiceGameEmoteConfig emote in emotes)
		{
			if (emote.Id > 0 && DiceGamePresentationConfig.IsValidAssetPath(emote.Icon))
			{
				int id = emote.Id;
				list.Add(new DiceGameEmoteItemData(emote, () =>
				{
					OnSelect?.Invoke(id);
				}));
			}
		}
		Emotes?.RefreshByData(list);
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(list.Count == 0);
		}
	}
}
