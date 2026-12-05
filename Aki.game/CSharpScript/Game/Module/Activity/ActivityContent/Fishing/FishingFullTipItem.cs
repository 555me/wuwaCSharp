using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingFullTipItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TxtInfo = 0;
	}

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetTxtInfo(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	public void PlayTipSequence(Action? callback = null, string sequenceName = "Start", bool blockClick = true)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		SetActive(visibility: true);
		UniTaskExtensions.Forget(UniTaskExtension.Finally(LevelSequencePlayer.PlaySequenceAsync(sequenceName, new CustomPromise<bool>(), blockClick), (Action)(() =>
		{
			SetActive(visibility: false);
			callback?.Invoke();
		})));
	}
}
