using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarQingXiao : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PnlStateA,
		SlotBarItem,
		PnlNml,
		PnlAct,
		PnlStateB,
		SldBar,
		PnlHotKey,
		AnimAMax,
		AnimA2B,
		AnimB2A,
		AnimDGlowIn,
		AnimDGlowOut,
		AnimBMax,
		NiaGre,
		NiaBlu,
		AnimBMax2B
	}

	private enum EState
	{
		Normal,
		Morph,
		Max
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarQingXiao _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarQingXiao specialEnergyBarQingXiao = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarQingXiao.NormalBarSlotItem = new SpecialEnergyBarQingXiaoSlot();
					specialEnergyBarQingXiao.NormalBarSlotItem.InitData(specialEnergyBarQingXiao.RoleData, specialEnergyBarQingXiao.Config);
					specialEnergyBarQingXiao.NormalBarSlotItem.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarQingXiao.NormalBarSlotItem.InitByActorAsync(((UActorComponent)specialEnergyBarQingXiao.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__34>(ref val2, ref this);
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
	private struct _003CInitMorphKeyItem_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarQingXiao _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarQingXiao specialEnergyBarQingXiao = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				if (specialEnergyBarQingXiao.NeedInitKeyItem && !Info.Instance.IsInTouch() && specialEnergyBarQingXiao.Config.KeyInfoList.Count > 0)
				{
					specialEnergyBarQingXiao.MorphKeyItem = new SpecialEnergyBarKeyItem();
					specialEnergyBarQingXiao.MorphKeyItem.SetConfig(specialEnergyBarQingXiao.Config);
					specialEnergyBarQingXiao.ExtraKeyItemList.Add(specialEnergyBarQingXiao.MorphKeyItem);
					UniTask val2 = specialEnergyBarQingXiao.MorphKeyItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarHotKey", specialEnergyBarQingXiao.GetItem(6));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMorphKeyItem_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				goto end_IL_000e;
				IL_00dd:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarQingXiao _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarQingXiao specialEnergyBarQingXiao = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						specialEnergyBarQingXiao.InitBarItem(),
						specialEnergyBarQingXiao.InitMorphKeyItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly int MorphTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.状态标识.剑仙状态"];

	private static readonly EAttributeType QIN_ATTR_ID = (EAttributeType)62;

	private static readonly EAttributeType MAX_QIN_ATTR_ID = (EAttributeType)61;

	private static readonly EAttributeType JIAN_ATTR_ID = (EAttributeType)64;

	private static readonly EAttributeType MAX_JIAN_ATTR_ID = (EAttributeType)63;

	private static readonly EAttributeType MORPH_ATTR_ID = (EAttributeType)62;

	private static readonly EAttributeType MAX_MORPH_ATTR_ID = (EAttributeType)61;

	private readonly SpecialEnergyBarPercentMachine MorphPercentMachine = new SpecialEnergyBarPercentMachine();

	private SpecialEnergyBarQingXiaoSlot? NormalBarSlotItem;

	private SpecialEnergyBarKeyItem? MorphKeyItem;

	private bool IsQinEnergyFull;

	private bool IsJianEnergyFull;

	private bool IsLastNormalEnergyFull;

	private EState CurState = EState.Max;

	private bool? MorphScaleVisible;

	private bool? MorphMaxNiaVisible;

	protected override void OnRegisterComponent()
	{
		int num = 16;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISliderComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUINiagara));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		MorphPercentMachine.Init(GetMorphTargetAttributePercent());
	}

	protected float GetAttributePercent(EAttributeType attrId, EAttributeType maxAttrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float currentValue = AttributeComponent.GetCurrentValue(attrId);
		float currentValue2 = AttributeComponent.GetCurrentValue(maxAttrId);
		float result = 0f;
		if (currentValue2 > 0f)
		{
			result = currentValue / currentValue2;
		}
		return result;
	}

	protected float GetQinTargetAttributePercent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetAttributePercent(QIN_ATTR_ID, MAX_QIN_ATTR_ID);
	}

	protected float GetJianTargetAttributePercent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetAttributePercent(JIAN_ATTR_ID, MAX_JIAN_ATTR_ID);
	}

	protected float GetMorphTargetAttributePercent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetAttributePercent(MORPH_ATTR_ID, MAX_MORPH_ATTR_ID);
	}

	protected override void AddEvents()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		base.AddEvents();
		ListenForAttributeChanged(QIN_ATTR_ID, OnQinOrMorphPercentChange);
		ListenForAttributeChanged(MAX_QIN_ATTR_ID, OnQinOrMorphPercentChange);
		ListenForAttributeChanged(JIAN_ATTR_ID, OnJianPercentChange);
		ListenForAttributeChanged(MAX_JIAN_ATTR_ID, OnJianPercentChange);
		ListenForTagAddOrRemoveChanged(MorphTagId, OnMorphTagChange);
	}

	private void OnQinOrMorphPercentChange(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (CurState == EState.Normal)
		{
			OnQinPercentChange(attributeId, newValue, oldValue);
		}
		else
		{
			OnMorphPercentChange(attributeId, newValue, oldValue);
		}
	}

	private void OnQinPercentChange(EAttributeType attributeId, float newValue, float oldValue)
	{
		float qinTargetAttributePercent = GetQinTargetAttributePercent();
		IsQinEnergyFull = qinTargetAttributePercent >= 1f;
		RefreshNormalBarStyle();
	}

	private void OnJianPercentChange(EAttributeType attributeId, float newValue, float oldValue)
	{
		float jianTargetAttributePercent = GetJianTargetAttributePercent();
		IsJianEnergyFull = jianTargetAttributePercent >= 1f;
		RefreshNormalBarStyle();
	}

	private void OnMorphPercentChange(EAttributeType attributeId, float newValue, float oldValue)
	{
		float morphTargetAttributePercent = GetMorphTargetAttributePercent();
		SetMorphScaleVisible(morphTargetAttributePercent > 0f && morphTargetAttributePercent < 1f);
		SetMorphMaxNiaVisible(morphTargetAttributePercent >= 1f);
		MorphKeyItem?.RefreshKeyEnable(morphTargetAttributePercent >= 1f, bForce: false);
		MorphPercentMachine.SetTargetPercent(morphTargetAttributePercent);
		UpdateMorphBarPercent();
	}

	private void SetMorphScaleVisible(bool visible)
	{
		if (MorphScaleVisible != visible)
		{
			MorphScaleVisible = visible;
			if (visible)
			{
				StopTweenAnim(11);
				PlayTweenAnim(10);
			}
			else
			{
				StopTweenAnim(10);
				PlayTweenAnim(11);
			}
		}
	}

	private void SetMorphMaxNiaVisible(bool visible)
	{
		if (MorphMaxNiaVisible != visible)
		{
			MorphMaxNiaVisible = visible;
			if (visible)
			{
				PlayTweenAnim(12);
			}
			else
			{
				PlayTweenAnim(15);
			}
		}
	}

	private void OnMorphTagChange(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.Morph : EState.Normal);
	}

	private void RefreshNormalBarStyle(bool isStart = false)
	{
		if (isStart)
		{
			IsQinEnergyFull = GetQinTargetAttributePercent() >= 1f;
			IsJianEnergyFull = GetJianTargetAttributePercent() >= 1f;
		}
		bool flag = IsJianEnergyFull && IsQinEnergyFull;
		if (IsLastNormalEnergyFull != flag)
		{
			if (flag)
			{
				PlayTweenAnim(7);
			}
			else
			{
				StopTweenAnim(7);
				GetItem(3).SetUIActive(false);
				GetItem(2).SetAlpha(1f);
				GetItem(2).SetUIActive(true);
			}
			NormalBarSlotItem?.SetKeyEnable(flag);
			IsLastNormalEnergyFull = flag;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__34))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMorphKeyItem_003Ed__35))]
	protected UniTask InitMorphKeyItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMorphKeyItem_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMorphKeyItem_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(15);
		RefreshState();
		UpdateMorphBarPercent();
		RefreshNormalBarStyle(isStart: true);
		MorphKeyItem?.RefreshKeyEnable(GetMorphTargetAttributePercent() >= 1f, bForce: true);
	}

	private void RefreshState()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(MorphTagId))
		{
			SetState(EState.Morph);
		}
		else
		{
			SetState(EState.Normal);
		}
	}

	private void SetState(EState state)
	{
		if (CurState == state)
		{
			return;
		}
		switch (state)
		{
		case EState.Normal:
			if (CurState != EState.Max)
			{
				StopTweenAnim(8);
			}
			PlayTweenAnim(9);
			((UUIItem)GetUiNiagara(13)).SetUIActive(false);
			((UUIItem)GetUiNiagara(14)).SetUIActive(false);
			RefreshNormalBarStyle();
			break;
		case EState.Morph:
			if (CurState != EState.Max)
			{
				StopTweenAnim(9);
			}
			PlayTweenAnim(8);
			((UUIItem)GetUiNiagara(13)).SetUIActive(true);
			((UUIItem)GetUiNiagara(14)).SetUIActive(true);
			UpdateMorphBarPercent();
			MorphKeyItem?.RefreshKeyEnable(GetMorphTargetAttributePercent() >= 1f, bForce: false);
			break;
		}
		GetItem(6).SetUIActive(state == EState.Morph);
		CurState = state;
	}

	private void UpdateMorphBarPercent()
	{
		float curPercent = MorphPercentMachine.GetCurPercent();
		GetSlider(5).SetValue(curPercent, true);
		GetUiNiagara(13).SetNiagaraVarFloat("Dissolve", 1f - curPercent);
		GetUiNiagara(14).SetNiagaraVarFloat("Dissolve", curPercent);
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		NormalBarSlotItem?.Tick(delta);
		if (MorphPercentMachine.Update(delta))
		{
			UpdateMorphBarPercent();
		}
	}

	static SpecialEnergyBarQingXiao()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
	}
}
