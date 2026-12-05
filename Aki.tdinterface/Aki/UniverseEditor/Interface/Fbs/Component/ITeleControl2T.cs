using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITeleControl2T
{
	public bool Disabled { get; set; }

	public ITeleControlBaseCfgT BaseCfg { get; set; }

	public ISearchTargetCfgT SearchTargetCfg { get; set; }

	public IBulletCfgT BulletCfg { get; set; }

	public IDestroyCfgT DestroyCfg { get; set; }

	public IHoldCfgT HoldCfg { get; set; }

	public IThrowCfgT ThrowCfg { get; set; }

	public int PlayerStateRestritionId { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public TTeleCtrlTriggerConfigUnion TriggerCfg { get; set; }

	public byte NullMask { get; set; }

	public ITeleControl2T()
	{
		Disabled = false;
		BaseCfg = null;
		SearchTargetCfg = null;
		BulletCfg = null;
		DestroyCfg = null;
		HoldCfg = null;
		ThrowCfg = null;
		PlayerStateRestritionId = 0;
		MatchRoleOption = null;
		TriggerCfg = null;
		NullMask = 0;
	}
}
