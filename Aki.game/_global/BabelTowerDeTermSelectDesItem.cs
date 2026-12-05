using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerDeTermSelectDesItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int NameText = 0;

		public const int NumberText = 1;

		public const int BgItem = 2;

		public const int DeTermBtn = 3;

		public const int TitleText = 4;
	}

	public int DeTermId;

	public LevelSequencePlayer? LevelSequencePlayer;

	public Action<int>? OnClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		DeTermId = data;
		BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(data);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), babelTowerDeTerm.DesText);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), babelTowerDeTerm.NameText);
		GetText(1).SetText(babelTowerDeTerm.Star.ToString() ?? "", true);
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
	}

	private void OnClickBtn()
	{
		OnClickCallBack?.Invoke(DeTermId);
	}

	public void PlayChoseSequence()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Loop_Center_Once");
	}
}
