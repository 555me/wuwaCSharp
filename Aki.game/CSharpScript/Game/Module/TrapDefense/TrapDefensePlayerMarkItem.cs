namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefensePlayerMarkItem : TrapDefenseMarkItem
{
	public override TrapDefenseDefine.ETrapDefenseMarkType MarkType => TrapDefenseDefine.ETrapDefenseMarkType.Player;

	public override Vector WorldPosition => GeneralLogicTreeUtil.Instance.GetPlayerLocation() ?? Vector.ZeroVectorProxy;

	public TrapDefensePlayerMarkItem(int markId, object? extraParam = null)
		: base(markId, extraParam)
	{
	}

	protected override void OnInitialize()
	{
	}
}
