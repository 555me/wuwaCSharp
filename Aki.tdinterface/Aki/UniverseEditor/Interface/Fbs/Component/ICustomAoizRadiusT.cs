namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICustomAoizRadiusT
{
	public int Up { get; set; }

	public int Down { get; set; }

	public byte NullMask { get; set; }

	public ICustomAoizRadiusT()
	{
		Up = 0;
		Down = 0;
		NullMask = 0;
	}
}
