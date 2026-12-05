using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class VisionSettlementTips : GenericPromptFloatTipsBase
{
	private class EPhantomSpawnPointTips
	{
		public const int RedIcon = 2;

		public const int WhiteIcon = 3;
	}

	public VisionSettlementTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUITexture)));
		ComponentRegisterInfos.Add((3, typeof(UUITexture)));
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (OpenParam is IVisionSettlementTipsData visionSettlementTipsData)
		{
			string resourceId = (visionSettlementTipsData.IsHard ? "T_VisionSettlementIcon2" : "T_VisionSettlementIcon1");
			string resourceId2 = (visionSettlementTipsData.IsHard ? "T_VisionSettlementIcon2Red" : "T_VisionSettlementIcon1Red");
			string path = UiResourceConfig.Instance.GetResourcePath(resourceId) ?? "";
			string path2 = UiResourceConfig.Instance.GetResourcePath(resourceId2) ?? "";
			SetTextureByPath(path2, GetTexture(2));
			SetTextureByPath(path, GetTexture(3));
		}
	}
}
