using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalActivity;

public class ActivityUniversalData : ActivityBaseData
{
	protected override void PhraseEx(ActivityData data)
	{
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public Nullable GetExtraConfig()
	{
		return ActivityUniversalConfig.Instance.GetActivityUniversalConfig(Id);
	}
}
