using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPlayerLookTowards : LevelEventBase
{
	public LevelEventPlayerLookTowards(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		PlayerLookTowards val = (PlayerLookTowards)(object)((inParams is PlayerLookTowards) ? inParams : null);
		if ((int)val.Target.Type == 2)
		{
			Vector val2 = Vector.Create();
			ICharacterLookAtData target = val.Target;
			val2.FromConfigVector(((ICharacterLookAtPositionData)((target is ICharacterLookAtPositionData) ? target : null)).Pos);
			PerformModel.Instance.PlayerSightTarget = val2;
		}
		else if ((int)val.Target.Type == 4)
		{
			PerformModel.Instance.PlayerSightTarget = null;
		}
		else
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)27, "PlayerLookTowards配置类型不支持", default(ReadOnlySpan<(string, object)>));
		}
		FinishExecute(value: true);
	}
}
