using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalAbilityConfigT
{
	public EElementalType ElementalType { get; set; }

	public bool IsInitialActive { get; set; }

	public TTriggerShapeUnion Range { get; set; }

	public bool IsEnableEnvEffect { get; set; }

	public List<IStateElementalEnableConfigT> StateEnableConfigs { get; set; }

	public byte NullMask { get; set; }

	public IElementalAbilityConfigT()
	{
		ElementalType = EElementalType.Fire;
		IsInitialActive = false;
		Range = null;
		IsEnableEnvEffect = false;
		StateEnableConfigs = null;
		NullMask = 0;
	}
}
