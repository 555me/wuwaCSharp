using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb.DamageStatistics;

public class PhantomArenaBattleDamageStatisticsPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int DamageRankToggle = 0;

		public const int InjuryRankToggle = 1;

		public const int ContentRootItem = 2;

		public const int ContentItem = 3;

		public const int TemplateItem = 4;

		public const int SwitchContentToggle = 5;

		public const int SwitchShowToggle = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDamageStatisticsItem_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDamageStatisticsPanel _003C_003E4__this;

		public int index;

		public long entityId;

		private PhantomArenaBattleDamageStatisticsItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDamageStatisticsPanel phantomArenaBattleDamageStatisticsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)phantomArenaBattleDamageStatisticsPanel.CreateItemActor()).GetOwner();
					_003Citem_003E5__2 = new PhantomArenaBattleDamageStatisticsItem();
					_003Citem_003E5__2.GetAllCount = phantomArenaBattleDamageStatisticsPanel.GetAllCount;
					_003Citem_003E5__2.GetCount = phantomArenaBattleDamageStatisticsPanel.GetCount;
					_003Citem_003E5__2.NotifyValueChange = phantomArenaBattleDamageStatisticsPanel.NotifyValueChange;
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDamageStatisticsItem_003Ed__34>(ref val2, ref this);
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
				float offsetY = phantomArenaBattleDamageStatisticsPanel.DefaultOffsetY - (float)index * (phantomArenaBattleDamageStatisticsPanel.GridItemHeight + 12f);
				_003Citem_003E5__2.Init(entityId, phantomArenaBattleDamageStatisticsPanel.LerpCurve, offsetY);
				phantomArenaBattleDamageStatisticsPanel.LayoutItemMap[entityId] = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CInitLayout_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDamageStatisticsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDamageStatisticsPanel phantomArenaBattleDamageStatisticsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDamageStatisticsPanel.InitGridItemHeight();
					phantomArenaBattleDamageStatisticsPanel.AllDamage = 0;
					phantomArenaBattleDamageStatisticsPanel.AllInjury = 0;
					phantomArenaBattleDamageStatisticsPanel.DamageDataMap.Clear();
					Dictionary<long, IDamageData> dictionary = new Dictionary<long, IDamageData>();
					Dictionary<long, IDamageData> dictionary2 = new Dictionary<long, IDamageData>();
					phantomArenaBattleDamageStatisticsPanel.DamageDataMap[EDamageStatisticsRankType.Damage] = dictionary;
					phantomArenaBattleDamageStatisticsPanel.DamageDataMap[EDamageStatisticsRankType.Injury] = dictionary2;
					List<long> list = new List<long>();
					list.AddRange(PhantomArenaBattleModel.Instance.BattleData.GetPlayerEntityIdList());
					list.AddRange(PhantomArenaBattleModel.Instance.BattleData.GetNpcEntityIdList());
					List<UniTask> list2 = new List<UniTask>();
					phantomArenaBattleDamageStatisticsPanel.DefaultOffsetY = phantomArenaBattleDamageStatisticsPanel.GetItem(4).GetAnchorOffsetY();
					for (int i = 0; i < list.Count; i++)
					{
						long num2 = list[i];
						DamageData value = new DamageData
						{
							EntityId = num2,
							Damage = 0
						};
						dictionary[num2] = value;
						DamageData value2 = new DamageData
						{
							EntityId = num2,
							Damage = 0
						};
						dictionary2[num2] = value2;
						list2.Add(phantomArenaBattleDamageStatisticsPanel.CreateDamageStatisticsItem(num2, i));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLayout_003Ed__30>(ref val2, ref this);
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
	private struct _003CInitMoveCurve_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDamageStatisticsPanel _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDamageStatisticsPanel phantomArenaBattleDamageStatisticsPanel = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("RacingBetsRankChangeCurve"), (EResourceLoadPriority)102).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitMoveCurve_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaBattleDamageStatisticsPanel.LerpCurve = result;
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDamageStatisticsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDamageStatisticsPanel phantomArenaBattleDamageStatisticsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaBattleDamageStatisticsPanel.InitMoveCurve(),
						phantomArenaBattleDamageStatisticsPanel.InitLayout()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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

	private const int LIMIT_MIN_NUM = 3;

	private const float LIMIT_DAMAGE_RATE = 0.01f;

	private const int ITEM_HEIGHT_INTERVAL = 12;

	private const float TWEEN_DURATION = 0.3f;

	protected EDamageStatisticsRankType SelectRankType;

	protected UiSequencePlayer Sequence;

	protected Dictionary<long, PhantomArenaBattleDamageStatisticsItem> LayoutItemMap = new Dictionary<long, PhantomArenaBattleDamageStatisticsItem>();

	protected float GridItemHeight;

	protected float OriginalHeight;

	protected int AllDamage;

	protected int AllInjury;

	protected Dictionary<EDamageStatisticsRankType, Dictionary<long, IDamageData>> DamageDataMap = new Dictionary<EDamageStatisticsRankType, Dictionary<long, IDamageData>>();

	protected bool IsNotifyValueChange;

	protected UCurveFloat LerpCurve;

	protected float DefaultOffsetY;

	protected LguiIntTween HeightTween;

	protected UUIItem ContentItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnClickDamageRank)),
			(1, new Action<EToggleState>(OnClickInjuryRank)),
			(5, new Action<EToggleState>(OnClickSwitchContent)),
			(6, new Action<EToggleState>(OnClickSwitchShow))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTween();
		InitSequence();
		InitToggle();
		InitContentHeight();
		HideTemplateItem();
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
		HeightTween.Destroy();
	}

	public void Tick(float deltaTime)
	{
		HandleNotifyValueChange();
	}

	private void InitTween()
	{
		HeightTween = new LguiIntTween();
		HeightTween.BindUpdateTween(UpdateLayoutHeight);
	}

	private void InitSequence()
	{
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(OnEndSequenceEvent);
	}

	private void InitToggle()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		UUIExtendToggle extendToggle2 = GetExtendToggle(1);
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanDamageExecuteChange);
		extendToggle2.CanExecuteChange.Bind((Func<bool>)CanInjuryExecuteChange);
		List<long> allEntityIdList = PhantomArenaBattleModel.Instance.BattleData.GetAllEntityIdList();
		((ULGUIBehaviour)GetExtendToggle(5)).RootUIComp.Get().SetUIActive(allEntityIdList.Count > 3);
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}

	private void InitContentHeight()
	{
		ContentItem = GetItem(3);
		OriginalHeight = ContentItem.Height;
		ContentItem.SetHeight(OriginalHeight + (GridItemHeight + 12f) * 2f);
	}

	private void HideTemplateItem()
	{
		GetItem(4).SetUIActive(false);
	}

	[AsyncStateMachine(typeof(_003CInitMoveCurve_003Ed__28))]
	private UniTask InitMoveCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMoveCurve_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMoveCurve_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem CreateItemActor()
	{
		UUIItem item = GetItem(4);
		return LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)GetItem(3));
	}

	[AsyncStateMachine(typeof(_003CInitLayout_003Ed__30))]
	private UniTask InitLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLayout_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLayout_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitGridItemHeight()
	{
		GridItemHeight = GetItem(4).Height;
	}

	private void HandleNotifyValueChange()
	{
		if (IsNotifyValueChange)
		{
			IsNotifyValueChange = false;
			RefreshContent();
		}
	}

	private void RefreshContent()
	{
		List<IDamageData> list = new List<IDamageData>(DamageDataMap[SelectRankType].Values);
		list.Sort((IDamageData a, IDamageData b) => b.Damage - a.Damage);
		for (int num = 0; num < list.Count; num++)
		{
			IDamageData damageData = list[num];
			PhantomArenaBattleDamageStatisticsItem phantomArenaBattleDamageStatisticsItem = LayoutItemMap[damageData.EntityId];
			float offsetY = DefaultOffsetY - (float)num * (GridItemHeight + 12f);
			phantomArenaBattleDamageStatisticsItem.RefreshOffsetY(offsetY);
			phantomArenaBattleDamageStatisticsItem.RefreshCount();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateDamageStatisticsItem_003Ed__34))]
	private UniTask CreateDamageStatisticsItem(long entityId, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDamageStatisticsItem_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entityId = entityId;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDamageStatisticsItem_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnEndSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			GetItem(2).SetUIActive(false);
		}
	}

	private bool CanDamageExecuteChange()
	{
		if (SelectRankType == EDamageStatisticsRankType.Damage)
		{
			return false;
		}
		return true;
	}

	private bool CanInjuryExecuteChange()
	{
		if (SelectRankType == EDamageStatisticsRankType.Injury)
		{
			return false;
		}
		return true;
	}

	private void OnClickDamageRank(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectRankType = EDamageStatisticsRankType.Damage;
			GetExtendToggle(1).SetToggleStateForce((EToggleState)0, false, false, false);
			RefreshContent();
		}
	}

	private void OnClickInjuryRank(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectRankType = EDamageStatisticsRankType.Injury;
			GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
			RefreshContent();
		}
	}

	private void OnClickSwitchContent(EToggleState state)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		float height = GetItem(3).Height;
		float num = 0f;
		num = (((int)state != 1) ? (OriginalHeight + (GridItemHeight + 12f) * 2f) : (OriginalHeight + (GridItemHeight + 12f) * (float)(LayoutItemMap.Count - 1)));
		HeightTween.PlayTween((int)height, (int)num, 0.3f, LerpCurve);
	}

	private void OnClickSwitchShow(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			Sequence.StopSequenceByKey("Close", needEvent: false, toLastFrame: true);
			GetItem(2).SetUIActive(true);
			Sequence.PlaySequence("Start");
		}
		else
		{
			Sequence.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
			Sequence.PlaySequence("Close");
		}
	}

	private void NotifyValueChange(long entityId, int damageValue, int hpValue, EDamageStatisticsRankType rankType)
	{
		switch (rankType)
		{
		case EDamageStatisticsRankType.Injury:
			AllInjury += damageValue;
			DamageDataMap[EDamageStatisticsRankType.Injury][entityId].Damage += damageValue;
			break;
		case EDamageStatisticsRankType.Damage:
			AllDamage += damageValue;
			DamageDataMap[EDamageStatisticsRankType.Damage][entityId].Damage += damageValue;
			break;
		}
		if (rankType == SelectRankType && !((float)damageValue / (float)hpValue <= 0.01f))
		{
			IsNotifyValueChange = true;
		}
	}

	private int GetAllCount()
	{
		if (SelectRankType == EDamageStatisticsRankType.Damage)
		{
			return AllDamage;
		}
		return AllInjury;
	}

	private int GetCount(long entityId)
	{
		if (SelectRankType == EDamageStatisticsRankType.Damage)
		{
			return DamageDataMap[EDamageStatisticsRankType.Damage][entityId].Damage;
		}
		return DamageDataMap[EDamageStatisticsRankType.Injury][entityId].Damage;
	}

	private void UpdateLayoutHeight(int value)
	{
		ContentItem.SetHeight((float)value);
	}
}
