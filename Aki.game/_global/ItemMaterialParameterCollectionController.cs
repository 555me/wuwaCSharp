using System;
using AkiClient.Game.Aki.Render.RuntimeBP.RenderData;
using UnrealEngine;
using UnrealEngine.Extension;

public class ItemMaterialParameterCollectionController
{
	public static void UpdateMaterialParameterCollection(ItemMaterialControllerMPCData_C Data, UMaterialParameterCollection Collection)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)Collection).IsValid())
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)33, "缺失交互物着色器参数文件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Enumerator<string, FLinearColor> enumerator = Data.Vector.GetEnumerator();
		string key;
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out key, out var value);
				string text = key;
				FLinearColor val = value;
				Nullable dynamicFName = FNameUtil.GetDynamicFName(text);
				if (dynamicFName.HasValue)
				{
					UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), Collection, dynamicFName.Value, ref val);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<string, float> enumerator2 = Data.Scalar.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Deconstruct(out key, out var value2);
				string text2 = key;
				float num = value2;
				Nullable dynamicFName2 = FNameUtil.GetDynamicFName(text2);
				if (dynamicFName2.HasValue)
				{
					UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), Collection, dynamicFName2.Value, num);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
