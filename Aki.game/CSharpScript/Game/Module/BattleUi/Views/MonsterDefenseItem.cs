using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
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
	private struct _003CInitializeAsync_003Ed__13 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__13>(ref val2, ref this);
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
	private struct _003CShowIconAsync_003Ed__31 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MonsterDefenseItemIconBase>, _003CShowIconAsync_003Ed__31>(ref val, ref this);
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

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__13))]
	public UniTask InitializeAsync(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__13>(ref obj);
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
		}
		if (entity == null || AttributeComponent == null)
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
				float baseValue = AttributeComponent.GetBaseValue((EAttributeType)attrData.AttrId);
				if (baseValue > (float)attrData.LowAttrList[0])
				{
					int rangeIndex = GetRangeIndex(attrData, baseValue);
					ShowIcon(attrData, rangeIndex, num);
					num++;
				}
			}
			else
			{
				if (item.RuleType != EMonsterExplicitAttrRuleType.MaxAttrValue)
				{
					continue;
				}
				List<float> list = new List<float>();
				float num2 = -1f;
				foreach (int attrDataId in item.AttrDataIdList)
				{
					MonsterExplicitAttrData attrData2 = monsterExplicitAttrData.GetAttrData(attrDataId);
					if (attrData2 == null)
					{
						continue;
					}
					float baseValue2 = AttributeComponent.GetBaseValue((EAttributeType)attrData2.AttrId);
					if (baseValue2 > (float)attrData2.LowAttrList[0])
					{
						list.Add(baseValue2);
						if (baseValue2 > num2)
						{
							num2 = baseValue2;
						}
					}
					else
					{
						list.Add(-1f);
					}
				}
				if (num2 <= 0f)
				{
					continue;
				}
				for (int j = 0; j < item.AttrDataIdList.Count; j++)
				{
					if (list[j] == num2)
					{
						int id2 = item.AttrDataIdList[j];
						MonsterExplicitAttrData attrData3 = monsterExplicitAttrData.GetAttrData(id2);
						int rangeIndex2 = GetRangeIndex(attrData3, num2);
						ShowIcon(attrData3, rangeIndex2, num);
						num++;
					}
				}
			}
		}
	}

	private int GetRangeIndex(MonsterExplicitAttrData attrData, float attrValue)
	{
		int result = 0;
		for (int num = attrData.LowAttrList.Count - 1; num >= 0; num--)
		{
			if (attrValue >= (float)attrData.LowAttrList[num])
			{
				result = num;
				break;
			}
		}
		return result;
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

	[AsyncStateMachine(typeof(_003CShowIconAsync_003Ed__31))]
	private UniTask ShowIconAsync(MonsterDefenseItemIconPool iconPool, MonsterExplicitAttrData attrData, int pathIndex, int depthIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CShowIconAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.iconPool = iconPool;
		obj.attrData = attrData;
		obj.pathIndex = pathIndex;
		obj.depthIndex = depthIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowIconAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
