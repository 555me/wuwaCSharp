using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarDaniya : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotA,
		BarA,
		PnlStarA,
		StarA,
		SlotB,
		BarB,
		BarMidB,
		PnlStarB,
		StarB,
		AniToAFull,
		AniToB,
		AniToBFull,
		AniToA,
		PnlWidthA,
		PnlNiaA,
		PnlWidthB,
		PnlNiaB,
		StarBgA1,
		StarBgA2,
		StarBgB1,
		StarBgB2,
		MaxCount
	}

	private enum EState
	{
		StateA,
		StateB
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem1_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarDaniya _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarDaniya specialEnergyBarDaniya = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarDaniya.BarSlotA = new SpecialEnergyBarDaniyaSlot();
					specialEnergyBarDaniya.BarSlotA.InitData(specialEnergyBarDaniya.RoleData, specialEnergyBarDaniya.Config);
					specialEnergyBarDaniya.BarSlotA.StateA = true;
					specialEnergyBarDaniya.BarSlotA.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarDaniya.BarSlotA.InitByActorAsync(((UActorComponent)specialEnergyBarDaniya.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem1_003Ed__20>(ref val2, ref this);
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
	private struct _003CInitBarItem2_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarDaniya _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarDaniya specialEnergyBarDaniya = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarDaniya.BarSlotB = new SpecialEnergyBarDaniyaSlot();
					SpecialEnergyBarInfo specialEnergyBarInfo = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(121102);
					specialEnergyBarDaniya.BarSlotB.InitData(specialEnergyBarDaniya.RoleData, specialEnergyBarInfo);
					specialEnergyBarDaniya.BarSlotB.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarDaniya.BarSlotB.InitByActorAsync(((UActorComponent)specialEnergyBarDaniya.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem2_003Ed__21>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarDaniya _003C_003E4__this;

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
			SpecialEnergyBarDaniya specialEnergyBarDaniya = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						specialEnergyBarDaniya.InitBarItem1(),
						specialEnergyBarDaniya.InitBarItem2()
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

	private const int CONFIG_INFO_B = 121102;

	private const long PCT_STAR_BAR_BUFFID1 = 1211300001L;

	private const long PCT_STAR_BAR_BUFFID2 = 1211300002L;

	private const EAttributeType ENERGY_STAR = (EAttributeType)64;

	private const EAttributeType ENERGY_R2 = (EAttributeType)66;

	private const EAttributeType ENERGY_R2_MAX = (EAttributeType)65;

	private SpecialEnergyBarDaniyaSlot? BarSlotA;

	private SpecialEnergyBarDaniyaSlot? BarSlotB;

	private EState CurState;

	private readonly List<UUIItem> StarItemA = new List<UUIItem>();

	private readonly List<UUIItem> StarItemB = new List<UUIItem>();

	private readonly List<UUIItem> StarBgItems = new List<UUIItem>();

	private UUISprite? BarMidB;

	private UUISprite? CurBarSprite;

	private UUIItem? CurBarTips;

	private float BarTipsWidth = 1f;

	private long CurBuffId;

	private float LastR2Percent;

	private float LastPercentA;

	private bool StarValid;

	private ActiveBuffInternal? StarBuff;

	private bool StarFlag;

	protected override void OnRegisterComponent()
	{
		Dictionary<int, Type> dictionary = new Dictionary<int, Type>
		{
			[1] = typeof(UUISprite),
			[5] = typeof(UUISprite),
			[6] = typeof(UUISprite)
		};
		ComponentRegisterInfos = new List<(int, Type)>(21);
		for (int i = 0; i < 21; i++)
		{
			ComponentRegisterInfos.Add((i, dictionary.GetValueOrDefault(i, typeof(UUIItem))));
		}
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

	[AsyncStateMachine(typeof(_003CInitBarItem1_003Ed__20))]
	protected UniTask InitBarItem1()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem1_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem1_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem2_003Ed__21))]
	protected UniTask InitBarItem2()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem2_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem2_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitStarItems(List<UUIItem> arr, EChildType org, EChildType perent)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem((int)org);
		UUIItem item2 = GetItem((int)perent);
		arr.Add(item);
		for (int i = 2; i <= 5; i++)
		{
			UActorComponent componentByClass = LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			UUIItem item3 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
			arr.Add(item3);
		}
	}

	protected override void OnStart()
	{
		InitStarItems(StarItemA, EChildType.StarA, EChildType.PnlStarA);
		InitStarItems(StarItemB, EChildType.StarB, EChildType.PnlStarB);
		for (int i = 17; i <= 20; i++)
		{
			StarBgItems.Add(GetItem(i));
		}
		for (int j = 9; j <= 12; j++)
		{
			InitTweenAnim(j);
		}
		BarMidB = GetSprite(6);
		RefreshState(isStart: true);
		if (!StarValid || !StarFlag)
		{
			CurBarSprite.SetFillAmount(0f);
			CurBarTips.SetUIActive(false);
		}
		PlayTweenAnim((CurState == EState.StateA) ? 12 : 10);
	}

	protected override void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear(stopAll: true);
		base.ClearAllTweenAnim();
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.形态标识.白形态"], OnStyleChanged);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.形态标识.黑形态"], OnStyleChanged);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.UI标识.能量条一转二"], OnPlayAnim);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.UI标识.能量条二转一"], OnPlayAnim);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.共鸣链.3共"], OnUpdateBuffId);
		UpdateBuffId();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.buff标识.无穷集"], OnStarStateChanged);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.buff标识.容器"], OnStarStateChanged);
		AttributeComponent.AddListener((EAttributeType)64, OnStarChanged);
		AttributeComponent.AddListener((EAttributeType)66, OnR2Changed);
	}

	private void UpdateBuffId()
	{
		long curBuffId = CurBuffId;
		CurBuffId = (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.共鸣链.3共"]) ? 1211300002 : 1211300001);
		if (curBuffId != CurBuffId)
		{
			bool flag = CurBuffId == 1211300002;
			updateBg(StarItemA, flag ? 5 : 3);
			updateBg(StarItemB, flag ? 5 : 3);
			foreach (UUIItem starBgItem in StarBgItems)
			{
				starBgItem.SetUIActive(flag);
			}
			RefreshStarItems(AttributeComponent.GetCurrentValue((EAttributeType)64));
		}
		WorldEntity worldEntity = RoleData?.EntityHandle?.Entity;
		if (worldEntity != null)
		{
			if (curBuffId != 0L)
			{
				AbilityEvent.Instance.Remove(worldEntity, EAbilityEventName.OnBuffAdd, CurBuffId, new Action<long, int>(OnStarBuffAdd));
			}
			AbilityEvent.Instance.Add(worldEntity, EAbilityEventName.OnBuffAdd, CurBuffId, new Action<long, int>(OnStarBuffAdd));
		}
		StarBuff = null;
		RefreshStarState();
		static void updateBg(List<UUIItem> items, int num)
		{
			for (int i = 0; i < items.Count; i++)
			{
				items[i].SetUIActive(i < num);
			}
		}
	}

	private void OnStyleChanged(int tagId, bool tagExist)
	{
		RefreshState();
	}

	private void OnPlayAnim(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			EChildType componentType = ((tagId == GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.UI标识.能量条一转二"]) ? EChildType.AniToB : EChildType.AniToA);
			PlayTweenAnim((int)componentType);
		}
	}

	private void OnStarChanged(EAttributeType attrId, float newValue, float oldValue)
	{
		RefreshStarItems(newValue);
	}

	private void OnUpdateBuffId(int tagId, bool tagExist)
	{
		UpdateBuffId();
	}

	private void OnR2Changed(EAttributeType attrId, float newValue, float oldValue)
	{
		RefreshR2(newValue);
	}

	private void OnStarStateChanged(int tagId, bool tagExist)
	{
		RefreshStarState();
	}

	private void RefreshStarItems(float count)
	{
		List<UUIItem> list = ((CurState == EState.StateA) ? StarItemA : StarItemB);
		for (int i = 0; i < list.Count; i++)
		{
			UUIItem val = list[i];
			if ((float)i < count)
			{
				if (!val.IsUIActiveSelf())
				{
					val.SetUIActive(true);
				}
			}
			else
			{
				val.SetUIActive(false);
			}
		}
	}

	private void RefreshR2(float cur)
	{
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)65);
		float num = cur / currentValue;
		BarMidB.SetFillAmount(num);
		if (num >= 1f && LastR2Percent < 1f)
		{
			PlayTweenAnim(11);
		}
		LastR2Percent = num;
	}

	protected override void OnBarPercentChanged()
	{
		float curPercent = PercentMachine.GetCurPercent();
		if (CurState == EState.StateA)
		{
			if (curPercent >= 1f && LastPercentA < 1f)
			{
				PlayTweenAnim(9);
			}
			BarSlotA.RefreshSlotKeyEnable(curPercent > 0f);
			LastPercentA = curPercent;
		}
		else
		{
			BarSlotB.RefreshSlotKeyEnable(curPercent > 0f);
		}
	}

	private void RefreshState(bool isStart = false)
	{
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.形态标识.白形态"]))
		{
			SetState(EState.StateA, isStart);
		}
		else
		{
			SetState(EState.StateB, isStart);
		}
	}

	private void SetState(EState state, bool isStart = false)
	{
		if (state != CurState || isStart)
		{
			if (CurState != state)
			{
				TweenAnimPlayer?.StopAll();
				PlayTweenAnim((state == EState.StateA) ? 12 : 10);
			}
			CurState = state;
			CurBarSprite = GetSprite((state == EState.StateA) ? 1 : 5);
			CurBarTips = GetItem((state == EState.StateA) ? 14 : 16);
			UUIItem item = GetItem((state == EState.StateA) ? 13 : 15);
			BarTipsWidth = item.GetParentAsUIItem().Width;
			RefreshStarState();
			RefreshStarItems(AttributeComponent.GetCurrentValue((EAttributeType)64));
			float curPercent = PercentMachine.GetCurPercent();
			if (state == EState.StateA)
			{
				BarSlotA.RefreshSlotKeyEnable(curPercent > 0f, bForce: true);
				return;
			}
			BarSlotB.RefreshSlotKeyEnable(curPercent > 0f, bForce: true);
			RefreshR2(AttributeComponent.GetCurrentValue((EAttributeType)66));
		}
	}

	private void RefreshStarState(bool isStart = false)
	{
		StarValid = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.buff标识.无穷集"]) || TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.buff标识.容器"]);
		if (!StarValid)
		{
			StarBuff = BuffComponent?.GetBuffById(CurBuffId);
			if (StarBuff != null && StarBuff.IsValid())
			{
				StarValid = true;
			}
		}
		if (StarValid)
		{
			TickStarProgress();
		}
	}

	private void OnStarBuffAdd(long buffId, int handle)
	{
		RefreshStarState();
	}

	private void TickStarProgress()
	{
		if (!StarValid)
		{
			return;
		}
		if (StarBuff == null || !StarBuff.IsValid())
		{
			StarBuff = BuffComponent?.GetBuffById(CurBuffId);
		}
		if (StarBuff != null && StarBuff.IsActive())
		{
			float valueOrDefault = StarBuff.GetRemainPeriod().GetValueOrDefault();
			float num = 1f - ((valueOrDefault < 0f) ? 0f : ((float)MathUtils.Instance.SafeDivide((double)valueOrDefault, (double)StarBuff.Period)));
			CurBarSprite.SetFillAmount(num);
			if (CurBarTips.IsUIActiveSelf())
			{
				CurBarTips.SetAnchorOffsetX(BarTipsWidth * num);
				if (num <= 0f)
				{
					CurBarTips.SetUIActive(false);
				}
			}
			else if (num > 0f)
			{
				CurBarTips.SetUIActive(true);
			}
			StarFlag = true;
		}
		else if (StarFlag)
		{
			StarFlag = false;
			CurBarSprite.SetFillAmount(0f);
			CurBarTips.SetUIActive(false);
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlotA?.Tick(delta);
		BarSlotB?.Tick(delta);
		TickStarProgress();
	}

	protected override void OnBeforeDestroy()
	{
		StarItemA.Clear();
		StarItemB.Clear();
		WorldEntity worldEntity = RoleData?.EntityHandle?.Entity;
		if (worldEntity != null)
		{
			AbilityEvent.Instance.Remove(worldEntity, EAbilityEventName.OnBuffAdd, CurBuffId, new Action<long, int>(OnStarBuffAdd));
		}
		base.OnBeforeDestroy();
	}
}
