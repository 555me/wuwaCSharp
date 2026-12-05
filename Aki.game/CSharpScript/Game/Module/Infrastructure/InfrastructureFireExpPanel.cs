using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureFireExpPanel : UiPanelBase
{
	private class EChildType
	{
		public const int BtnHelp = 0;

		public const int ArtText1 = 1;

		public const int ArtText2 = 2;

		public const int ArtText3 = 3;

		public const int ArtText4 = 4;

		public const int ArtText5 = 5;

		public const int ArtTextNext1 = 6;

		public const int ArtTextNext2 = 7;

		public const int ArtTextNext3 = 8;

		public const int ArtTextNext4 = 9;

		public const int ArtTextNext5 = 10;

		public const int ArtTextPre1 = 11;

		public const int ArtTextPre2 = 12;

		public const int ArtTextPre3 = 13;

		public const int ArtTextPre4 = 14;

		public const int ArtTextPre5 = 15;

		public const int PanelSeq = 16;
	}

	private List<int> CurrentFireExpArray = new List<int>();

	private LevelSequencePlayer SeqPlayer;

	private Action OnClickHelpCb;

	private Action OnDigitSequenceFinishCb;

	private readonly int[] numEnum = new int[5] { 1, 2, 3, 4, 5 };

	private readonly int[] preNumEnum = new int[5] { 11, 12, 13, 14, 15 };

	private readonly int[] nextNumEnum = new int[5] { 6, 7, 8, 9, 10 };

	private readonly string[] sequenceName = new string[5] { "FirstDigit", "SecondDigit", "ThirdDigit", "FourthDigit", "FifthDigit" };

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		num2++;
		span[num2] = (4, typeof(UUIArtText));
		num2++;
		span[num2] = (5, typeof(UUIArtText));
		num2++;
		span[num2] = (6, typeof(UUIArtText));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUIArtText));
		num2++;
		span[num2] = (9, typeof(UUIArtText));
		num2++;
		span[num2] = (10, typeof(UUIArtText));
		num2++;
		span[num2] = (11, typeof(UUIArtText));
		num2++;
		span[num2] = (12, typeof(UUIArtText));
		num2++;
		span[num2] = (13, typeof(UUIArtText));
		num2++;
		span[num2] = (14, typeof(UUIArtText));
		num2++;
		span[num2] = (15, typeof(UUIArtText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickHelp));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetItem(16));
		SeqPlayer.BindSequenceCloseEvent(OnSequenceClose);
		AActor owner = ((UActorComponent)GetItem(16)).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).OnSequencePlayEvent.Bind((Action<string, string>)SequenceEvent);
		RefreshActivityLevel(0, disableSequence: true);
	}

	public bool UpdateExp()
	{
		return RefreshActivityLevel();
	}

	public void RefreshExpBeforeRoadBuilt(int roadId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable roadConfigById = InfrastructureConfig.Instance.GetRoadConfigById(roadId);
		InfrRoadBuild value = roadConfigById.Value;
		RefreshActivityLevel(value.FireExpReward, disableSequence: true);
	}

	private bool RefreshActivityLevel(int expDiff = 0, bool disableSequence = false)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Pow(10.0, numEnum.Length - 1);
		List<int> currentFireExpArray = CurrentFireExpArray;
		CurrentFireExpArray = new List<int>();
		double num2 = InfrastructureModel.Instance.FireExp - expDiff;
		int i;
		for (i = 0; i < numEnum.Length; i++)
		{
			int item = (int)Math.Floor(num2 / num);
			CurrentFireExpArray.Add(item);
			num2 %= num;
			num /= 10.0;
		}
		bool flag = false;
		i = 0;
		bool flag2 = true;
		for (; i < numEnum.Length; i++)
		{
			UUIArtText artText = GetArtText(numEnum[i]);
			UUIArtText artText2 = GetArtText(preNumEnum[i]);
			UUIArtText artText3 = GetArtText(nextNumEnum[i]);
			int num3 = CurrentFireExpArray[i];
			flag2 = flag2 && num3 == 0 && i < numEnum.Length - 1;
			if (flag2)
			{
				Nullable val = ((UUIItem)artText).changeColor;
				((UUIItem)artText).SetChangeColor(true, ref val);
			}
			else
			{
				Nullable val = ((UUIItem)artText).Color;
				((UUIItem)artText).SetChangeColor(false, ref val);
			}
			if (disableSequence)
			{
				artText.SetText(num3.ToString());
			}
			if ((i < currentFireExpArray.Count && num3 != currentFireExpArray[i]) | flag)
			{
				flag = true;
				artText2.SetText(((currentFireExpArray[i] + 9) % 10).ToString());
				artText3.SetText(((currentFireExpArray[i] + 1) % 10).ToString());
				if (!disableSequence)
				{
					SeqPlayer.PlayLevelSequenceByName(sequenceName[i]);
				}
			}
		}
		return flag;
	}

	public void SetOnClickHelpCb(Action cb)
	{
		OnClickHelpCb = cb;
	}

	public void SetOnDigitSequenceFinishCb(Action cb)
	{
		OnDigitSequenceFinishCb = cb;
	}

	private void OnClickHelp()
	{
		OnClickHelpCb?.Invoke();
	}

	private void OnSequenceClose(string seqName)
	{
		if (Array.IndexOf(sequenceName, seqName) >= 0)
		{
			OnDigitSequenceFinishCb?.Invoke();
		}
	}

	private void SequenceEvent(string seqName, string eventName)
	{
		if (Array.IndexOf(sequenceName, seqName) >= 0 && eventName == "On")
		{
			int num = ListExtensions.IndexOf<string>((IReadOnlyList<string>)sequenceName, seqName);
			int num2 = CurrentFireExpArray[num];
			GetArtText(numEnum[num]).SetText(num2.ToString());
		}
	}
}
