using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolShopAction : SolarSchoolActionBase
{
	protected override void OnStart()
	{
		if (!SolarSchoolGamePlayModel.Instance.TryOpenAvailableShop())
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 当前没有可用商店", new ReadOnlySpan<(string, object)>(("actionId", (object)ActionId)));
			MarkFailed();
		}
		else
		{
			MarkDone();
		}
	}
}
