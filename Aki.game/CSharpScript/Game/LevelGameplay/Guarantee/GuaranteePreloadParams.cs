using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public class GuaranteePreloadParams : ActionParams, IGuaranteePreloadParams
{
	public List<string>? Mp4Names { get; set; }
}
