using UnrealEngine;

public class PbPreloadAssetElement : AssetElement
{
	public int? PbDataId;

	public int? GetPbDataId => PbDataId;

	private int HolderEntityId => -PbDataId.GetValueOrDefault();

	public PbPreloadAssetElement(int pbDataId)
		: base(null)
	{
		PbDataId = pbDataId;
	}

	public override bool AddObject(string path, UObject @object)
	{
		if (!base.AddObject(path, @object))
		{
			return false;
		}
		PreloadModelNew.Instance.HoldPreloadObject.AddEntityAsset(HolderEntityId, @object);
		return true;
	}
}
