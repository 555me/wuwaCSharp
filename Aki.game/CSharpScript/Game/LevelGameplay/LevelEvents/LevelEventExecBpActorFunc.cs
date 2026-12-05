using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.PCG.CarPaint.BluePrints;
using AkiClient.Game.Aki.Render.RuntimeBP.PCG.PBD_PhysicBridge.BP;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventExecBpActorFunc : LevelEventBase
{
	public LevelEventExecBpActorFunc(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		ExecBpActorFunc val = (ExecBpActorFunc)(object)((inParams is ExecBpActorFunc) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] 参数不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EBpActorFuncType type = val.ExecFuncType.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IBpActorFuncTypeBase execFuncType = val.ExecFuncType;
				HandleBrokenBridgeEffectInMobile((IBrokenBridgeEffectInMobileBpActorFunc?)(object)((execFuncType is IBrokenBridgeEffectInMobileBpActorFunc) ? execFuncType : null), context);
				FinishExecute(value: true);
			}
			else
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] 未支持的蓝图函数类型", new ReadOnlySpan<(string, object)>(("ExecFuncType", (object)val.ExecFuncType)));
			}
		}
		else
		{
			IBpActorFuncTypeBase execFuncType2 = val.ExecFuncType;
			HandleCarPaintChange((ICarPaintChangeBpActorFunc?)(object)((execFuncType2 is ICarPaintChangeBpActorFunc) ? execFuncType2 : null), context);
			FinishExecute(value: true);
		}
	}

	private void HandleCarPaintChange(ICarPaintChangeBpActorFunc? param, GeneralContext context)
	{
		if (param == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] CarPaintChange参数不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(GetSceneRefActor(param.BpActor.PathName, context) is IBPI_CarPaintChange_C iBPI_CarPaintChange_C))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] BpActor不是BPI_CarPaintChange_C", new ReadOnlySpan<(string, object)>(("RefPath", (object)param.BpActor.PathName)));
			return;
		}
		Log.Instance.Info((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] HandleCarPaintChange", default(ReadOnlySpan<(string, object)>));
		iBPI_CarPaintChange_C.SetColorFunctionByBPI(_bool: true);
	}

	private void HandleBrokenBridgeEffectInMobile(IBrokenBridgeEffectInMobileBpActorFunc? param, GeneralContext context)
	{
		if (param == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)80, "[LevelEventExecBpActorFunc] BrokenBridgeEffectInMobile参数不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AActor sceneRefActor = GetSceneRefActor(param.BpActor.PathName, context);
		if (sceneRefActor == null)
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "[LevelEventExecBpActorFunc] Skip HandleBrokenBridgeEffectInMobile", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(sceneRefActor is IBPI_BridgeModels_BrokenMobile_C iBPI_BridgeModels_BrokenMobile_C))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)80, "[LevelEventExecBpActorFunc] BpActor不是BPI_BridgeModels_BrokenMobile_C", new ReadOnlySpan<(string, object)>(("RefPath", (object)param.BpActor.PathName)));
			return;
		}
		Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "[LevelEventExecBpActorFunc] HandleBrokenBridgeEffectInMobile", default(ReadOnlySpan<(string, object)>));
		iBPI_BridgeModels_BrokenMobile_C.BreakTrigger();
	}

	private AActor? GetSceneRefActor(string pathName, GeneralContext context)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (!(context is EntityContext entityContext))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] 此事件只能配置在SceneActorRefComponent中", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (!entityContext.EntityId.HasValue)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] EntityId不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Entity val = EntitySystem.Instance.Get(entityContext.EntityId.Value);
		if (val == null || !((ObjectBase)val).Valid)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] entity不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityContext.EntityId)));
			return null;
		}
		SceneItemReferenceComponent component = val.GetComponent<SceneItemReferenceComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] SceneItemReferenceComponent 组件不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		string[] array = pathName.Split('.');
		if (array.Length < 3)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] actor路径错误", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
			return null;
		}
		string text = array[1] + "." + array[2];
		if (!component.IsValidPlatFormPath(text))
		{
			return null;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroActorSubsystem.StaticClass()));
		UWorldSubsystem obj = ((subsystem is UKuroActorSubsystem) ? subsystem : null);
		AActor val2 = ((obj != null) ? ((UKuroActorSubsystem)obj).GetActor(new FName(text)) : null);
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Warn((ELogModule)119, (ELogAuthor)105, "[LevelEventExecBpActorFunc] 目标actor不存在", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
			return null;
		}
		return val2;
	}
}
