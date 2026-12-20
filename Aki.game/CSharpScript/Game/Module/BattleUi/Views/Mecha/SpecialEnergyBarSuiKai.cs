using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views.Mecha;

public class SpecialEnergyBarSuiKai : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PnlSlot,
		PnlBottomLock,
		PnlBottomNormal,
		PnlBottomFull,
		SprBar,
		AniBarFull,
		AniBarReset,
		AniNorShow,
		AniNorHide,
		AniFullShow,
		AniFullHide,
		PnlFx,
		SprStar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSuiKai _003C_003E4__this;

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
			SpecialEnergyBarSuiKai specialEnergyBarSuiKai = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarSuiKai.BarSlot = new SpecialEnergyBarSuiKaiSlot();
					specialEnergyBarSuiKai.BarSlot.InitData(specialEnergyBarSuiKai.RoleData, specialEnergyBarSuiKai.Config);
					specialEnergyBarSuiKai.BarSlot.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarSuiKai.BarSlot.InitByActorAsync(((UActorComponent)specialEnergyBarSuiKai.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__18>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSuiKai _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSuiKai specialEnergyBarSuiKai = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask> { specialEnergyBarSuiKai.InitBarItem() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	private static readonly EAttributeType StrengthEnergyAttrId = (EAttributeType)64;

	private static readonly EAttributeType MaxStrengthEnergyAttrId = (EAttributeType)63;

	[StaticVariableRuleIgnore]
	private static readonly int StrengthTagId = GameplayTagDefine.EGameplayTagId["角色.EMechaMd10011.事件.强化状态.处于强化状态"];

	private bool IsInStrength;

	private bool IsFullEnergy;

	private bool IsBarLight;

	private bool IsStarLight;

	private float SegPoint = 0.3f;

	private readonly SpecialEnergyBarPercentMachine StrengthEnergyMachine = new SpecialEnergyBarPercentMachine();

	private SpecialEnergyBarSuiKaiSlot? BarSlot;

	private float TargetBottomLockAlpha = 1f;

	private float CurrentBottomLockAlpha = 1f;

	protected override void OnRegisterComponent()
	{
		int num = 13;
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
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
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
		span[num2] = (12, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected void InitTweenAnims()
	{
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
	}

	protected override void AddEvents()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		base.AddEvents();
		ListenForAttributeChanged(StrengthEnergyAttrId, OnStrengthEnergyPercentChange);
		ListenForAttributeChanged(MaxStrengthEnergyAttrId, OnStrengthEnergyPercentChange);
		ListenForTagAddOrRemoveChanged(StrengthTagId, OnStrengthTagChange);
	}

	protected override void OnInitData()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SpecialEnergyBarInfo? config = Config;
		SegPoint = ((config != null) ? ListExtensions.GetValueOrDefault<float>((IReadOnlyList<float>)config.ExtraFloatParams, 0, SegPoint) : SegPoint);
		StrengthEnergyMachine.Init(GetAttributePercent(StrengthEnergyAttrId, MaxStrengthEnergyAttrId));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__18))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitTweenAnims();
		RefreshStrengthBarPercent();
		OnStrengthTagChange(StrengthTagId, TagComponent?.HasTag(StrengthTagId) ?? false);
		OnBarPercentChanged();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlot?.Tick(delta);
		if (StrengthEnergyMachine.Update(delta))
		{
			RefreshStrengthBarPercent();
		}
		TickBottomLockAlpha(delta);
	}

	protected void TickBottomLockAlpha(float delta)
	{
		if (!MathUtils.Instance.IsNearlyEqual((double)TargetBottomLockAlpha, (double)CurrentBottomLockAlpha, (double?)null))
		{
			float num = ((TargetBottomLockAlpha > 0f) ? 3 : (-3));
			CurrentBottomLockAlpha += num * delta / 1000f;
			CurrentBottomLockAlpha = Math.Clamp(CurrentBottomLockAlpha, 0f, 1f);
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetAlpha(CurrentBottomLockAlpha);
			}
		}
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

	private void OnStrengthEnergyPercentChange(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		float attributePercent = GetAttributePercent(StrengthEnergyAttrId, MaxStrengthEnergyAttrId);
		StrengthEnergyMachine.SetTargetPercent(attributePercent);
		RefreshStrengthBarPercent();
	}

	private void OnStrengthTagChange(int tagId, bool tagExist)
	{
		SetStrengthState(tagExist);
	}

	private void SetStrengthState(bool inStrength)
	{
		if (IsInStrength == inStrength)
		{
			return;
		}
		IsInStrength = inStrength;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(inStrength);
		}
		if (inStrength)
		{
			if (IsFullEnergy)
			{
				StopTweenAnim(7);
				StopTweenAnim(10);
				PlayTweenAnim(8);
				PlayTweenAnim(9);
			}
		}
		else if (IsFullEnergy)
		{
			StopTweenAnim(8);
			StopTweenAnim(9);
			PlayTweenAnim(7);
			PlayTweenAnim(10);
		}
	}

	protected void RefreshStrengthBarPercent()
	{
		float curPercent = StrengthEnergyMachine.GetCurPercent();
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			sprite.SetFillAmount(curPercent);
		}
		bool flag = curPercent >= 1f;
		bool flag2 = curPercent <= 0f;
		if (flag && !IsBarLight)
		{
			IsBarLight = true;
			PlayTweenAnim(5);
			StopTweenAnim(6);
		}
		if (flag2 && IsBarLight)
		{
			IsBarLight = false;
			StopTweenAnim(5);
			PlayTweenAnim(6);
		}
	}

	protected override void OnBarPercentChanged()
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool flag = curPercent >= 1f;
		bool flag2 = curPercent >= SegPoint;
		if (IsStarLight != flag2)
		{
			IsStarLight = flag2;
			UUISprite? sprite = GetSprite(12);
			if (sprite != null)
			{
				bool isStarLight = IsStarLight;
				Nullable val = null;
				((UUIItem)sprite).SetChangeColor(isStarLight, ref val);
			}
		}
		if (flag != IsFullEnergy)
		{
			IsFullEnergy = flag;
			PlayFullEnergyAnimation();
		}
		TargetBottomLockAlpha = ((!flag) ? 1 : 0);
	}

	private void PlayFullEnergyAnimation()
	{
		if (IsInStrength)
		{
			if (IsFullEnergy)
			{
				StopTweenAnim(7);
				StopTweenAnim(8);
				StopTweenAnim(10);
				PlayTweenAnim(9);
			}
			else
			{
				StopTweenAnim(7);
				StopTweenAnim(8);
				StopTweenAnim(9);
				PlayTweenAnim(10);
			}
		}
		else if (IsFullEnergy)
		{
			StopTweenAnim(8);
			StopTweenAnim(9);
			StopTweenAnim(10);
			PlayTweenAnim(7);
		}
		else
		{
			StopTweenAnim(7);
			StopTweenAnim(9);
			StopTweenAnim(10);
			PlayTweenAnim(8);
		}
	}

	static SpecialEnergyBarSuiKai()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	}
}
