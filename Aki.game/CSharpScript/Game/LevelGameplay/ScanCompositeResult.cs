using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay;

public class ScanCompositeResult : IScanCompositeResult
{
	public List<GamePlayScan> ScanInfos { get; set; } = new List<GamePlayScan>();

	public float Interval { get; set; }

	public GamePlayScanComposite ScanCompositeConfig
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
