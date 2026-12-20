using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;

public class StrengthUnit : HudUnitBase
{
	private enum EChildType
	{
		Item1,
		Item2,
		AniSwitchIn,
		AniSwitchOut
	}

	private const float MaxDeltaTime = 200f;

	private const float MinDeltaOffset = 0.5f;

	private const float MaxPosOffset = 500f;

	private const float ItemOffsetXBase = 157f;

	private const float ItemOffsetXInterval = 105f;

	[StaticVariableRuleIgnore]
	private static readonly int[] NormalIndex = new int[2] { 0, 1 };

	[StaticVariableRuleIgnore]
	private static readonly int[] SwapIndex = new int[2] { 1, 0 };

	private const float FirstPersonOffsetX = 600f;

	public StrengthUnitData Data = new StrengthUnitData();

	private readonly Vector2D ScreenPos = new Vector2D();

	private BattleUiRoleData? RoleData;

	private CharacterActorComponent? ActorComponent;

	private float OffsetX;

	private float OffsetY;

	private float SpeedX;

	private float SpeedY;

	private readonly List<UUIItem> ItemList = new List<UUIItem>();

	private bool IsSwapPlace;

	private readonly EStrengthItemType[] StrengthItemTypeList = new EStrengthItemType[2];

	private bool IsFirstPersonView;

	private bool IsOverShoulderView;

	private readonly float[] OverShoulderViewOffset = new float[2];

