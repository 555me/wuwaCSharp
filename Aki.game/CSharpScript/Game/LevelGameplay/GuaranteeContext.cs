using System;
using CSharpScript.Game.LevelGamePlay.Guarantee;

namespace CSharpScript.Game.LevelGamePlay;

public class GuaranteeContext : GeneralContext
{
	public EGuaranteeReason GuaranteeReason;

	public GuaranteeContext()
	{
		Type = EGeneralContextType.Guarantee;
	}

	public static GuaranteeContext Create(Nullable subType = null, EGuaranteeReason guaranteeReason = EGuaranteeReason.Unknown)
	{
		GuaranteeContext obj = GeneralContext.GetObj(EGeneralContextType.Guarantee, subType, () => new GuaranteeContext()) as GuaranteeContext;
		obj.GuaranteeReason = guaranteeReason;
		return obj;
	}
}
