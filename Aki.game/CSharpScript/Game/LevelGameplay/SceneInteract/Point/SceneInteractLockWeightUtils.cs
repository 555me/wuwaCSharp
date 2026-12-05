using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point;

public class SceneInteractLockWeightUtils
{
	private const int DEFAULT_MAX_DISTANCE = 60;

	[StaticVariableRuleIgnore]
	private static readonly Vector Char2SelfDir = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector CameraDir = Vector.Create();

	public static double GetLockWeight(IExploreSkillSearchTargetCfg? config, Vector? location, Vector charLoc)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (config == null)
		{
			return 0.0;
		}
		IEnterScreenWeight val = (IEnterScreenWeight)(object)((config is IEnterScreenWeight) ? config : null);
		if (val == null)
		{
			IAngleWeight val2 = (IAngleWeight)(object)((config is IAngleWeight) ? config : null);
			if (val2 != null && (int)config.Type == 0)
			{
				return CalcAngleWeight(val2, location, charLoc);
			}
		}
		else if ((int)config.Type == 1)
		{
			return val.Weight;
		}
		return 0.0;
	}

	public static string BuildLockWeightDebugText(IExploreSkillSearchTargetCfg? config, Vector? location, Vector charLoc)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (config == null)
		{
			return "无SearchTargetCfg -> W=0";
		}
		IEnterScreenWeight val = (IEnterScreenWeight)(object)((config is IEnterScreenWeight) ? config : null);
		if (val == null)
		{
			IAngleWeight val2 = (IAngleWeight)(object)((config is IAngleWeight) ? config : null);
			if (val2 != null && (int)config.Type == 0)
			{
				return BuildAngleWeightDebugText(val2, location, charLoc);
			}
		}
		else if ((int)config.Type == 1)
		{
			return $"固定权重 -> W={val.Weight}";
		}
		return "未知打分类型 -> W=0";
	}

	private static double CalcAngleWeight(IAngleWeight lockConfig, Vector? location, Vector charLoc)
	{
		if (location == null)
		{
			return -3.402823466E+38;
		}
		double dot = CalcCameraDot(location, charLoc);
		int num = MatchAngleIndex(lockConfig, dot);
		if (num < 0)
		{
			return -3.402823466E+38;
		}
		double dist = Vector.Dist(location, charLoc) / 100.0;
		return (double)lockConfig.AngleWeight[num].Weight * CalcDistWeight(dist);
	}

	private static string BuildAngleWeightDebugText(IAngleWeight lockConfig, Vector? location, Vector charLoc)
	{
		if (location == null)
		{
			return "无位置 -> W=-Max";
		}
		double num = CalcCameraDot(location, charLoc);
		double value = Math.Acos(Math.Min(1.0, Math.Max(-1.0, num))) * 57.295780181884766;
		string value2 = string.Join(",", lockConfig.AngleWeight.ConvertAll((IEntityAngleWeight v) => $"{v.Angle}°:{v.Weight}"));
		int num2 = MatchAngleIndex(lockConfig, num);
		if (num2 >= 0)
		{
			IEntityAngleWeight val = lockConfig.AngleWeight[num2];
			int weight = val.Weight;
			double num3 = Vector.Dist(location, charLoc) / 100.0;
			double num4 = CalcDistWeight(num3);
			return $"夹角={value:F1}° 命中区间{val.Angle}° 角度权重={weight} [{value2}]\n距离={num3:F1}m 距离权重=max({60}-{num3:F1},1)={num4:F1} -> W={weight}x{num4:F1}={(double)weight * num4:F1}";
		}
		return $"夹角={value:F1}° 超出区间[{value2}] -> W=-Max";
	}

	private static double CalcCameraDot(Vector location, Vector charLoc)
	{
		Vector char2SelfDir = Char2SelfDir;
		char2SelfDir.DeepCopy(location);
		char2SelfDir.SubtractionEqual(charLoc);
		char2SelfDir.Normalize(9.99999993922529E-09);
		Vector cameraDir = CameraDir;
		CameraController.Instance.MainModel.CameraRotator.Vector(cameraDir);
		cameraDir.Normalize(9.99999993922529E-09);
		return Vector.DotProduct(char2SelfDir, cameraDir);
	}

	private static int MatchAngleIndex(IAngleWeight lockConfig, double dot)
	{
		int result = -1;
		for (int i = 0; i < lockConfig.AngleWeight.Count; i++)
		{
			if (dot > Math.Cos((float)lockConfig.AngleWeight[i].Angle * ((float)Math.PI / 180f)))
			{
				result = i;
			}
		}
		return result;
	}

	private static double CalcDistWeight(double dist)
	{
		if (!(60.0 - dist < 1.0))
		{
			return 60.0 - dist;
		}
		return 1.0;
	}
}
