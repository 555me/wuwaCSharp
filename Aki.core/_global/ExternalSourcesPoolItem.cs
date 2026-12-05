using UnrealEngine;

public class ExternalSourcesPoolItem
{
	public double UseTime;

	private UAkExternalMediaAsset? ExternalSources;

	public ExternalSourcesPoolItem(UAkExternalMediaAsset asset)
	{
		ExternalSources = asset;
		UseTime = Time.Instance.Now;
	}

	public void ClearData(string path)
	{
		if (ExternalSources != null)
		{
			ExternalSources = null;
		}
	}
}
