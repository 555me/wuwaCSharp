namespace CSharpScript.Game.Module.Map.MapDefine;

public class Circle
{
	public float X { get; set; }

	public float Y { get; set; }

	public float R { get; set; }

	public Circle(float x = 0f, float y = 0f, float r = 0f)
	{
		X = x;
		Y = y;
		R = r;
	}
}
