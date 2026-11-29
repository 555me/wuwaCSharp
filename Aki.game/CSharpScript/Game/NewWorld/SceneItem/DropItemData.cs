using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class DropItemData
{
	public InventoryDefine.EItemDataType ItemType;

	public int ConfigId;

	public ItemConfig? Config;

	public int ItemCount;

	public int ShowPlanId;

	public EDropAdsorptionType? AdsorptionType;

	public float StartSpeed;

	public float RotationProtectTime;

	public float AdsorptionTime;

	public float AdsorptionProtectTime = 0.2f;

	public EDropStateType DropState;

	public bool MeshIsInited;

	public bool DropFinished;

	public string BornEffectPath = "";

	public string TailEffectPath = "";

	public string DestroyEffectPath = "";
}
