using System.Collections.Generic;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineBulletResetter
{
	private bool Started;

	private bool Completed;

	private int InitialBulletCount;

	private readonly List<int> BulletIdsToDestroy = new List<int>();

	public bool IsDone => Completed;

	public void Begin()
	{
		if (!Started)
		{
			Started = true;
			InitialBulletCount = BulletModel.Instance.GetBulletEntityMap().Count;
			DestroyRemainingBullets();
		}
	}

	public void Tick()
	{
		if (Started && !Completed)
		{
			if (BulletModel.Instance.GetBulletEntityMap().Count > 0)
			{
				DestroyRemainingBullets();
			}
			else
			{
				Completed = true;
			}
		}
	}

	private void DestroyRemainingBullets()
	{
		OrderedDictionary<int, BulletEntity> bulletEntityMap = BulletModel.Instance.GetBulletEntityMap();
		BulletIdsToDestroy.Clear();
		foreach (BulletEntity value2 in bulletEntityMap.Values)
		{
			if (!value2.GetBulletInfo().NeedDestroy)
			{
				BulletIdsToDestroy.Add(((ObjectBase)value2).Id);
			}
		}
		foreach (int item in BulletIdsToDestroy)
		{
			if (bulletEntityMap.TryGetValue(item, out var value) && !value.GetBulletInfo().NeedDestroy)
			{
				BulletController.Instance.DestroyBullet(item, summonChild: false);
			}
		}
		BulletIdsToDestroy.Clear();
	}
}
