using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ILookAtBubbleEntityConfig_SetValue
{
	public int BubbleEntity;

	public List<int> RangeEntities;

	public IEntityLookAtPerform? EntityLookAtPerform;
}
