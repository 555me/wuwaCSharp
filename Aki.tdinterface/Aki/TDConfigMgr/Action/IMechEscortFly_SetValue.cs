using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IMechEscortFly_SetValue
{
	public ELeisureInteract Type;

	public int TargetEntity;

	public int TargetSpline;

	public List<IMechEscortPoint> EscortPoints;
}
