using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterDefenseItem : UiPanelBase
{
	private enum EState
	{
		None,
		PlayAnim,
		EndAnim
	}

	private enum EChildType
	{
		ParentNode,
		OneIconNode,
		TowIconNode
	}

	private enum EIconType
	{
		One,
		Two,
		Max
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MonsterDefenseItem _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MonsterDefenseItem monsterDefenseItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = monsterDefenseItem.CreateByResourceIdAsync("UiItem_BuffDefenseList", parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowIconAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MonsterDefenseItemIconPool iconPool;

		public MonsterExplicitAttrData attrData;

		public int pathIndex;

		public int depthIndex;

		private Awaiter<MonsterDefenseItemIconBase?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<MonsterDefenseItemIconBase> val;
				if (num != 0)
				{
					val = iconPool.SpawnAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MonsterDefenseItemIconBase>, _003CShowIconAsync_003Ed__35>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult()?.Refresh(attrData, pathIndex, depthIndex);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public int EntityId;

	private BaseAttributeComponent? AttributeComponent;

	private Nullable BaseAttrs;

	private EState State;

	private bool TargetVisible;

	private TimerHandle? AnimTimer;

	private TimerHandle? HideTimer;

	private int ShowIconCount;

	private Action<bool>? VisibleChangedCallback;

	private bool HasAcquireShow;

	private readonly MonsterDefenseItemIconPool[] IconPoolList = new MonsterDefenseItemIconPool[2]
	{
		new MonsterDefenseItemIconPool(() => new MonsterDefenseItemOneIcon()),
		new MonsterDefenseItemIconPool(() => new MonsterDefenseItemTwoIcon())
	};

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__14))]
	public UniTask InitializeAsync(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		IconPoolList[0].Init(GetItem(1));
		IconPoolList[1].Init(GetItem(2));
	}

	public void SetVisibleChangedCallback(Action<bool>? callback)
	{
		VisibleChangedCallback = callback;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveHideTimer();
		RemoveAnimTimer();
		ReleaseShow();
		VisibleChangedCallback = null;
		MonsterDefenseItemIconPool[] iconPoolList = IconPoolList;
		for (int i = 0; i < iconPoolList.Length; i++)
		{
			iconPoolList[i].Destroy();
		}
	}

	public void Refresh(Entity? entity)
	{
		int num = ((ObjectBase)(entity?)).Id ?? 0;
		if (num != EntityId)
		{
			EntityId = num;
			AttributeComponent = ((entity != null) ? entity.CheckGetComponent<BaseAttributeComponent>() : null);
			int propertyId = GetPropertyId(entity);
			if (propertyId != 0)
			{
				BaseAttrs = ConfigBasePropertyById.GetConfig(propertyId, true);
			}
			else
			{
				BaseAttrs = null;
			}
		}
		if (entity == null || AttributeComponent == null || !CheckCanShow(entity))
		{
			State = EState.None;
			RemoveHideTimer();
			RemoveAnimTimer();
			ReleaseShow();
			RefreshVisible();
			return;
		}
		if (State != EState.PlayAnim)
		{
			if (!TryAcquireShow())
			{
				return;
			}
			State = EState.PlayAnim;
			RefreshIcon();
			AddAnimTimer();
		}
		RefreshVisible();
	}

	private bool CheckCanShow(Entity entity)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		if (CampUtils.GetCampRelationship(component.GetEntityCamp(), ECamp.Player) != ERelation.Enemy)
		{
			return false;
		}
		return true;
	}

	private bool TryAcquireShow()
	{
		if (HasAcquireShow)
		{
			return true;
		}
		if (!BattleUiModel.Instance.MonsterExplicitAttrData.TryAcquireShow())
		{
			return false;
		}
		HasAcquireShow = true;
		return true;
	}

	private void ReleaseShow()
	{
		if (HasAcquireShow)
		{
			HasAcquireShow = false;
			BattleUiModel.Instance.MonsterExplicitAttrData.ReleaseShow();
		}
	}

	private void RefreshVisible()
	{
		bool flag = State == EState.PlayAnim && ShowIconCount > 0;
		if (flag != TargetVisible)
		{
			TargetVisible = flag;
			if (flag)
			{
				Show();
			}
			else
			{
				Hide();
			}
			VisibleChangedCallback?.Invoke(flag);
		}
	}

	private void AddAnimTimer()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		RemoveHideTimer();
		RemoveAnimTimer();
		HideTimer = TimerSystem.Instance.Delay((TTimerAction)OnHide, 2000f, (Stat)null, (string)null, true, 1f);
		AnimTimer = TimerSystem.Instance.Delay((TTimerAction)OnAnimEnd, 2200f, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveHideTimer()
	{
		if (HideTimer != null)
		{
			TimerSystem.Instance.Remove(HideTimer);
			HideTimer = null;
		}
	}

	private void RemoveAnimTimer()
	{
		if (AnimTimer != null)
		{
			TimerSystem.Instance.Remove(AnimTimer);
			AnimTimer = null;
		}
	}

	private void OnHide(float delta)
	{
		HideTimer = null;
		PlayAllIconHideAnim();
	}

	private void OnAnimEnd(float delta)
	{
		AnimTimer = null;
		State = EState.EndAnim;
		ReleaseShow();
		RefreshVisible();
	}

	private void PlayAllIconHideAnim()
	{
		MonsterDefenseItemIconPool[] iconPoolList = IconPoolList;
		for (int i = 0; i < iconPoolList.Length; i++)
		{
			iconPoolList[i].PreHideAllIcon();
		}
	}

	private void RefreshIcon()
	{
		ShowIconCount = 0;
		MonsterDefenseItemIconPool[] iconPoolList = IconPoolList;
		for (int i = 0; i < iconPoolList.Length; i++)
		{
			iconPoolList[i].RecycleAll();
		}
		if (AttributeComponent == null)
		{
			return;
		}
		BattleUiMonsterExplicitAttrData monsterExplicitAttrData = BattleUiModel.Instance.MonsterExplicitAttrData;
		List<MonsterExplicitAttrRuleData> ruleDataList = monsterExplicitAttrData.RuleDataList;
		int num = 0;
		foreach (MonsterExplicitAttrRuleData item in ruleDataList)
		{
			if (item.RuleType == EMonsterExplicitAttrRuleType.Default)
			{
				int id = item.AttrDataIdList[0];
				MonsterExplicitAttrData attrData = monsterExplicitAttrData.GetAttrData(id);
				if (attrData != null)
				{
					int baseAttributeById = GetBaseAttributeById((EAttributeType)attrData.AttrId);
					int rangeIndex = GetRangeIndex(attrData, baseAttributeById);
					if (rangeIndex >= 0)
					{
						ShowIcon(attrData, rangeIndex, num);
						num++;
					}
				}
			}
			else
			{
				if (item.RuleType != EMonsterExplicitAttrRuleType.MaxAttrValue)
				{
					continue;
				}
				List<(MonsterExplicitAttrData, float, int)> list = new List<(MonsterExplicitAttrData, float, int)>();
				float num2 = float.NegativeInfinity;
				foreach (int attrDataId in item.AttrDataIdList)
				{
					MonsterExplicitAttrData attrData2 = monsterExplicitAttrData.GetAttrData(attrDataId);
					if (attrData2 == null)
					{
						continue;
					}
					float baseValue = AttributeComponent.GetBaseValue((EAttributeType)attrData2.AttrId);
					int rangeIndex2 = GetRangeIndex(attrData2, baseValue);
					if (rangeIndex2 >= 0)
					{
						list.Add((attrData2, baseValue, rangeIndex2));
						if (baseValue > num2)
						{
							num2 = baseValue;
						}
					}
				}
				if (list.Count == 0)
				{
					continue;
				}
				foreach (var item2 in list)
				{
					if (item2.Item2 == num2)
					{
						ShowIcon(item2.Item1, item2.Item3, num);
						num++;
					}
				}
			}
		}
	}

	private int GetPropertyId(Entity? entity)
	{
		AttributeComponent val = ((entity != null) ? entity.GetComponent<CreatureDataComponent>() : null)?.GetAttributeComponent();
		if (val == null)
		{
			return 0;
		}
		return val.PropertyId;
	}

	public int GetBaseAttributeById(EAttributeType attributeId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (!BaseAttrs.HasValue)
		{
			return 0;
		}
		BaseProperty value;
		if ((int)attributeId != 10)
		{
			switch (attributeId - 29)
			{
			case 0:
				value = BaseAttrs.Value;
				return value.DamageResistanceElement1;
			case 1:
				value = BaseAttrs.Value;
				return value.DamageResistanceElement2;
			case 2:
				value = BaseAttrs.Value;
				return value.DamageResistanceElement3;
			case 3:
				value = BaseAttrs.Value;
				return value.DamageResistanceElement4;
			case 4:
				value = BaseAttrs.Value;
				return value.DamageResistanceElement5;
			case 5:
				value = BaseAttrs.Value;
				return value.DamageResistanceElement6;
			default:
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "属性外显暂不支持读取该属性，请找程序添加", new ReadOnlySpan<(string, object)>(("attributeId", (object)attributeId)));
				return 0;
			}
		}
		value = BaseAttrs.Value;
		return value.Def;
	}

	private int GetRangeIndex(MonsterExplicitAttrData attrData, float attrValue)
	{
		for (int num = attrData.AttrRangeList.Count - 1; num >= 0; num--)
		{
			(int, int) tuple = attrData.AttrRangeList[num];
			if (attrValue >= (float)tuple.Item1 && attrValue < (float)tuple.Item2)
			{
				return num;
			}
		}
		return -1;
	}

	private void ShowIcon(MonsterExplicitAttrData attrData, int pathIndex, int depthIndex)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		int iconType = attrData.IconType;
		if (iconType < 0 || iconType >= IconPoolList.Length)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("attrDataId", attrData.Id);
			buffer[1] = ("iconType", iconType);
			instance.Error((ELogModule)35, (ELogAuthor)17, "怪物显性属性IconType非法", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			ShowIconCount++;
			UniTaskExtensions.Forget(ShowIconAsync(IconPoolList[iconType], attrData, pathIndex, depthIndex));
		}
	}

	[AsyncStateMachine(typeof(_003CShowIconAsync_003Ed__35))]
	private UniTask ShowIconAsync(MonsterDefenseItemIconPool iconPool, MonsterExplicitAttrData attrData, int pathIndex, int depthIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CShowIconAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.iconPool = iconPool;
		obj.attrData = attrData;
		obj.pathIndex = pathIndex;
		obj.depthIndex = depthIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowIconAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
