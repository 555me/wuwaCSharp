using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStaticNoRenderPortalT
{
	public ENoRenderPortalType Type { get; set; }

	public EPortalModel PortalModel { get; set; }

	public int LinkPortalEntityId { get; set; }

	public ICubeMapBindingT CubeMapBinding { get; set; }

	public ITeleportSceneEffectT TeleportSceneEffect { get; set; }

	public TTeleportTransitionOptionUnion TeleportLoadingEffect { get; set; }

	public IConditionGroupT Condition { get; set; }

	public IVectorInfoT TeleportToSelfPos { get; set; }

	public IGravityFlipTeleportConfigT GravityConfig { get; set; }

	public bool NoBlindSpot { get; set; }

	public ETeleportActionType ActionAfterTeleport { get; set; }

	public List<int> NpcMonsterEntityIds { get; set; }

	public IAfterTeleportConfigT AfterTeleportConfig { get; set; }

	public int TeleportStreamRadius { get; set; }

	public byte NullMask { get; set; }

	public IStaticNoRenderPortalT()
	{
		Type = ENoRenderPortalType.Static;
		PortalModel = EPortalModel.A;
		LinkPortalEntityId = 0;
		CubeMapBinding = null;
		TeleportSceneEffect = null;
		TeleportLoadingEffect = null;
		Condition = null;
		TeleportToSelfPos = null;
		GravityConfig = null;
		NoBlindSpot = false;
		ActionAfterTeleport = ETeleportActionType.Dodge;
		NpcMonsterEntityIds = null;
		AfterTeleportConfig = null;
		TeleportStreamRadius = 0;
		NullMask = 0;
	}
}
