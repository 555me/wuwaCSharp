namespace CSharpScript.Game.Module.Map.MapDefine;

public class MarkCreateInfo
{
	public virtual EMarkCreateType CreateType { get; protected set; }

	public MarkCreateInfo(EMarkCreateType createType)
	{
		CreateType = createType;
	}
}
