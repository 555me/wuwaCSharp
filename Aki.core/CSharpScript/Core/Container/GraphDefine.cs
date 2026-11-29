using System;
using UnrealEngine;

namespace CSharpScript.Core.Container;

public class GraphDefine : IStaticVariableResetter
{
	public static IGraphSpace<Vector> vector3Space;

	public static IGraphSpace<Vector2D> vector2Space;

	public static IGraphSpace<FVectorDouble> vector3SpaceDouble;

	static GraphDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		vector3Space = new Vector3Space();
		vector2Space = new Vector2Space();
		vector3SpaceDouble = new Vector3SpaceDouble();
	}

	public static void ResetStaticDefaultValue()
	{
		vector3Space = null;
		vector2Space = null;
		vector3SpaceDouble = null;
	}
}
