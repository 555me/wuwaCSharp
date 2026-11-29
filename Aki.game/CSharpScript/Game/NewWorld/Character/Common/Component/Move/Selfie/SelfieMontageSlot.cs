using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.Selfie;

internal class SelfieMontageSlot
{
	public int Token;

	public int ConfigId;

	public string DataTablePath = "";

	public UAnimMontage? Montage;

	public UAnimInstance? AnimInstance;

	public void Clear()
	{
		ConfigId = 0;
		DataTablePath = "";
		Montage = null;
		AnimInstance = null;
	}

	public bool IsCurrent(int configId, string dtPath)
	{
		if (ConfigId == configId)
		{
			return DataTablePath == dtPath;
		}
		return false;
	}
}
