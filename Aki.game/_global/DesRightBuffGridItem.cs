using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class DesRightBuffGridItem : GridProxyAbstract<int>
{
	private class EBuffItemSubComponent
	{
		public const int BuffItemRoot = 0;

		public const int TexBg = 1;

		public const int TexIcon = 2;

		public const int TxtDesc = 3;

		public const int TxtNum = 4;
	}

	public int DeTermId;

	public Action<int>? OnClickCallBack;

	public Action<int, bool>? OnBuffStateChange;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (RootItem != null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		DeTermId = data;
		Nullable config = ConfigBabelTowerDeTermById.GetConfig(data, true);
		if (config.HasValue)
		{
			BabelTowerDeTerm value = config.Value;
			UUIText text = GetText(3);
			if (text != null)
			{
				LguiUtil.Instance.SetLocalTextNew(text, value.DesText);
			}
			UUIText text2 = GetText(4);
			if (text2 != null)
			{
				text2.SetText(value.Star.ToString() ?? "", true);
			}
			UUITexture texture = GetTexture(2);
			if (texture != null)
			{
				SetTextureByPath(value.Texture, texture);
			}
			UUITexture texture2 = GetTexture(1);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(gridIndex % 2 == 0);
			}
		}
	}

	public void PlayStartSequence()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("Start");
		}
	}

	public void PlayCloseSequence()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("Close");
		}
	}

	private void OnClickBtn()
	{
		OnClickCallBack?.Invoke(DeTermId);
	}
}
