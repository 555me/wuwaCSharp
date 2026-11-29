using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class SplineRailDataImpl : ISplineRailData, IRailParam
{
	public ERailMoveType RailType { get; set; }

	public ERailJumpType JumpType { get; set; }

	public int DefaultNextRailId { get; set; }

	public ETriggerKey DefaultTriggerKey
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

	public int RailId { get; set; }
}
