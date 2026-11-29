namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseCampMarkItem : TrapDefenseMarkItem
{
	public override TrapDefenseDefine.ETrapDefenseMarkType MarkType => TrapDefenseDefine.ETrapDefenseMarkType.Camp;

	public override Vector WorldPosition => TrapDefenseModel.Instance.MapData.CampPosition;

	public TrapDefenseCampMarkItem(int markId, object? extraParam = null)
		: base(markId, extraParam)
	{
	}

	protected override void OnInitialize()
	{
		EnableCachePosition = true;
	}
}
