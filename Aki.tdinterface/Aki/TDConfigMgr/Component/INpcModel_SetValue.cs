using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class INpcModel_SetValue
{
	public EModelType Type;

	public string BlueprintPath;

	public INpcModelConfig? NpcModel;

	public string Abp;

	public List<string>? BattleSockets;

	public List<string>? NormalSockets;

	public float? LookingUpAngle;

	public EBodyType? BodyType;

	public float? NameZaxisOffset;
}
