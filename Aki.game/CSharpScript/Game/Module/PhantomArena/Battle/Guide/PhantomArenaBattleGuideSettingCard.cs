using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaBattleGuideSettingCard : PhantomArenaBattleGuideDataBase<IBvbDeploy>
{
	public PhantomArenaBattleGuideSettingCard(EBvbPlayerOperationType type, BvbPlayerOperationConstraint param)
		: base(type, param)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public override bool CheckCanExecute(params object[] params_)
	{
		if (params_.Length < 2)
		{
			return false;
		}
		int num = (int)params_[0];
		int num2 = (int)params_[1];
		if (num == -1 || num2 == -1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("handIndex", num);
			buffer[1] = ("battleIndex", num2);
			instance.Error((ELogModule)269, (ELogAuthor)10, "PhantomArenaBattleGuideSettingCard invalid value", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (Data.HandCardIndex.HasValue && Data.HandCardIndex.Value - 1 != num)
		{
			return false;
		}
		if (Data.BoardPosIndexList != null && !Data.BoardPosIndexList.Contains(num2 + 1))
		{
			return false;
		}
		return true;
	}
}
