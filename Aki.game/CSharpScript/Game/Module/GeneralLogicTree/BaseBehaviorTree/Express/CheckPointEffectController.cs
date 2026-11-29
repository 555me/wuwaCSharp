using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;

public class CheckPointEffectController(Blackboard Blackboard)
{
	private class CheckPointEffectInfo
	{
		public string EffectPathKey = "";

		public Vector EffectSpawnPosition = Vector.ZeroVectorProxy;
	}

	private readonly Dictionary<int, CheckPointEffectInfo> EffectSpawnInfos = new Dictionary<int, CheckPointEffectInfo>();

	private readonly Dictionary<int, int> EffectHandles = new Dictionary<int, int>();

	public void EnableAllEffects(bool value)
	{
		foreach (var (nodeId, info) in EffectSpawnInfos)
		{
			if (value)
			{
				SpawnEffect(nodeId, info);
			}
			else
			{
				StopEffect(nodeId);
			}
		}
	}

	public void UpdateOnChildQuestNodeStatusChange(ChildQuestNodeBase node, bool bStart, bool bEnd)
	{
		if (node.TrackTarget == null || !(node is ReachAreaBehaviorNode reachAreaBehaviorNode))
		{
			return;
		}
		if (bStart)
		{
			bool isOccupied = Blackboard.IsOccupied;
			if (!string.IsNullOrEmpty(reachAreaBehaviorNode.EffectPathKey))
			{
				OnNodeStart(node.NodeId, reachAreaBehaviorNode.EffectPathKey, reachAreaBehaviorNode.GetTargetPosition(), isOccupied);
			}
		}
		if (bEnd)
		{
			OnNodeEnd(node.NodeId);
		}
	}

	private void OnNodeStart(int nodeId, string effectPathKey, Vector effectSpawnPosition, bool bOccupied)
	{
		if (!EffectSpawnInfos.TryGetValue(nodeId, out CheckPointEffectInfo value))
		{
			value = new CheckPointEffectInfo
			{
				EffectPathKey = effectPathKey,
				EffectSpawnPosition = effectSpawnPosition
			};
			EffectSpawnInfos[nodeId] = value;
			if (!bOccupied)
			{
				SpawnEffect(nodeId, value);
			}
		}
	}

	private void OnNodeEnd(int nodeId)
	{
		EffectSpawnInfos.Remove(nodeId);
		StopEffect(nodeId);
	}

	public void OnBtApplyExpressionOccupation(bool bSelf)
	{
		if (!bSelf)
		{
			EnableAllEffects(value: true);
		}
	}

	public void OnBtReleaseExpressionOccupation(bool bSelf)
	{
		if (!bSelf)
		{
			EnableAllEffects(value: false);
		}
	}

	private void SpawnEffect(int nodeId, CheckPointEffectInfo info)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		string effectPath = EffectUtil.GetEffectPath((!string.IsNullOrEmpty(info.EffectPathKey)) ? info.EffectPathKey : "DA_Fx_Group_Sl3_Cishi_10idle");
		if (StringUtils.IsBlank(effectPath))
		{
			return;
		}
		EffectSystem instance = EffectSystem.Instance;
		UWorld? world = GlobalData.World;
		FVectorDouble val = info.EffectSpawnPosition.ToUeVector(false);
		instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref Rotator.ZeroRotator, ref val, ref Vector.OneVector)), effectPath, "[CheckPointEffectController.CreateTrackEffect]", null, EEffectType.Scene, null, (ELoadEffectResult result, int handle) =>
		{
			if (result != ELoadEffectResult.Success)
			{
				Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "GeneralLogicTree:CheckPointEffectController.SpawnEffect 错误", new ReadOnlySpan<(string, object)>(("result", (object)result)));
			}
			else if (handle != 0)
			{
				if (EffectHandles.ContainsKey(nodeId))
				{
					StopEffect(nodeId);
				}
				EffectHandles[nodeId] = handle;
				EffectSystem.Instance.RegisterCustomCheckOwnerFunc(handle, (int _) => EffectHandles.ContainsKey(nodeId));
			}
		});
	}

	public void StopEffect(int nodeId)
	{
		if (EffectHandles.Remove(nodeId, out var value) && EffectSystem.Instance.IsValid(value))
		{
			EffectSystem.Instance.StopEffectById(value, "[CheckPointEffectController.End]", immediately: true);
		}
	}
}
