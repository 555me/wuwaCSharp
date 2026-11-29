using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public sealed class BindGroupEntityWhiteFilter : EntityToLoadFilter
{
	private readonly HashSet<long> WhiteListForBindGroups = new HashSet<long>();

	public override string DebugName => "BindGroupEntityWhiteFilter";

	public override EFilterType FilterType => EFilterType.BindGroup;

	public BindGroupEntityWhiteFilter()
	{
		TargetCriteriaInternal = TargetCriteriaFunc;
	}

	private bool TargetCriteriaFunc(EntityHandle entityHandle)
	{
		IReadOnlyList<long> bindGroup = CreatureGroupController.Instance.GetBindGroup(entityHandle.CreatureDataId);
		if (bindGroup == null)
		{
			return false;
		}
		foreach (long item in bindGroup)
		{
			WhiteListForBindGroups.Add(item);
		}
		if (CreatureModel.Instance.EnableEntityLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("creatureDataId", entityHandle.CreatureDataId);
			buffer[1] = ("group", string.Join(",", bindGroup));
			buffer[2] = ("whiteList", WhiteListForBindGroups);
			instance.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:加入实体组白名单", (ReadOnlySpan<(string, object)>)buffer);
		}
		return WhiteListForBindGroups.Contains(entityHandle.CreatureDataId);
	}

	public override void Init()
	{
		base.Init();
		EventSystem.Instance.Add<IReadOnlyList<long>>(EEventName.RemoveEntityFromBindGroup, OnEntityRemovedFromBindGroup);
	}

	public override void Cleanup()
	{
		EventSystem.Instance.Remove<IReadOnlyList<long>>(EEventName.RemoveEntityFromBindGroup, OnEntityRemovedFromBindGroup);
		base.Cleanup();
	}

	private void CleanWhitelist(long creatureDataId)
	{
		if (WhiteListForBindGroups.Remove(creatureDataId))
		{
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("creatureDataId", creatureDataId);
				buffer[1] = ("whiteList", WhiteListForBindGroups);
				instance.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:清除实体组白名单", (ReadOnlySpan<(string, object)>)buffer);
			}
			EventSystem.Instance.Emit(EEventName.FilterCriteriaChanged, (object)this);
		}
	}

	private void OnEntityRemovedFromBindGroup(IReadOnlyList<long> creatureDataIds)
	{
		foreach (long creatureDataId in creatureDataIds)
		{
			CleanWhitelist(creatureDataId);
		}
	}
}
