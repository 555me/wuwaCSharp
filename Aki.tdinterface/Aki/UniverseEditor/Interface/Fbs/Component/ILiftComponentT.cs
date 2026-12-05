using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILiftComponentT
{
	public bool Disabled { get; set; }

	public int InitialFloor { get; set; }

	public bool UseFloorSeqMarkMapping { get; set; }

	public ELiftBuffType CustomLiftBuffType { get; set; }

	public List<IVectorInfoT> StayPositions { get; set; }

	public IAutoConfigT AutoConfig { get; set; }

	public int MaxSpeed { get; set; }

	public bool UniformMovement { get; set; }

	public float TurnTime { get; set; }

	public IVectorInfoT SafePoint { get; set; }

	public bool IsAffectedByTimeDilation { get; set; }

	public bool IsSendEventOnArrive { get; set; }

	public byte NullMask { get; set; }

	public ILiftComponentT()
	{
		Disabled = false;
		InitialFloor = 0;
		UseFloorSeqMarkMapping = false;
		CustomLiftBuffType = ELiftBuffType.DefaultLiftBuff;
		StayPositions = null;
		AutoConfig = null;
		MaxSpeed = 0;
		UniformMovement = false;
		TurnTime = 0f;
		SafePoint = null;
		IsAffectedByTimeDilation = false;
		IsSendEventOnArrive = false;
		NullMask = 0;
	}
}
