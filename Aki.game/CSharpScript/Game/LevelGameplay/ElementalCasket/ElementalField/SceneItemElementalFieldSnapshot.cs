using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class SceneItemElementalFieldSnapshot<T> : ISceneItemElementalFieldSnapshot<T>
{
	public required T ShapeType { get; set; }

	public required bool Enabled { get; set; }

	public required FVectorDouble Center
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
