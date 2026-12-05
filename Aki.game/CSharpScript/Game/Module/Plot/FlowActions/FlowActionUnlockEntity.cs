using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionUnlockEntity : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		foreach (int entityId in ((UnlockEntity)((val is UnlockEntity) ? val : null)).EntityIds)
		{
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			object obj;
			if (entityByPbDataId == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<LevelTagComponent>() : null);
			}
			LevelTagComponent levelTagComponent = (LevelTagComponent)obj;
			if (levelTagComponent == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("pbDataId", entityId);
				buffer[1] = ("actionId", ActionInfo.ActionId);
				instance.Warn((ELogModule)112, (ELogAuthor)32, "找不对对应的实体", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				levelTagComponent.RemoveServerTagByIdLocal(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.锁定"], "FlowActionUnlockEntity");
			}
		}
	}
}
