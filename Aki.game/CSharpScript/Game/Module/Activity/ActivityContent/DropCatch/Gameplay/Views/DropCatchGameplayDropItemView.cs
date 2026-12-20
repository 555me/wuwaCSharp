using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayDropItemView : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUINiagara)),
			(2, typeof(UUINiagara)),
			(3, typeof(UUINiagara)),
			(4, typeof(UUINiagara))
		};
	}

	protected override void OnBeforeShow()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)OpenParam;
		Nullable dropCatchDropItemById = DropCatchConfig.Instance.GetDropCatchDropItemById(num);
		if (!dropCatchDropItemById.HasValue)
		{
			Log.Instance.Error((ELogModule)327, (ELogAuthor)88, "找不到掉落物配置", new ReadOnlySpan<(string, object)>(("itemId", (object)num)));
			return;
		}
		DropCatchDropItem value = dropCatchDropItemById.Value;
		if (!StringUtils.IsEmpty(value.Icon))
		{
			value = dropCatchDropItemById.Value;
			TrySetSpriteByPath(value.Icon, GetSprite(0), setSize: true);
		}
		value = dropCatchDropItemById.Value;
		RefreshTail((EDropCatchDropItemNiagaraType)value.NiagaraType);
	}

	private void RefreshTail(EDropCatchDropItemNiagaraType type)
	{
		((UUIItem)GetUiNiagara(1)).SetUIActive(type == EDropCatchDropItemNiagaraType.Nor);
		((UUIItem)GetUiNiagara(2)).SetUIActive(type == EDropCatchDropItemNiagaraType.Mid);
		((UUIItem)GetUiNiagara(3)).SetUIActive(type == EDropCatchDropItemNiagaraType.High);
		((UUIItem)GetUiNiagara(4)).SetUIActive(type == EDropCatchDropItemNiagaraType.Bad);
	}
}
