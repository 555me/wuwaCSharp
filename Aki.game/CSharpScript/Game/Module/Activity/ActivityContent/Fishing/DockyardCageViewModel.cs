using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardCageViewModel : DockyardWareHouseViewModelBase
{
	public int ConfigId;

	public override DockyardCageBackpackPanelModel BackpackPanelModel { get; } = new DockyardCageBackpackPanelModel();

	public override DockyardCageListPanelModel ListPanelModel { get; } = new DockyardCageListPanelModel();

	protected override CabinType RequestCabinType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	protected override int RequestId => ConfigId;

	protected override void OnInit()
	{
		ViewTitle = "Fishing_CageText3";
		BackpackPanelModel.Init(ConfigId);
		ListPanelModel.Init(ConfigId);
	}

	public override DockyardItemBlockOriginalData GetItemBlockData(int id)
	{
		DockyardItemBlockOriginalData itemBlockData = DockyardModel.Instance.GetItemBlockData(id);
		if (itemBlockData != null)
		{
			return itemBlockData;
		}
		return FishingModel.Instance.GetDataByCage(ConfigId, id);
	}

	public DockyardCageViewModel()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RequestCabinType = (CabinType)3;
		base._002Ector();
	}
}
