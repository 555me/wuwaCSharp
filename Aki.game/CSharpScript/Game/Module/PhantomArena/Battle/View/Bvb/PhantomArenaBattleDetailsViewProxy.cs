using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Dialog;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleDetailsViewProxy
{
	private PhantomArenaBattleDetailsView View;

	private readonly Dictionary<long, int> OwnSettlePointMap = new Dictionary<long, int>();

	private readonly Dictionary<long, int> OpponentSettlePointMap = new Dictionary<long, int>();

	public PhantomArenaBattleDialog DialogManager = new PhantomArenaBattleDialog();

	private bool IsInGamepadNavigationInternal;

	public bool IsInGamepadNavigation => IsInGamepadNavigationInternal;

	public void RegisterView(PhantomArenaBattleDetailsView view)
	{
		View = view;
	}

	public void SetOwnAllSettlePoint(long entityId, int settlePoint)
	{
		OwnSettlePointMap[entityId] = settlePoint;
		int num = 0;
		foreach (int value in OwnSettlePointMap.Values)
		{
			num += value;
		}
		View.SetOwnAllSettlePoint(num);
	}

	public void SetOpponentSettlePoint(long entityId, int settlePoint)
	{
		OpponentSettlePointMap[entityId] = settlePoint;
		int num = 0;
		foreach (int value in OpponentSettlePointMap.Values)
		{
			num += value;
		}
		View.SetOpponentSettlePoint(num);
	}

	public void SetIsInGamepadNavigation(bool isInGamepadNavigation)
	{
		IsInGamepadNavigationInternal = isInGamepadNavigation;
		InputDistributeController.Instance.RefreshInputTag();
	}
}
