using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class ConfigCurveUtils
{
	public static CurveBase CreateCurveByBaseCurve(IBaseCurve baseCurve, UCurveFloat? preloadedCurveAsset = null)
	{
		return CurveUtils.CreateCurveByStruct(ConvertToBaseCurve(baseCurve, preloadedCurveAsset));
	}

	private static SBaseCurve ConvertToBaseCurve(IBaseCurve baseCurve, UCurveFloat? preloadedCurveAsset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		SBaseCurve sBaseCurve = new SBaseCurve();
		EBaseCurveType type = baseCurve.Type;
		switch (type - 1)
		{
		default:
			if ((int)type == 16)
			{
				sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.资产曲线);
				if (preloadedCurveAsset != null)
				{
					sBaseCurve.FloatCurve = preloadedCurveAsset;
				}
				else if (!string.IsNullOrEmpty(baseCurve.CurveAsset))
				{
					Log.Instance.Error((ELogModule)23, (ELogAuthor)104, "ConfigCurveUtils 资产曲线未预加载,回退到默认线性曲线", new ReadOnlySpan<(string, object)>(("Path", (object)baseCurve.CurveAsset)));
					sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.线性);
				}
			}
			else
			{
				sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.线性);
			}
			break;
		case 0:
			sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.二阶_凹函数);
			break;
		case 1:
			sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.二阶_凸函数);
			break;
		case 2:
			sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.三阶_凹函数);
			break;
		case 3:
			sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.三阶_凸函数);
			break;
		case 4:
			sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.三阶_S函数);
			break;
		case 5:
			sBaseCurve.CurveType = TEnumAsByte<EBaseCurveType>.op_Implicit(EBaseCurveType.三阶_反S函数);
			break;
		}
		sBaseCurve.N = baseCurve.N;
		return sBaseCurve;
	}
}
