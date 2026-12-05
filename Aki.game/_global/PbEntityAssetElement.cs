public class PbEntityAssetElement : AssetElementBundleBase
{
	public int? PbDataId;

	public PbPreloadAssetElement? MainAsset;

	public FightAssetManager FightAssetManager;

	private bool CollectMinorAssetInternal;

	private string? BlueprintClassPathInternal;

	public bool CollectMinorAsset
	{
		get
		{
			return CollectMinorAssetInternal;
		}
		set
		{
			CollectMinorAssetInternal = value;
		}
	}

	public string? BlueprintClassPath
	{
		get
		{
			return BlueprintClassPathInternal;
		}
		set
		{
			BlueprintClassPathInternal = value;
		}
	}

	private int HolderEntityId => -PbDataId.GetValueOrDefault();

	public PbEntityAssetElement(int pbDataId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		PbDataId = pbDataId;
		LoadPriority = (EResourceLoadPriority)101;
		MainAsset = new PbPreloadAssetElement(pbDataId);
		FightAssetManager = new FightAssetManager(OneOf<EntityAssetElement, PbEntityAssetElement>.op_Implicit(this));
	}

	public override void Clear()
	{
		base.Clear();
		PreloadModelNew.Instance.HoldPreloadObject.RemoveEntityAssets(HolderEntityId);
		FightAssetManager.Clear();
		BlueprintClassPathInternal = null;
		CollectMinorAssetInternal = false;
		if (Callbacks != null)
		{
			DoCallback(ELoadResultType.Destroy);
		}
		Callbacks = null;
		IsDestroy = true;
	}
}
