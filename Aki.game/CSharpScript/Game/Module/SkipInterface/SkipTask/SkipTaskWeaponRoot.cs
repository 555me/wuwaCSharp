using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskWeaponRoot : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		int num = (int)data[0];
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(num);
		if (weaponDataByIncId == null)
		{
			Finish();
			return;
		}
		int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(weaponDataByIncId.GetRoleId());
		WeaponRootViewParam param = new WeaponRootViewParam
		{
			WeaponIncId = num,
			WeaponSkinId = skinIdByRoleId,
			IsFromRoleRootView = false
		};
		UiManager.Instance.OpenView(EUiViewName.WeaponRootView, param);
		Finish();
	}
}
