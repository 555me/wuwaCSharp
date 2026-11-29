using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.SceneItem.Common.Define;
using CSharpScript.Game.NewWorld.SceneItem.Controller;
using CSharpScript.Game.NewWorld.SceneItem.Interface;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

[Controller(0)]
public class ElementalFieldGraphController : ControllerBase
{
	private readonly Vector TempToCandidate = Vector.Create();

	private readonly Vector TempAwayFromPlayer = Vector.Create();

	private readonly Vector TempDebugDraw = Vector.Create();

	private static ElementalFieldGraphController? _Instance;

	public static ElementalFieldGraphController Instance => _Instance;

	private int GetDebugLevel()
	{
		return SundryModel.Instance?.GetModuleDebugLevel("ElementalFieldGraph") ?? 0;
	}

	public ISceneItemGraphSelectResult? SelectWanderPoint(ISceneItemGraph graph, Vector selfLocation, float onNodeRadius, Nullable elementalType = null)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = SceneItemGraphController.Instance.CollectCandidates(graph, selfLocation, onNodeRadius);
		if (list.Count == 0)
		{
			return null;
		}
		int debugLevel = GetDebugLevel();
		bool flag = debugLevel >= 4;
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			Vector nodeLocation = graph.GetNodeLocation(item);
			if (nodeLocation == null)
			{
				continue;
			}
			if (IsNodeInfluenced(graph, item, elementalType))
			{
				if (flag)
				{
					DebugDrawCandidate(debugLevel, nodeLocation, SceneItemGraphDefine.selectInvalidColor, $"{item} NodeInfluenced", 2);
				}
				continue;
			}
			if (ElementalFieldVolumeController.Instance.IsSegmentInAnyField(selfLocation, nodeLocation, elementalType))
			{
				if (flag)
				{
					DebugDrawCandidate(debugLevel, nodeLocation, SceneItemGraphDefine.selectInvalidColor, $"{item} PathInfluenced", 2);
				}
				continue;
			}
			if (flag)
			{
				DebugDrawCandidate(debugLevel, nodeLocation, SceneItemGraphDefine.selectValidColor, $"{item} Valid", 2);
			}
			list2.Add(item);
		}
		if (list2.Count == 0)
		{
			return null;
		}
		int index = Math.Min((int)Math.Floor(MathUtils.Instance.GetRandomRange(0.0, (double)list2.Count)), list2.Count - 1);
		int num = list2[index];
		Vector nodeLocation2 = graph.GetNodeLocation(num);
		if (nodeLocation2 == null)
		{
			return null;
		}
		if (flag)
		{
			DebugDrawPicked(debugLevel, selfLocation, nodeLocation2, num);
		}
		return new SceneItemGraphSelectResult
		{
			NodeId = num,
			Location = nodeLocation2
		};
	}

	public ISceneItemGraphSelectResult? SelectFleePoint(ISceneItemGraph graph, Vector selfLocation, Vector playerLocation, float onNodeRadius, Nullable elementalType = null)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = SceneItemGraphController.Instance.CollectCandidates(graph, selfLocation, onNodeRadius);
		if (list.Count == 0)
		{
			return null;
		}
		int debugLevel = GetDebugLevel();
		bool flag = debugLevel >= 4;
		Vector tempAwayFromPlayer = TempAwayFromPlayer;
		selfLocation.Subtraction(playerLocation, tempAwayFromPlayer);
		tempAwayFromPlayer.Normalize(9.99999993922529E-09);
		if (flag)
		{
			Vector tempDebugDraw = TempDebugDraw;
			tempAwayFromPlayer.Multiply(200.0, tempDebugDraw);
			tempDebugDraw.Addition(selfLocation, tempDebugDraw);
			DebugDrawArrow(selfLocation, tempDebugDraw, SceneItemGraphDefine.selectAwayDirColor);
		}
		int? num = null;
		double num2 = double.MinValue;
		int? num3 = null;
		double num4 = double.MinValue;
		foreach (int item in list)
		{
			Vector nodeLocation = graph.GetNodeLocation(item);
			if (nodeLocation == null)
			{
				continue;
			}
			Vector tempToCandidate = TempToCandidate;
			nodeLocation.Subtraction(selfLocation, tempToCandidate);
			if (tempToCandidate.Normalize(9.99999993922529E-09))
			{
				double num5 = tempToCandidate.DotProduct(tempAwayFromPlayer);
				if (num5 > num2)
				{
					num2 = num5;
					num = item;
				}
				bool flag2 = IsNodeInfluenced(graph, item, elementalType) || ElementalFieldVolumeController.Instance.IsSegmentInAnyField(selfLocation, nodeLocation, elementalType);
				if (!flag2 && num5 > num4)
				{
					num4 = num5;
					num3 = item;
				}
				if (flag)
				{
					DebugDrawCandidate(debugLevel, nodeLocation, flag2 ? SceneItemGraphDefine.selectInvalidColor : SceneItemGraphDefine.selectValidColor, $"{item} Score {num5.ToString("F2")}{(flag2 ? " Influenced" : "")}", 3);
				}
			}
		}
		int? num6 = num3 ?? num;
		if (!num6.HasValue)
		{
			return null;
		}
		Vector nodeLocation2 = graph.GetNodeLocation(num6.Value);
		if (nodeLocation2 == null)
		{
			return null;
		}
		if (flag)
		{
			DebugDrawPicked(debugLevel, selfLocation, nodeLocation2, num6.Value);
		}
		return new SceneItemGraphSelectResult
		{
			NodeId = num6.Value,
			Location = nodeLocation2
		};
	}

	public bool IsNodeInfluenced(ISceneItemGraph graph, int nodeId, Nullable elementalType = null)
	{
		Vector nodeLocation = graph.GetNodeLocation(nodeId);
		if (nodeLocation == null)
		{
			return false;
		}
		return ElementalFieldVolumeController.Instance.IsLocationInAnyField(nodeLocation, elementalType);
	}

	private void DebugDrawCandidate(int debugLevel, Vector location, FLinearColor color, string text, int zOffsetRatio = 1)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		UWorld world = GlobalData.World;
		if (world != null)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, location.ToUeVector(false), 35f, 12, (Nullable)color, 5f, 3f);
			if (debugLevel >= 6 && text.Length > 0)
			{
				FVectorDouble val = new FVectorDouble(location.X, location.Y, location.Z + (double)(70f * (float)zOffsetRatio));
				UKismetSystemLibrary.D_DrawDebugString((UObject)(object)world, val, text, (AActor)null, (Nullable)color, 5f);
			}
		}
	}

	private void DebugDrawPicked(int debugLevel, Vector selfLocation, Vector pickedLocation, int pickedId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		DebugDrawCandidate(debugLevel, pickedLocation, SceneItemGraphDefine.selectPickedColor, $"Picked {pickedId}", 2);
		DebugDrawArrow(selfLocation, pickedLocation, SceneItemGraphDefine.selectPickedColor);
	}

	private void DebugDrawArrow(Vector from, Vector to, FLinearColor color)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UWorld world = GlobalData.World;
		if (world != null)
		{
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)world, from.ToUeVector(false), to.ToUeVector(false), 100f, color, 5f, 3f);
		}
	}

	public static ElementalFieldGraphController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ElementalFieldGraphController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ElementalFieldGraphController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