	private readonly float[] ScreenOffset = new float[2];

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ItemList.Add(GetItem(0));
		ItemList.Add(GetItem(1));
		InitTweenAnim(2);
		InitTweenAnim(3);
		AddStrengthItem(EStrengthItemType.Default);
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("OverShoulderViewStrengthUnitPos");
		if (floatArrayConfig != null && floatArrayConfig.Count >= 2)
		{
			OverShoulderViewOffset[0] = floatArrayConfig[0];
			OverShoulderViewOffset[1] = floatArrayConfig[1];
		}
	}

	protected override void OnBeforeDestroy()
	{
		RoleData = null;
		ActorComponent = null;
		foreach (StrengthItemInfo value in Data.InfoMap.Values)
		{
			if (value.StrengthItem != null)
			{
				AddChild(value.StrengthItem);
			}
		}
		base.OnBeforeDestroy();
	}

	public void RefreshRoleData(BattleUiRoleData? roleData)
	{
		if (RoleData == roleData)
		{
			return;
		}
		RoleData = roleData;
		if (roleData == null)
		{
			ActorComponent = null;
			return;
		}
		ActorComponent = ((Entity)roleData.EntityHandle.Entity).GetComponent<CharacterActorComponent>();
		foreach (StrengthItemInfo value in Data.InfoMap.Values)
		{
			value.StrengthItem?.RefreshRoleData(roleData);
		}
	}

	public void AddStrengthItem(EStrengthItemType strengthItemType)
	{
		if (Data.EnableStrengthItem(strengthItemType) != null)
		{
			RefreshStrengthItem();
		}
	}

	public void RemoveStrengthItem(EStrengthItemType strengthItemType)
	{
		if (Data.DisableStrengthItem(strengthItemType) != null)
		{
			RefreshStrengthItem();
		}
	}

	private void RefreshStrengthItem()
	{
		StrengthItemInfo strengthItemInfo = null;
		foreach (StrengthItemInfo value2 in Data.InfoMap.Values)
		{
			if (value2.Enable)
			{
				if (strengthItemInfo == null)
				{
					strengthItemInfo = value2;
				}
				else if (value2.Config.Priority > strengthItemInfo.Config.Priority)
				{
					strengthItemInfo = value2;
				}
			}
		}
		if (strengthItemInfo == null)
		{
			Log.Instance.Error((ELogModule)173, (ELogAuthor)17, "人物耐力条必须存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = strengthItemInfo.Config.Group;
		EStrengthItemType eStrengthItemType = StrengthItemTypeList[num - 1];
		if (eStrengthItemType != strengthItemInfo.ItemType)
		{
			StrengthItemTypeList[num - 1] = strengthItemInfo.ItemType;
			if (Data.InfoMap.TryGetValue(eStrengthItemType, out StrengthItemInfo value) && value.StrengthItem != null)
			{
				if (value.Config.DestroyWhenLowPriority)
				{
					value.StrengthItem.Destroy();
					value.StrengthItem = null;
				}
				else
				{
					value.StrengthItem.SetEnableByHighPriority(b: false);
				}
			}
			StrengthItemInfo strengthItemInfo2 = strengthItemInfo;
			if (strengthItemInfo2.StrengthItem != null)
			{
				strengthItemInfo2.StrengthItem.SetEnableByHighPriority(b: true);
			}
			else
			{
				UUIItem parentItem = ItemList[strengthItemInfo2.Config.Group - 1];
				(strengthItemInfo2.StrengthItem = (StrengthItemBase)Activator.CreateInstance(strengthItemInfo2.Config.ItemClass)).Init(parentItem, RoleData, OnItemUiVisibleChanged);
			}
		}
		SwapPlace(num != 1);
	}

	public void SwapPlace(bool value)
	{
		if (IsSwapPlace != value)
		{
			IsSwapPlace = value;
			RefreshItemPlace();
		}
	}

	private void OnItemUiVisibleChanged(bool uiVisible)
	{
		RefreshItemPlace();
	}

	private void RefreshItemPlace()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		EStrengthItemType[] strengthItemTypeList = StrengthItemTypeList;
		foreach (EStrengthItemType key in strengthItemTypeList)
		{
			StrengthItemBase? obj = (Data.InfoMap.TryGetValue(key, out StrengthItemInfo value) ? value.StrengthItem : null);
			if (obj == null || !obj.GetUiVisible())
			{
				flag = false;
			}
		}
		if (flag)
		{
			if (IsSwapPlace)
			{
				StopTweenAnim(2);
				PlayTweenAnim(3);
			}
			else
			{
				StopTweenAnim(3);
				PlayTweenAnim(2);
			}
			return;
		}
		int[] array = (IsSwapPlace ? SwapIndex : NormalIndex);
		int num = 0;
		bool flag2 = true;
		int[] array2 = array;
		foreach (int num2 in array2)
		{
			UUIItem val = ItemList[num2];
			EStrengthItemType key2 = StrengthItemTypeList[num2];
			StrengthItemBase? obj2 = (Data.InfoMap.TryGetValue(key2, out StrengthItemInfo value2) ? value2.StrengthItem : null);
			if (obj2 != null && obj2.GetUiVisible())
			{
				val.SetAnchorOffsetX(157f + 105f * (float)num);
				val.SetAlpha(flag2 ? 1f : 0.3f);
				val.SetUIItemScale(Vector.OneVector);
				num++;
			}
			flag2 = false;
		}
	}

	public void SetFirstPersonState(bool b)
	{
		IsFirstPersonView = b;
	}

	public void SetOverShoulderState(bool value)
	{
		IsOverShoulderView = value;
	}

	public void SetScreenOffset(float x, float y)
	{
		ScreenOffset[0] = x;
		ScreenOffset[1] = y;
	}

	public void SetScreenOffsetGM(float x, float y)
	{
	}

	public void ResetScreenOffsetGM()
	{
	}

	public override void Tick(float delta)
	{
		RefreshTargetPosition(delta);
		EStrengthItemType[] strengthItemTypeList = StrengthItemTypeList;
		foreach (EStrengthItemType key in strengthItemTypeList)
		{
			StrengthItemBase strengthItemBase = (Data.InfoMap.TryGetValue(key, out StrengthItemInfo value) ? value.StrengthItem : null);
			if (strengthItemBase != null && strengthItemBase.GetUiVisible())
			{
				strengthItemBase.Tick(delta);
			}
		}
	}

	private void RefreshTargetPosition(float delta)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (!GetActive())
		{
			return;
		}
		if (IsOverShoulderView)
		{
			if (!OffsetX.Equals(OverShoulderViewOffset[0]) || !OffsetY.Equals(OverShoulderViewOffset[1]))
			{
				OffsetX = OverShoulderViewOffset[0];
				OffsetY = OverShoulderViewOffset[1];
				SetAnchorOffset(OffsetX, OffsetY);
			}
		}
		else if (IsFirstPersonView)
		{
			if (!OffsetX.Equals(600f) || OffsetY != 0f)
			{
				OffsetX = 600f;
				OffsetY = 0f;
				SetAnchorOffset(OffsetX, OffsetY);
			}
		}
		else
		{
			if (ActorComponent == null)
			{
				return;
			}
			TsBaseCharacter actor = ActorComponent.Actor;
			if (actor == null || !((UnrealObject)actor).IsValid())
			{
				return;
			}
			FVectorDouble actorLocation = ActorComponent.ActorLocation;
			if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(actorLocation, ScreenPos))
			{
				return;
			}
			float num = (float)ScreenPos.X + ScreenOffset[0];
			float num2 = (float)ScreenPos.Y + ScreenOffset[1];
			if (Math.Abs(num - OffsetX) > 500f || Math.Abs(num2 - OffsetY) > 500f)
			{
				OffsetX = num;
				OffsetY = num2;
				SetAnchorOffset(OffsetX, OffsetY);
				return;
			}
			SpeedX = GetSpeed(delta, num, OffsetX, SpeedX);
			SpeedY = GetSpeed(delta, num2, OffsetY, SpeedY);
			float num3 = SpeedX * delta;
			float num4 = SpeedY * delta;
			if (!(num3 < 0.5f) || !(num3 > -0.5f) || !(num4 < 0.5f) || !(num4 > -0.5f))
			{
				OffsetX += num3;
				OffsetY += num4;
				SetAnchorOffset(OffsetX, OffsetY);
			}
		}
	}

	private float GetSpeed(float delta, float target, float cur, float lastSpeed)
	{
		float num = target - cur;
		bool flag = false;
		if (num < 0f)
		{
			num = 0f - num;
			flag = true;
		}
		if (num < 1f)
		{
			return 0f;
		}
		float num2 = ((delta >= 200f) ? (num / delta) : (num / 200f));
		if (flag)
		{
			num2 = 0f - num2;
		}
		return (float)MathUtils.Instance.Lerp((double)lastSpeed, (double)num2, 0.5);
	}

	public StrengthUnit()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
	}
}
