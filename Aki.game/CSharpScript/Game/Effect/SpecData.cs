using System.Collections.Generic;

namespace CSharpScript.Game.Effect;

public class SpecData
{
	public int Id { get; set; }

	public string Path { get; set; }

	public byte SpecType { get; set; }

	public sbyte EffectRegularType { get; set; }

	public float LifeTime { get; set; }

	public List<int> Children { get; set; }
}
