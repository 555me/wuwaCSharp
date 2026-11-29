using Aki.Protocol;

internal static class DiceGameActionDispatcher
{
	internal static bool TryGetDataCase(DiceGameMatchActionType actionType, out DataOneofCase dataCase)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected I4, but got Unknown
		switch ((int)actionType)
		{
		case 0:
			dataCase = (DataOneofCase)6;
			return true;
		case 1:
			dataCase = (DataOneofCase)7;
			return true;
		case 2:
			dataCase = (DataOneofCase)13;
			return true;
		case 3:
			dataCase = (DataOneofCase)14;
			return true;
		case 4:
			dataCase = (DataOneofCase)9;
			return true;
		case 5:
			dataCase = (DataOneofCase)8;
			return true;
		case 6:
			dataCase = (DataOneofCase)10;
			return true;
		case 7:
			dataCase = (DataOneofCase)11;
			return true;
		case 8:
			dataCase = (DataOneofCase)12;
			return true;
		case 9:
			dataCase = (DataOneofCase)15;
			return true;
		case 10:
			dataCase = (DataOneofCase)16;
			return true;
		case 11:
			dataCase = (DataOneofCase)17;
			return true;
		case 12:
			dataCase = (DataOneofCase)18;
			return true;
		case 13:
			dataCase = (DataOneofCase)19;
			return true;
		case 14:
			dataCase = (DataOneofCase)20;
			return true;
		case 15:
			dataCase = (DataOneofCase)21;
			return true;
		case 16:
			dataCase = (DataOneofCase)22;
			return true;
		case 17:
			dataCase = (DataOneofCase)23;
			return true;
		case 18:
			dataCase = (DataOneofCase)24;
			return true;
		case 19:
			dataCase = (DataOneofCase)25;
			return true;
		case 20:
			dataCase = (DataOneofCase)26;
			return true;
		case 21:
			dataCase = (DataOneofCase)27;
			return true;
		case 22:
			dataCase = (DataOneofCase)28;
			return true;
		case 23:
			dataCase = (DataOneofCase)29;
			return true;
		case 24:
			dataCase = (DataOneofCase)30;
			return true;
		case 25:
			dataCase = (DataOneofCase)31;
			return true;
		case 26:
			dataCase = (DataOneofCase)32;
			return true;
		case 27:
			dataCase = (DataOneofCase)33;
			return true;
		case 28:
			dataCase = (DataOneofCase)34;
			return true;
		case 29:
			dataCase = (DataOneofCase)35;
			return true;
		case 30:
			dataCase = (DataOneofCase)36;
			return true;
		case 31:
			dataCase = (DataOneofCase)37;
			return true;
		case 32:
			dataCase = (DataOneofCase)38;
			return true;
		case 33:
			dataCase = (DataOneofCase)39;
			return true;
		default:
			dataCase = (DataOneofCase)0;
			return false;
		}
	}

	public static bool Validate(DiceGameMatchActionMsg action, out DiceGameActionDispatchError error)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected I4, but got Unknown
		if (action == null)
		{
			error = DiceGameActionDispatchError.MissingData;
			return false;
		}
		if (!TryGetDataCase(action.ActionType, out var dataCase))
		{
			error = DiceGameActionDispatchError.UnknownActionType;
			return false;
		}
		if ((int)action.ActionType == 6)
		{
			error = DiceGameActionDispatchError.None;
			return true;
		}
		DataOneofCase dataCase2 = action.DataCase;
		if ((int)dataCase2 == 0)
		{
			error = DiceGameActionDispatchError.MissingData;
			return false;
		}
		if (dataCase2 != dataCase)
		{
			error = DiceGameActionDispatchError.TypeMismatch;
			return false;
		}
		DiceGameMatchActionType actionType = action.ActionType;
		if ((int)actionType != 0)
		{
			if ((int)actionType != 7)
			{
				switch (actionType - 18)
				{
				case 0:
					if (action.AddDice.DiceUnit.Count != 0)
					{
						break;
					}
					goto IL_00d4;
				case 1:
					if (action.RefreshDice.RefreshDice.Count != 0)
					{
						break;
					}
					goto IL_00d4;
				case 3:
					if (action.RemoveDice.DiceUnitIncId.Count != 0)
					{
						break;
					}
					goto IL_00d4;
				case 4:
					{
						if (action.TaskUpdate.TaskInfo == null)
						{
							error = DiceGameActionDispatchError.MissingData;
							return false;
						}
						break;
					}
					IL_00d4:
					error = DiceGameActionDispatchError.MissingData;
					return false;
				}
			}
			else if (action.Attack.Result == null)
			{
				error = DiceGameActionDispatchError.MissingAttackResult;
				return false;
			}
		}
		else if (action.Roll.DiceThrowResult.Count == 0)
		{
			error = DiceGameActionDispatchError.MissingRollResult;
			return false;
		}
		error = DiceGameActionDispatchError.None;
		return true;
	}
}
