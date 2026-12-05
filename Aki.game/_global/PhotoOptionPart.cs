using System.Collections.Generic;

public class PhotoOptionPart : IPhotoSnapshotPart
{
	public readonly Dictionary<EPhotoSetupValueType, float> SetUpValueMap = new Dictionary<EPhotoSetupValueType, float>();

	public void Capture()
	{
		SetUpValueMap.Clear();
		foreach (KeyValuePair<EPhotoSetupValueType, float> item in PhotographModel.Instance.GetAllPhotographOption())
		{
			if (!PhotographController.Instance.IsLocalStorageSetup(item.Key))
			{
				SetUpValueMap[item.Key] = item.Value;
			}
		}
	}

	public float? TryGetValue(EPhotoSetupValueType valueType)
	{
		if (!SetUpValueMap.TryGetValue(valueType, out var value))
		{
			return null;
		}
		return value;
	}

	public void Apply()
	{
	}
}
