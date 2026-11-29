using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

public class CurveUtils
{
	[StaticVariableRuleIgnore]
	public static readonly LinearCurve DefaultLinear = new LinearCurve();

	[StaticVariableRuleIgnore]
	public static readonly SquaredCurve DefaultPara = new SquaredCurve(new float[1] { 2f });

	[StaticVariableRuleIgnore]
	public static readonly CubicCurve DefaultCubic = new CubicCurve(new float[1]);

	public static T CreateCurve<T>(ECurveType curveType, params float[] @params) where T : CurveBase
	{
		CurveBase val = CreateCurve(curveType, @params);
		return (T)(object)((val is T) ? val : null);
	}

	public static CurveBase CreateCurve(ECurveType curveType, params float[] @params)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		return curveType switch
		{
			ECurveType.Linear => (CurveBase)(object)DefaultLinear, 
			ECurveType.Cubic => (CurveBase)new CubicCurve(@params), 
			ECurveType.CubicWithStartSlope => (CurveBase)new CubicCurveWithStartSlope(@params), 
			ECurveType.Squared => (CurveBase)new SquaredCurve(@params), 
			ECurveType.Power => (CurveBase)new PowerCurve(@params), 
			ECurveType.Power2 => (CurveBase)new PowerCurve2(@params), 
			_ => (CurveBase)(object)DefaultLinear, 
		};
	}

	public static CurveBase CreateCurveByStruct(SBaseCurve? curveStruct)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)curveStruct == (UnrealScriptStructProxy)null)
		{
			return (CurveBase)(object)DefaultLinear;
		}
		return CreateCurveByStructInternal(OneOf<SFloatCurve, SBaseCurve>.op_Implicit(curveStruct));
	}

	public static CurveBase CreateCurveByStruct(SFloatCurve? curveStruct)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)curveStruct == (UnrealScriptStructProxy)null)
		{
			return (CurveBase)(object)DefaultLinear;
		}
		return CreateCurveByStructInternal(OneOf<SFloatCurve, SBaseCurve>.op_Implicit(curveStruct));
	}

	private static CurveBase CreateCurveByStructInternal(OneOf<SFloatCurve, SBaseCurve> curveStruct)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected Obj, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Expected Obj, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Expected Obj, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected Obj, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected Obj, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected Obj, but got Unknown
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected Obj, but got Unknown
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		if (curveStruct.IsT1)
		{
			SFloatCurve asT = curveStruct.AsT1;
			if (asT.FloatCurve == null)
			{
				Log.Instance.Error((ELogModule)8, (ELogAuthor)58, "浮点曲线参数不合法", default(ReadOnlySpan<(string, object)>));
				return (CurveBase)(object)DefaultLinear;
			}
			return (CurveBase)new FloatCurve(asT.FloatCurve);
		}
		if (curveStruct.IsT2)
		{
			SBaseCurve asT2 = curveStruct.AsT2;
			switch (TEnumAsByte<EBaseCurveType>.op_Implicit(asT2.CurveType))
			{
			case EBaseCurveType.线性:
				return (CurveBase)(object)DefaultLinear;
			case EBaseCurveType.三阶_S函数:
				return (CurveBase)new CubicCurve(new float[1] { asT2.N });
			case EBaseCurveType.三阶_反S函数:
				if (asT2.N == 0f)
				{
					Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "三阶 - 反S函数不接受0作为N", default(ReadOnlySpan<(string, object)>));
					return (CurveBase)(object)DefaultLinear;
				}
				return (CurveBase)new CubicCurve(new float[1] { 1f / asT2.N });
			case EBaseCurveType.三阶_凹函数:
				if (asT2.N == 0f)
				{
					Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "三阶 - 凹函数不接受0作为N", default(ReadOnlySpan<(string, object)>));
					return (CurveBase)(object)DefaultLinear;
				}
				return (CurveBase)new CubicCurveWithStartSlope(new float[1] { 1f / asT2.N });
			case EBaseCurveType.三阶_凸函数:
				return (CurveBase)new CubicCurveWithStartSlope(new float[1] { asT2.N });
			case EBaseCurveType.二阶_凹函数:
				if (asT2.N == 0f)
				{
					Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "二阶 - 凹函数不接受0作为N", default(ReadOnlySpan<(string, object)>));
					return (CurveBase)(object)DefaultLinear;
				}
				return (CurveBase)new SquaredCurve(new float[1] { 1f / asT2.N });
			case EBaseCurveType.二阶_凸函数:
				return (CurveBase)new SquaredCurve(new float[1] { asT2.N });
			case EBaseCurveType.幂函数_凹函数:
				return (CurveBase)new PowerCurve3(new float[1] { asT2.N });
			case EBaseCurveType.幂函数_凸函数:
				if (asT2.N == 0f)
				{
					Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "幂函数 - 凸函数不接受0作为N", default(ReadOnlySpan<(string, object)>));
					return (CurveBase)(object)DefaultLinear;
				}
				return (CurveBase)new PowerCurve3(new float[1] { 1f / asT2.N });
			case EBaseCurveType.幂函数_S函数:
				if (asT2.N == 0f)
				{
					Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "幂函数 - S函数不接受0作为N", default(ReadOnlySpan<(string, object)>));
					return (CurveBase)(object)DefaultLinear;
				}
				return (CurveBase)new PowerCurve(new float[1] { 1f / asT2.N });
			case EBaseCurveType.幂函数_反S函数:
				return (CurveBase)new PowerCurve(new float[1] { asT2.N });
			case EBaseCurveType.幂函数_抛物线:
				return (CurveBase)new PowerCurve2(new float[1] { asT2.N });
			case EBaseCurveType.缓入缓出:
				return (CurveBase)new CubicBezierCurve(new float[4] { 0.75f, 0f, 0.25f, 1f });
			case EBaseCurveType.缓入急出:
				return (CurveBase)new CubicBezierCurve(new float[4] { 0.6f, 0f, 1f, 0.4f });
			case EBaseCurveType.急入缓出:
				return (CurveBase)new CubicBezierCurve(new float[4] { 0f, 0.6f, 0.4f, 1f });
			case EBaseCurveType.急入急出:
				return (CurveBase)new CubicBezierCurve(new float[4] { 0f, 0.75f, 1f, 0.25f });
			case EBaseCurveType.资产曲线:
				if (asT2.FloatCurve == null)
				{
					Log.Instance.Error((ELogModule)8, (ELogAuthor)104, "资产曲线 FloatCurve 为空,回退到默认线性曲线", default(ReadOnlySpan<(string, object)>));
					return (CurveBase)(object)DefaultLinear;
				}
				return (CurveBase)new FloatCurve(asT2.FloatCurve);
			default:
				Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "无效曲线类型", new ReadOnlySpan<(string, object)>(("Type", (object)asT2.CurveType)));
				return (CurveBase)(object)DefaultLinear;
			}
		}
		return (CurveBase)(object)DefaultLinear;
	}

	static CurveUtils()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
	}
}
