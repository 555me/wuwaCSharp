using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFindSunSpiritT
{
	public ESimpleGameplayType Type { get; set; }

	public int Id { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Direction { get; set; }

	public List<int> SunSpiritEntityIds { get; set; }

	public List<int> TargetLocationIds { get; set; }

	public ISunSpiritDifficultyReductionT DifficultyReductionConfig { get; set; }

	public IFindSunSpiritT()
	{
		Type = ESimpleGameplayType.Cipher;
		Id = 0;
		Pos = null;
		Direction = null;
		SunSpiritEntityIds = null;
		TargetLocationIds = null;
		DifficultyReductionConfig = null;
	}
}
