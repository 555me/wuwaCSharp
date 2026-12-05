using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcModelT
{
	public EModelType Type { get; set; }

	public string BlueprintPath { get; set; }

	public TNpcModelTypeUnion NpcModel { get; set; }

	public string Abp { get; set; }

	public List<string> BattleSockets { get; set; }

	public List<string> NormalSockets { get; set; }

	public float LookingUpAngle { get; set; }

	public EBodyType BodyType { get; set; }

	public float NameZaxisOffset { get; set; }

	public byte NullMask { get; set; }

	public INpcModelT()
	{
		Type = EModelType.LevelPrefab;
		BlueprintPath = null;
		NpcModel = null;
		Abp = null;
		BattleSockets = null;
		NormalSockets = null;
		LookingUpAngle = 0f;
		BodyType = EBodyType.None;
		NameZaxisOffset = 0f;
		NullMask = 0;
	}
}
