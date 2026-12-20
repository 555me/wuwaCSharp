using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace CSharpScript.Game.NewWorld.Pawn.OptimizationStrategy;

public class OptimizationStrategyComponent : EntityComponent
{
	private RangeComponent? RangeComp;

	private List<BaseOptimizationStrategy>? BaseOptimizationStrategyList;

	private bool IsReady;

	private List<IPerformanceOptimization>? OptimizationTypeList;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object param = args.GetP1<CreateEntityData>().GetParam<OptimizationStrategyComponent>();
		if (param == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)58, "[OptimizationStrategyComponent] 初始化基础数据失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		PerformanceOptimizationComponent val = (PerformanceOptimizationComponent)((param is PerformanceOptimizationComponent) ? param : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)58, "[OptimizationStrategyComponent] 初始化数据失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		OptimizationTypeList = val.PerformanceOptimizationList;
		return true;
	}

	protected override bool OnStart()
	{
		RangeComp = ((EntityComponent)this).Entity.GetComponent<RangeComponent>();
		if (RangeComp == null)
		{
			Log.Instance.Error((ELogModule)261, (ELogAuthor)58, "[OptimizationStrategyComponent] 组件缺失", new ReadOnlySpan<(string, object)>(("RangeComponent", (object)(RangeComp != null))));
			return false;
		}
		BaseOptimizationStrategyList = new List<BaseOptimizationStrategy>();
		InitOptimizationStrategy();
		EnableOptimizationStrategy();
		if (!EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnMyPlayerEntityInOutRange)))
		{
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnMyPlayerEntityInOutRange));
		}
		if (!EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnEntityInOutRangeLocal, (Delegate)new Action<bool, EntityHandle>(OnEntityInOutRangeLocal)))
		{
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnEntityInOutRangeLocal, (Delegate)new Action<bool, EntityHandle>(OnEntityInOutRangeLocal));
		}
		OnSceneInteractionLoadCompleted();
		Log.Instance.Info((ELogModule)261, (ELogAuthor)58, "[OptimizationStrategyComponent] OnStart", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	private void InitOptimizationStrategy()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (OptimizationTypeList == null || OptimizationTypeList.Count == 0)
		{
			return;
		}
		foreach (IPerformanceOptimization optimizationType in OptimizationTypeList)
		{
			AddOptimizationStrategy(optimizationType.Type);
		}
	}

	public void AddOptimizationStrategy(EPerformanceOptimizationType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!EPerformanceOptimizationMap.Map.TryGetValue(type, out Type value))
		{
			Log.Instance.Error((ELogModule)261, (ELogAuthor)58, "[OptimizationStrategyComponent] 未找到对应的Profile", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return;
		}
		BaseOptimizationStrategy item = (BaseOptimizationStrategy)Activator.CreateInstance(value);
		BaseOptimizationStrategyList.Add(item);
		Log.Instance.Info((ELogModule)261, (ELogAuthor)58, "[OptimizationStrategyComponent] AddOptimizationStrategy", new ReadOnlySpan<(string, object)>(("type", (object)type)));
	}

	private void EnableOptimizationStrategy()
	{
		foreach (BaseOptimizationStrategy baseOptimizationStrategy in BaseOptimizationStrategyList)
		{
			baseOptimizationStrategy.Enable();
		}
	}

	private void MyPlayerEntityInOutRange(bool isEnterRange)
	{
		foreach (BaseOptimizationStrategy baseOptimizationStrategy in BaseOptimizationStrategyList)
		{
			baseOptimizationStrategy.MyPlayerEntityInOutRange(isEnterRange);
		}
	}

	private void EntityInOutRange(bool isEnterRange, EntityHandle handle)
	{
		foreach (BaseOptimizationStrategy baseOptimizationStrategy in BaseOptimizationStrategyList)
		{
			baseOptimizationStrategy.EntityInOutRange(isEnterRange, handle);
		}
	}

	private void DisableOptimizationStrategy()
	{
		foreach (BaseOptimizationStrategy baseOptimizationStrategy in BaseOptimizationStrategyList)
		{
			baseOptimizationStrategy.Disable();
		}
	}

	private void OnSceneInteractionLoadCompleted()
	{
		IsReady = true;
	}

	private void OnMyPlayerEntityInOutRange(bool isEnter)
	{
		if (IsReady)
		{
			MyPlayerEntityInOutRange(isEnter);
		}
	}

	private void OnEntityInOutRangeLocal(bool isEnter, EntityHandle handle)
	{
		if (IsReady)
		{
			EntityInOutRange(isEnter, handle);
		}
	}

	protected override bool OnEnd()
	{
		DisableOptimizationStrategy();
		BaseOptimizationStrategyList = null;
		IsReady = false;
		if (!EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnMyPlayerEntityInOutRange)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnMyPlayerEntityInOutRange));
		}
		if (!EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnEntityInOutRangeLocal, (Delegate)new Action<bool, EntityHandle>(OnEntityInOutRangeLocal)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnEntityInOutRangeLocal, (Delegate)new Action<bool, EntityHandle>(OnEntityInOutRangeLocal));
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted);
		}
		Log.Instance.Info((ELogModule)261, (ELogAuthor)58, "[OptimizationStrategyComponent] OnEnd", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		OptimizationStrategyComponent optimizationStrategyComponent = (OptimizationStrategyComponent)(object)componentTemplate;
		if (optimizationStrategyComponent.RangeComp == null)
		{
			RangeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RangeComp), "RangeComp"))
		{
			return false;
		}
		if (optimizationStrategyComponent.BaseOptimizationStrategyList == null)
		{
			BaseOptimizationStrategyList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BaseOptimizationStrategyList), "BaseOptimizationStrategyList"))
		{
			return false;
		}
		IsReady = optimizationStrategyComponent.IsReady;
		if (optimizationStrategyComponent.OptimizationTypeList == null)
		{
			OptimizationTypeList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OptimizationTypeList), "OptimizationTypeList"))
		{
			return false;
		}
		return true;
	}
}
