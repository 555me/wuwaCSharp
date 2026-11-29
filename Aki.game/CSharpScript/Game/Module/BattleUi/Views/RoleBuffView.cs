using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RoleBuffView : BattleVisibleChildView
{
	private enum EChildComponentType
	{
		EnvironmentHorizontalItem,
		BuffHorizontalItem
	}

	private int? EntityId;

	private readonly Dictionary<int, EnvironmentItem> EnvironmentItemMap = new Dictionary<int, EnvironmentItem>();

	private readonly BuffItemContainer BuffItemContainer = new BuffItemContainer();

	private BuffItem? ExceedTipItem;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitChildType(EBattleUiChild.Ignore);
		InitExceedTipItem();
		int value = ConfigCommonParamById.GetIntConfig("RoleBuffItemCount").Value;
		BuffItemContainer.Init(GetItem(1), value, isSmallContainer: false, isPlayer: true, isRoleBuff: false, ExceedTipItem.GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		Refresh(null);
		ClearAllEnvironmentItem();
		DestroyExceedTipItem();
	}

	private void InitExceedTipItem()
	{
		ExceedTipItem = new BuffItem((USceneComponent)(object)GetItem(1));
		ExceedTipItem.ActivateExceedTip();
	}

	private void DestroyExceedTipItem()
	{
		if (ExceedTipItem != null)
		{
			ExceedTipItem.DestroyCompatible();
			ExceedTipItem = null;
		}
	}

	public void Refresh(BattleUiRoleData? roleData)
	{
		if (roleData == null)
		{
			EntityId = null;
			BuffItemContainer.ClearAll();
		}
		else
		{
			EntityId = roleData.EntityHandle?.Id;
			BuffItemContainer.RefreshBuff(roleData.EntityHandle);
		}
	}

	public int? GetEntityId()
	{
		return EntityId;
	}

	public void Tick(float delta)
	{
		BuffItemContainer.Tick(delta);
		UpdateEnvironmentProperty();
	}

	public void AddBuff(GameplayCue buffCueConfig, int handleId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		BuffItemContainer.AddBuffByCue(buffCueConfig, handleId, playAnim: true);
	}

	public void RemoveBuff(GameplayCue buffCueConfig, int handleId)
	{
		BuffItemContainer.RemoveBuffByCue(in buffCueConfig, handleId, playAnim: true);
	}

	private void UpdateEnvironmentProperty()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		foreach (int environmentProperty in BattleUiModel.Instance.FormationData.EnvironmentPropertyList)
		{
			float value = FormationAttributeModel.Instance.GetValue((EFormationAttributeId)environmentProperty);
			if (value > num)
			{
				num = value;
			}
			EnvironmentItem valueOrDefault = EnvironmentItemMap.GetValueOrDefault(environmentProperty);
			if (valueOrDefault == null)
			{
				if (!(value <= 0f))
				{
					UUIItem item = GetItem(0);
					AActor environmentItem = BattleUiControl.Instance.Pool.GetEnvironmentItem((USceneComponent)(object)item);
					valueOrDefault = new EnvironmentItem();
					valueOrDefault.InitPropertyId(environmentProperty);
					float max = FormationAttributeModel.Instance.GetMax((EFormationAttributeId)environmentProperty);
					valueOrDefault.SetPercent(value, max);
					UniTaskExtensions.Forget(valueOrDefault.CreateThenShowByActorAsync(environmentItem));
					EnvironmentItemMap[environmentProperty] = valueOrDefault;
				}
			}
			else
			{
				float max2 = FormationAttributeModel.Instance.GetMax((EFormationAttributeId)environmentProperty);
				valueOrDefault.SetPercent(value, max2);
			}
		}
	}

	private void ClearAllEnvironmentItem()
	{
		foreach (EnvironmentItem value in EnvironmentItemMap.Values)
		{
			BattleUiControl.Instance.Pool.RecycleEnvironmentItem(value.GetRootActor());
			value.Destroy();
		}
		EnvironmentItemMap.Clear();
	}
}
