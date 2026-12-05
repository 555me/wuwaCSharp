using Aki.Config;

namespace CSharpScript.Game.World.Model;

public sealed class DamageSnapshot
{
	public readonly Damage Config;

	public readonly long Id;

	public readonly string? Condition;

	public readonly int CalculateType;

	public readonly int Type;

	public readonly int SmashType;

	public readonly int Element;

	public readonly int[]? SubTypes;

	public DamageSnapshot(Damage config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		Id = config.Id;
		Condition = config.Condition;
		CalculateType = config.CalculateType;
		Type = config.Type;
		SmashType = config.SmashType;
		Element = config.Element;
		SubTypes = config.GetSubTypeArray();
	}
}
