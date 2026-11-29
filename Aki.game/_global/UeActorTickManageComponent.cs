using System;
using Aki.Protocol;

public class UeActorTickManageComponent : EntityComponent
{
	private BaseActorComponent? ActorComp;

	public override Type[] Dependencies => new Type[1] { typeof(BaseActorComponent) };

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		ActorComp.Owner.SetKuroOnlyTickOutside(true);
	}

	protected override void OnTick(float delta)
	{
		if (PerformanceController.Instance.IsOpenCatchWorldEntity)
		{
			string text = $"DeltaSeconds: {((EntityComponent)this).Entity.GetDeltaSeconds().ToString("F2")}, TickInterval: {((EntityComponent)this).Entity.GetTickInterval()}, Distance: {((EntityComponent)this).Entity.DistanceWithCamera.ToString("F2")}";
			CharacterUnifiedStateComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
			if (component != null)
			{
				bool isInFighting = component.IsInFighting;
				text += $" IsInFight: {isInFighting}";
			}
			Stat.CreateNoFlameGraph(text, "", "");
		}
		ActorComp.Owner.KuroTickActorOutside(delta * 0.001f);
	}

	public int DisableTickWithLog(string reason)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int num = ((EntityComponent)this).Disable(reason);
		CreatureController instance = CreatureController.Instance;
		Nullable val = ActorComp.CreatureData?.GetEntityType();
		if (instance.CheckEnableEntityLog(val.HasValue ? new Nullable(OneOf<EEntityType, EntityHandle>.op_Implicit(val.GetValueOrDefault())) : ((Nullable)null)))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", ActorComp.CreatureData?.GetCreatureDataId());
			buffer[1] = ("PbDataId", ActorComp.CreatureData?.GetPbDataId());
			buffer[2] = ("Handle", num);
			buffer[3] = ("Reason", reason);
			instance2.Info((ELogModule)9, (ELogAuthor)3, "DisableTick", (ReadOnlySpan<(string, object)>)buffer);
		}
		return num;
	}

	public bool EnableTickWithLog(int handle, string reason)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		CreatureController instance = CreatureController.Instance;
		Nullable val = ActorComp.CreatureData?.GetEntityType();
		if (instance.CheckEnableEntityLog(val.HasValue ? new Nullable(OneOf<EEntityType, EntityHandle>.op_Implicit(val.GetValueOrDefault())) : ((Nullable)null)))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", ActorComp.CreatureData?.GetCreatureDataId());
			buffer[1] = ("PbDataId", ActorComp.CreatureData?.GetPbDataId());
			buffer[2] = ("Handle", handle);
			buffer[3] = ("Reason", reason);
			instance2.Info((ELogModule)9, (ELogAuthor)3, "EnableTick", (ReadOnlySpan<(string, object)>)buffer);
		}
		return ((EntityComponent)this).Enable((int?)handle, reason);
	}

	public string DumpDisableTickInfo()
	{
		return ((EntityComponent)this).DumpDisableInfo();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((UeActorTickManageComponent)(object)componentTemplate).ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		return true;
	}
}
