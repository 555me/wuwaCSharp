using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class EffectParameterNiagara
{
	public List<(FName, float)>? UserParameterFloat { get; set; }

	public List<(FName, FLinearColor)>? UserParameterColor { get; set; }

	public List<(FName, FVector)>? UserParameterVector { get; set; }

	public List<(FName, TArray<FVector>)>? UserParameterArrayVector { get; set; }

	public List<(FName, float)>? MaterialParameterFloat { get; set; }

	public List<(FName, FLinearColor)>? MaterialParameterColor { get; set; }

	public void ToKuroEffectParameterNiagara(FKuroEffectNiagaraParametersStruct parameters)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected Obj, but got Unknown
		if (UserParameterFloat != null)
		{
			foreach (var item in UserParameterFloat)
			{
				FKuroParameterFloat val = new FKuroParameterFloat
				{
					Name = item.Item1,
					Value = item.Item2
				};
				parameters.UserParameterFloat.Add(val);
			}
		}
		if (UserParameterColor != null)
		{
			foreach (var item2 in UserParameterColor)
			{
				FKuroParameterLinearColor val2 = new FKuroParameterLinearColor
				{
					Name = item2.Item1,
					Value = item2.Item2
				};
				parameters.UserParameterColor.Add(val2);
			}
		}
		if (UserParameterVector != null)
		{
			foreach (var item3 in UserParameterVector)
			{
				FKuroParameterVector val3 = new FKuroParameterVector
				{
					Name = item3.Item1,
					Value = item3.Item2
				};
				parameters.UserParameterVector.Add(val3);
			}
		}
		if (UserParameterArrayVector != null)
		{
			foreach (var item4 in UserParameterArrayVector)
			{
				FKuroParameterArrayVector val4 = new FKuroParameterArrayVector
				{
					Name = item4.Item1,
					Value = item4.Item2
				};
				parameters.UserParameterArrayVector.Add(val4);
			}
		}
		if (MaterialParameterFloat != null)
		{
			foreach (var item5 in MaterialParameterFloat)
			{
				FKuroParameterFloat val5 = new FKuroParameterFloat
				{
					Name = item5.Item1,
					Value = item5.Item2
				};
				parameters.MaterialParameterFloat.Add(val5);
			}
		}
		if (MaterialParameterColor == null)
		{
			return;
		}
		foreach (var item6 in MaterialParameterColor)
		{
			FKuroParameterLinearColor val6 = new FKuroParameterLinearColor
			{
				Name = item6.Item1,
				Value = item6.Item2
			};
			parameters.MaterialParameterColor.Add(val6);
		}
	}
}
