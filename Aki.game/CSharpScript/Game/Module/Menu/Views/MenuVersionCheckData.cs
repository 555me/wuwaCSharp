using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.Views;

public class MenuVersionCheckData : MenuData
{
	public override string FunctionName => "CurrentVersion";

	public override string ButtonTextId
	{
		get
		{
			if (!ParallelPackageController.Instance.CheckParallelPackage())
			{
				return "NewVersionTip01";
			}
			return "NewVersionTip02";
		}
	}

	public override string[] CustomTitleArgs => new string[1] { UKuroLauncherLibrary.GetAppVersion() };

	public override bool EnableRedDot => ParallelPackageController.Instance.CheckParallelPackage();

	public MenuVersionCheckData(MenuConfig Config)
		: base(Config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public override void OnRefresh()
	{
		RefreshVersionCheckRedDotIsRead();
	}

	private void RefreshVersionCheckRedDotIsRead()
	{
		RedDotBase? redDot = RedDotModel.Instance.GetRedDot(ERedDotName.RedDotVersionCheck);
		if (redDot != null && redDot.IsRedDotActive())
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.VersionRedDotMap, UKuroLauncherLibrary.GetAppVersion());
			EventSystem.Instance.Emit(EEventName.VersionCheckRefresh);
		}
	}

	public override bool GetButtonEnable()
	{
		return ParallelPackageController.Instance.CheckParallelPackage();
	}
}
