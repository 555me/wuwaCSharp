using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcRideInGongduolaPerformT
{
	public EVehicleType Type { get; set; }

	public string Montage { get; set; }

	public INpcRideInGongduolaPerformT()
	{
		Type = EVehicleType.Gongduola;
		Montage = null;
	}
}
