using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhonographNewMusicItem : GridProxyAbstract<int>
{
	private static class EPhonographNewMusicItemDefine
	{
		public const int TxtName = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void Refresh(int musicId, bool isSelected, int gridIndex)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhonographConfig.Instance?.GetMusicById(musicId);
		if (val.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			PhonographMusic value = val.Value;
			instance.SetLocalTextNew(text, value.Title);
		}
	}
}
