using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay;

public interface IScanCompositeResult
{
	List<GamePlayScan> ScanInfos { get; set; }

	float Interval { get; set; }

	GamePlayScanComposite ScanCompositeConfig { get; set; }
}
