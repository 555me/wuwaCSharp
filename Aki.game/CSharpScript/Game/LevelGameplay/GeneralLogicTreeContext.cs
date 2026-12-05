using System;
using Aki.Protocol;

namespace CSharpScript.Game.LevelGamePlay;

public class GeneralLogicTreeContext : GeneralContext
{
	public long TreeIncId;

	public int TreeConfigId;

	public int NodeId;

	public BtType BtType;

	public GeneralLogicTreeContext()
	{
		Type = EGeneralContextType.GeneralLogicTree;
	}

	public override void Reset()
	{
		TreeIncId = 0L;
		NodeId = 0;
	}

	public static GeneralLogicTreeContext Create(BtType btType, long treeIncId = 0L, int treeConfigId = 0, int nodeId = 0, Nullable subType = null)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		GeneralLogicTreeContext obj = GeneralContext.GetObj(EGeneralContextType.GeneralLogicTree, subType, () => new GeneralLogicTreeContext()) as GeneralLogicTreeContext;
		obj.BtType = btType;
		obj.TreeIncId = treeIncId;
		obj.TreeConfigId = treeConfigId;
		obj.NodeId = nodeId;
		return obj;
	}
}
