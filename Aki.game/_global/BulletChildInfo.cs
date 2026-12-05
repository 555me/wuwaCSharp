using System.Collections.Generic;

public class BulletChildInfo
{
	public bool IsNumberNotEnough;

	public bool IsActiveSummonChildBullet;

	public bool HaveSpecialChildrenBullet;

	public List<int>? HaveSummonedBulletNumber;

	public void SetIsNumberNotEnough(bool value)
	{
		IsNumberNotEnough = value;
	}

	public void SetIsActiveSummonChildBullet(bool value)
	{
		IsActiveSummonChildBullet = value;
	}
}
