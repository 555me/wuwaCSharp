using System;
using Aki.Protocol;

public class WeaponEquipInfo
{
	public int WeaponId;

	public Nullable _WeaponConfig;

	public int WeaponBreachLevel;

	public bool SetData(EquipComponentPb pb)
	{
		if (pb.WeaponId == 0 && pb.WeaponBreachLevel == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("weaponId", pb.WeaponId);
			buffer[1] = ("WeaponBreachLevel", pb.WeaponBreachLevel);
			instance.Error((ELogModule)29, (ELogAuthor)58, "[武器组件]获取武器配置失败 pb", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (WeaponId != pb.WeaponId)
		{
			WeaponId = pb.WeaponId;
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(WeaponId);
			if (!weaponConfigByItemId.HasValue)
			{
				Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "[武器组件]获取武器配置失败", new ReadOnlySpan<(string, object)>(("weaponId", (object)WeaponId)));
				return false;
			}
			_WeaponConfig = weaponConfigByItemId;
		}
		WeaponBreachLevel = pb.WeaponBreachLevel;
		return true;
	}
}
