using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetAnimVariant : LevelEventBase
{
	private WaitEntityTask? PendingEntityTask;

	public LevelEventSetAnimVariant(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		List<IOverrideAbpAnimSchemeConfig> overrideConfigs = ((OverrideAbpAnimScheme)inParams).OverrideConfigs;
		if (overrideConfigs == null || overrideConfigs.Count == 0)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)43, "[SeqVariant] 动画方案配置列表为空。", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		List<int> entityIds = new List<int>(overrideConfigs.Count);
		foreach (IOverrideAbpAnimSchemeConfig item in overrideConfigs)
		{
			entityIds.Add(item.EntityId);
		}
		bool completed = false;
		WaitEntityTask task = null;
		task = WaitEntityTask.CreateWithPbDataId("LevelEventSetAnimVariant", entityIds, (bool? result) =>
		{
			completed = true;
			if (task == null || PendingEntityTask == task)
			{
				PendingEntityTask = null;
				if (result != true)
				{
					Log.Instance.Error((ELogModule)122, (ELogAuthor)43, "[SeqVariant] 等待目标实体创建失败，实体加载超时或已被移除。", new ReadOnlySpan<(string, object)>(("PbDataIds", (object)entityIds)));
					FinishExecute(value: false);
				}
				else
				{
					ApplyAnimVariants(overrideConfigs);
				}
			}
		}, 30000 * entityIds.Count);
		if (!completed)
		{
			PendingEntityTask = task;
		}
	}

	private void ApplyAnimVariants(List<IOverrideAbpAnimSchemeConfig> overrideConfigs)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		bool value = true;
		foreach (IOverrideAbpAnimSchemeConfig overrideConfig in overrideConfigs)
		{
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(overrideConfig.EntityId);
			object obj;
			if (entityByPbDataId == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				obj = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseAnimationComponent>()?.MainAnimInstance);
			}
			UAnimInstance val = (UAnimInstance)obj;
			int num = (int)overrideConfig.AnimScheme;
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", overrideConfig.EntityId);
				buffer[1] = ("VariantIndex", num);
				instance.Error((ELogModule)122, (ELogAuthor)43, "[SeqVariant] 未找到目标实体的有效主 AnimInstance。", (ReadOnlySpan<(string, object)>)buffer);
				value = false;
			}
			else
			{
				val.SetAnimAssetVariantIndex(num, 0f);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", overrideConfig.EntityId);
				buffer2[1] = ("VariantIndex", num);
				instance2.Info((ELogModule)122, (ELogAuthor)43, "[SeqVariant] 已请求切换实体动画方案。", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		FinishExecute(value);
	}

	public override void Release()
	{
		WaitEntityTask? pendingEntityTask = PendingEntityTask;
		PendingEntityTask = null;
		pendingEntityTask?.Cancel();
		base.Release();
	}
}
