using System;
using System.Collections.Generic;

public class SmallItemGridDefine : IStaticVariableResetter
{
	public static Dictionary<EMultiPlayerSlot, string> NormalResIdBySlot;

	public static Dictionary<EMultiPlayerSlot, string> SelfResIdBySlot;

	static SmallItemGridDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		NormalResIdBySlot = new Dictionary<EMultiPlayerSlot, string>
		{
			{
				EMultiPlayerSlot.P1,
				"SP_MapFollowing1"
			},
			{
				EMultiPlayerSlot.P2,
				"SP_MapFollowing2"
			},
			{
				EMultiPlayerSlot.P3,
				"SP_MapFollowing3"
			}
		};
		SelfResIdBySlot = new Dictionary<EMultiPlayerSlot, string>
		{
			{
				EMultiPlayerSlot.P1,
				"SP_Online1PIcon_Self"
			},
			{
				EMultiPlayerSlot.P2,
				"SP_Online2PIcon_Self"
			},
			{
				EMultiPlayerSlot.P3,
				"SP_Online3PIcon"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		NormalResIdBySlot = null;
		SelfResIdBySlot = null;
	}
}
