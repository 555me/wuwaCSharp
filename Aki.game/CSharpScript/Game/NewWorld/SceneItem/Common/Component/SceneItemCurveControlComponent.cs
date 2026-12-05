using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem.CurveControl;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class SceneItemCurveControlComponent : EntityComponent
{
	private const float STEP_TIME = 0.05f;

	private CurveControlBase? CurveControl;

	private BaseActorComponent? ActorComp;

	private bool FirstTick = true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		object? obj = ((args != null) ? args.GetP1<CreateEntityData>() : null)?.GetParam<SceneItemCurveControlComponent>();
		CurveControlComponent val = (CurveControlComponent)((obj is CurveControlComponent) ? obj : null);
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		CurveControlFactory instance = CurveControlFactory.Instance;
		IChargeSlashControl curveControlConfig = val.CurveControlConfig;
		CurveControl = instance.CreateCurveControl((curveControlConfig != null) ? new Nullable(((ICurveControlConfig)curveControlConfig).Type) : ((Nullable)null));
		if (CurveControl == null)
		{
			Log instance2 = Log.Instance;
			(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance2.Error((ELogModule)271, (ELogAuthor)32, "[CurveControl] CreateCurveControl Failed", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		CurveControl.Init(((EntityComponent)this).Entity, val);
		((EntityComponent)this).DisableByKey((EEntityDisableKey)6, false);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (FirstTick)
		{
			FirstTick = false;
		}
		else if (CurveControl == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)271, (ELogAuthor)32, "[CurveControl] OnTick Failed", new ReadOnlySpan<(string, object)>(in reference));
			((EntityComponent)this).DisableByKey((EEntityDisableKey)6, false);
			FirstTick = true;
		}
		else if (!CurveControl.Tick(delta))
		{
			((EntityComponent)this).DisableByKey((EEntityDisableKey)6, false);
			FirstTick = true;
		}
	}

	public void StartPerformance(float delayTime)
	{
		if (CurveControl == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)271, (ELogAuthor)32, "[CurveControl] StartPerformance Failed", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		if (val == null)
		{
			Log.Instance.Error((ELogModule)271, (ELogAuthor)32, "curCharEntity is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseAttributeComponent component = val.GetComponent<BaseAttributeComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)271, (ELogAuthor)32, "attrComp is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float currentValue = component.GetCurrentValue((EAttributeType)63);
		float num = component.GetCurrentValue((EAttributeType)61) / currentValue * 0.05f;
		float num2 = component.GetCurrentValue((EAttributeType)65) / currentValue * 0.05f - num;
		CurveControl.SetAllTime((num - delayTime) * 1000f, num2 * 1000f, 2500f);
		CurveControl.Start();
		((EntityComponent)this).EnableByKey((EEntityDisableKey)6, true);
	}

	public void StopPerformance()
	{
		if (CurveControl != null && !CurveControl.IsStop())
		{
			CurveControl.Stop();
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemCurveControlComponent sceneItemCurveControlComponent = (SceneItemCurveControlComponent)(object)componentTemplate;
		if (sceneItemCurveControlComponent.CurveControl == null)
		{
			CurveControl = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurveControl), "CurveControl"))
		{
			return false;
		}
		if (sceneItemCurveControlComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		FirstTick = sceneItemCurveControlComponent.FirstTick;
		return true;
	}
}
