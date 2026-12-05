using System.Collections.Generic;
using UnrealEngine;

public class BulletDataCacheInfo
{
	public Dictionary<string, BulletDataMain> BulletDataMap = new Dictionary<string, BulletDataMain>();

	public Dictionary<string, UDataTable> BulletDataSourceMap = new Dictionary<string, UDataTable>();

	public int EntityCount;
}
