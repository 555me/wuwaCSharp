using System;
using Cysharp.Threading.Tasks;

public class VisionRefineBatchResultViewData
{
	public Func<UniTask>? OnClickConfirm;

	public Func<UniTask>? OnClickCancel;

	public VisionRefineAttributeItemData[] LeftAttrList = new VisionRefineAttributeItemData[0];

	public VisionRefineAttributeItemData[] RightAttrList = new VisionRefineAttributeItemData[0];

	public int? UniqueId;

	public string? ConfirmTipTextId;

	public bool HasRecommendData;
}
