using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopSubConditionDataBase
{
	public int Id;

	public int Current;

	public int Target;

	public ECoopSubConditionType TaskType;

	public string Title = "";

	public CoopSubConditionDataBase(int id, ECoopSubConditionType taskType)
	{
		Id = id;
		TaskType = taskType;
	}

	public virtual bool IsShowJumpBtn()
	{
		return false;
	}

	public virtual bool IsTaskDone()
	{
		return false;
	}

	public virtual void RefreshData(CoopTaskCompleteInfo data)
	{
	}

	public virtual void OnJumpClick()
	{
	}

	public void JumpMapMark(int traceMapId, int traceMarkId)
	{
		Nullable config = MapConfig.Instance.GetConfigMark(traceMarkId);
		WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: false, null, (bool success, int viewId) =>
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (success)
			{
				MapModel.Instance.CreateTempMapMark(traceMarkId);
				WorldMapController instance = WorldMapController.Instance;
				MapMark value = config.Value;
				instance.FocalMarkItem((EMarkType)value.ObjectType, traceMarkId);
			}
		});
	}
}
