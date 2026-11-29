using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Escape;
using CSharpScript.Game.LevelGamePlay.Escape.FlowerSea;

namespace Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay.Handlers;

public class FlowerSeaEscapeOpenHandler : ISimpleGameplayOpenHandler<IFlowerSeaEscape>, ISimpleGameplayOpenHandler, ISimpleGameplayHandlerBase
{
	public ESimpleGameplayType Type => (ESimpleGameplayType)30;

	public void Open(IFlowerSeaEscape config, OpenSimpleGameplay parameters, ISimpleGameplayOpenHost host)
	{
		if (host.Context.Type != EGeneralContextType.Entity)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)101, "[FlowerSeaEscape] 只能从管理实体上下文开启", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (string.IsNullOrEmpty(parameters.FinishSendSelfEvent) || string.IsNullOrEmpty(parameters.FailSendSelfEvent))
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)101, "[FlowerSeaEscape] 必须配置成功和失败自身事件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int value = ((EntityContext)host.Context).EntityId.Value;
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntityById(value)?.Entity;
		CreatureDataComponent creatureDataComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CreatureDataComponent>() : null);
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid || creatureDataComponent == null)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)101, "[FlowerSeaEscape] 管理实体无效或缺少 CreatureDataComponent", new ReadOnlySpan<(string, object)>(("ControlEntityId", (object)value)));
			return;
		}
		host.SetFinishSendSelfEvent(parameters.FinishSendSelfEvent);
		host.SetFailSendSelfEvent(parameters.FailSendSelfEvent);
		host.SetCreatureDataId(creatureDataComponent.GetCreatureDataId());
		if (EscapeGameplayController.Instance.StartUnique(new FlowerSeaEscapeRuntime(value, config), (EEscapeGameplayResult result) =>
		{
			host.FinishWithResultCallback(result == EEscapeGameplayResult.Success);
		}) == 0)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)101, "[FlowerSeaEscape] 已有花海玩法运行，拒绝重复启动", new ReadOnlySpan<(string, object)>(("RequestedControlEntityId", (object)value)));
		}
	}
}
