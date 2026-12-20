using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class EntityPhotoBehaviorNode(int nodeId) : ChildQuestNodeBase(nodeId)
{
	public ITakePhotoPosCondition? TakePlace;

	public ITakePhotoTimeCondition? TakeTime;

	public List<IPhotoTarget> TakeTargetArray = new List<IPhotoTarget>();

	public ITakePhoto2Condition? OverrideConfig;

	public bool CanDetectWhenNotTracking
	{
		get
		{
			ITakePhoto2Condition? overrideConfig = OverrideConfig;
			if (overrideConfig == null)
			{
				return false;
			}
			return overrideConfig.CanDetectWhenNotTracking == true;
		}
	}

	public int RangeEntity
	{
		get
		{
			ITakePhoto2Condition? overrideConfig = OverrideConfig;
			int? num;
			if (overrideConfig == null)
			{
				num = null;
			}
			else
			{
				ITakePhoto2PosCondition posCondition = overrideConfig.PosCondition;
				num = ((posCondition != null) ? new int?(posCondition.RangeEntity) : ((int?)null));
			}
			int? num2 = num;
			int? num3;
			if (!num2.HasValue)
			{
				ITakePhotoPosCondition? takePlace = TakePlace;
				num3 = ((takePlace != null) ? new int?(takePlace.RangeEntity) : ((int?)null));
			}
			else
			{
				num3 = num2;
			}
			int? num4 = num3;
			if (!num4.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("TreeId", InnerTreeConfigId);
				buffer[1] = ("NodeId", InnerNodeId);
				instance.Error((ELogModule)230, (ELogAuthor)27, "拍照节点未配置坐标", (ReadOnlySpan<(string, object)>)buffer);
				return 0;
			}
			return num4.Value;
		}
	}

	public bool IsOverrideConfig()
	{
		return OverrideConfig != null;
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		ITakePhotoCondition val2 = (ITakePhotoCondition)(object)((condition is ITakePhotoCondition) ? condition : null);
		if (val2 != null)
		{
			TakeTime = val2.TimeCondition;
			TakePlace = val2.PosCondition;
			TakeTargetArray = val2.PhotoTargets;
			return true;
		}
		IQuestCondition condition2 = val.Condition;
		ITakePhoto2Condition val3 = (ITakePhoto2Condition)(object)((condition2 is ITakePhoto2Condition) ? condition2 : null);
		if (val3 != null)
		{
			OverrideConfig = val3;
			return true;
		}
		return false;
	}

	protected override void OnNodeActive()
	{
		base.OnNodeActive();
		PhotographController.Instance.AddActivePhotoNode(this);
	}

	protected override void OnNodeDeActive(bool success)
	{
		base.OnNodeDeActive(success);
		PhotographController.Instance.RemoveActivePhotoNode(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		PhotographController.Instance.RemoveActivePhotoNode(this);
	}

	public void UseSubmitNode()
	{
		SubmitNode();
	}

	public int? GetDungeonId()
	{
		return Blackboard?.DungeonId;
	}
}
