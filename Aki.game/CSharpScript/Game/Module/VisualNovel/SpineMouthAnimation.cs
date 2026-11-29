using AkiClient.Game.Aki.Data.SpineMouthAnimation.Enum;
using AkiClient.Game.Aki.Data.SpineMouthAnimation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class SpineMouthAnimation
{
	private readonly int DurationMs;

	private readonly SSpineMouthKey[] Keys;

	public SpineMouthAnimation(BP_SpineMouthAnimation_C asset)
	{
		DurationMs = asset.DurationMs;
		TArray<SSpineMouthKey> keys = asset.Keys;
		Keys = new SSpineMouthKey[keys.Count];
		for (int i = 0; i < keys.Count; i++)
		{
			Keys[i] = keys[i];
		}
	}

	public EVisualNovelMouthShape GetShape(int positionMs)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (positionMs < 0 || positionMs >= DurationMs || Keys.Length == 0)
		{
			return EVisualNovelMouthShape.Closed;
		}
		int num = 0;
		int num2 = Keys.Length - 1;
		while (num <= num2)
		{
			int num3 = num + (num2 - num) / 2;
			if (Keys[num3].TimeMs <= positionMs)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		if (num2 < 0)
		{
			return EVisualNovelMouthShape.Closed;
		}
		byte b = TEnumAsByte<ESpineMouthShape>.op_Implicit(Keys[num2].Shape);
		if (b > 2)
		{
			return EVisualNovelMouthShape.Closed;
		}
		return (EVisualNovelMouthShape)b;
	}
}
