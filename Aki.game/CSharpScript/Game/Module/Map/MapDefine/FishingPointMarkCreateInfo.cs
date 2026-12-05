namespace CSharpScript.Game.Module.Map.MapDefine;

public class FishingPointMarkCreateInfo : DynamicMarkCreateInfo
{
	public EFishPointDetectSourceType FishPointDetectSourceType => ((FishingPointMarkCreateParam)CreateParams).FishPointDetectSourceType;

	public FishingPointMarkCreateInfo(FishingPointMarkCreateParam param)
		: base(param)
	{
	}
}
