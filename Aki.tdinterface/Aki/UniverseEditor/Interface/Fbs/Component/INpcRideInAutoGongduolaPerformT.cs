using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcRideInAutoGongduolaPerformT
{
	public EVehicleType Type { get; set; }

	public string Montage { get; set; }

	public INpcRideInAutoGongduolaPerformT()
	{
		Type = EVehicleType.Gongduola;
		Montage = null;
	}
}
