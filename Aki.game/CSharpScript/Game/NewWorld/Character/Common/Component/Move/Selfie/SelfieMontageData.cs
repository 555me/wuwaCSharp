using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.Selfie;

public class SelfieMontageData
{
	public int ConfigId;

	public ESelfieMontageType MontageType;

	public TSoftObjectPtr<UAnimMontage>? MontageRef;

	public SelfieMontageData(SSelfieMontage row)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = row.ConfigId;
		MontageType = TEnumAsByte<ESelfieMontageType>.op_Implicit(row.MontageType);
		MontageRef = row.MontageRef;
	}
}
