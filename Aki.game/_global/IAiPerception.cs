using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public abstract class IAiPerception
{
	public HashSet<int> Allies = new HashSet<int>();

	public HashSet<int> Enemies = new HashSet<int>();

	public HashSet<int> Neutrals = new HashSet<int>();

	public HashSet<int> AllEnemies = new HashSet<int>();

	public HashSet<int> ShareAllyLink = new HashSet<int>();

	public float MaxSenseRange;

	public abstract void SetAiSenseEnable(int index, bool enable);

	public abstract void AddOrRemoveAiSense(int aiSenseId, bool add);

	public abstract void EnableAiSenseByType(int type, bool enable);

	public abstract string GetEnableAiSenseDebug();

	public abstract void Tick();

	public abstract void Clear(bool allClear = true, bool collectEvent = false);

	public abstract void OnEntityCampModified(Entity entity, ECamp oldCamp, ECamp newCamp);

	public abstract void SetAiSenseEnableWithoutForbidAllSense(bool enable);

	public abstract void SetAllAiSenseEnable(bool enable);
}
