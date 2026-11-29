using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarAoGuSiTa : SpecialEnergyBarBase
{
	private enum EChildType
	{
		NormalItem,
		BottomLightLeftItem,
		BottomLightRightItem,
		CircleBarTexture,
		SlotBarItem,
		UltraBarTexture,
		UltraLightItem,
		UltraSliderItem,
		UltraSlider,
		CirclePointItem,
		UltraItem,
		UltraMaxItem,
		UltraGlowNiagara,
		KeyItem,
		AniIn,
		AniOut,
		AniWarning,
		UltraRiseNiagara
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAoGuSiTa _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarAoGuSiTa specialEnergyBarAoGuSiTa = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarAoGuSiTa.BarItem = new SpecialEnergyBarAoGuSiTaSlot();
					specialEnergyBarAoGuSiTa.BarItem.ForceHideBottomLine = true;
					specialEnergyBarAoGuSiTa.BarItem.ForceEffectBasePercent = 0.4390244f;
					specialEnergyBarAoGuSiTa.BarItem.InitData(specialEnergyBarAoGuSiTa.RoleData, specialEnergyBarAoGuSiTa.Config);
					UniTask val = specialEnergyBarAoGuSiTa.BarItem.InitByActorAsync(((UActorComponent)specialEnergyBarAoGuSiTa.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__23>(ref val2, ref this);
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
	private struct _003CInitKeyItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAoGuSiTa _003C_003E4__this;

		public UUIItem keyItemContainer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarAoGuSiTa specialEnergyBarAoGuSiTa = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				if (!Info.Instance.IsInTouch())
				{
					specialEnergyBarAoGuSiTa.KeyItem = new SpecialEnergyBarKeyItem();
					specialEnergyBarAoGuSiTa.KeyItem.SetConfig(specialEnergyBarAoGuSiTa.UltraConfig);
					UniTask val2 = specialEnergyBarAoGuSiTa.KeyItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarHotKey", keyItemContainer);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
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
	private struct _003CLoadCurve_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAoGuSiTa _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					SpecialEnergyBarAoGuSiTa specialEnergyBarAoGuSiTa = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>("/Game/Aki/UI/UIResources/UiFight/Curve/Ani_UiItem_BarAogusita/Curve_UiItem_BarAogusita_Y.Curve_UiItem_BarAogusita_Y", (Action<UCurveFloat, string>)((UCurveFloat? res, string _) =>
					{
						if (res == null)
						{
							Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "[SpecialEnergyBarAoGuSiTa]加载曲线失败", new ReadOnlySpan<(string, object)>(("path", (object)"/Game/Aki/UI/UIResources/UiFight/Curve/Ani_UiItem_BarAogusita/Curve_UiItem_BarAogusita_Y.Curve_UiItem_BarAogusita_Y")));
						}
						else
						{
							specialEnergyBarAoGuSiTa.UltraCurve = res;
						}
						promise.SetResult();
					}), 103, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadCurve_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAoGuSiTa _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarAoGuSiTa specialEnergyBarAoGuSiTa = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						specialEnergyBarAoGuSiTa.InitBarItem(),
						specialEnergyBarAoGuSiTa.InitKeyItem(specialEnergyBarAoGuSiTa.GetItem(13)),
						specialEnergyBarAoGuSiTa.LoadCurve()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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

	private const float EFFECT_BASE_PERCENT = 0.4390244f;

	[StaticVariableRuleIgnore]
	private static readonly int UltraTag = GameplayTagDefine.EGameplayTagId["角色.R2T1AogusitaMd10011.战斗逻辑.大循环充能X"];

	[StaticVariableRuleIgnore]
	private static readonly int EnergyTag = GameplayTagDefine.EGameplayTagId["角色.R2T1AogusitaMd10011.战斗逻辑.锁开可解放"];

	private const string CURVE_PATH = "/Game/Aki/UI/UIResources/UiFight/Curve/Ani_UiItem_BarAogusita/Curve_UiItem_BarAogusita_Y.Curve_UiItem_BarAogusita_Y";

	private const float X_MIN = -207f;

	private const float X_MAX = 221f;

	private readonly List<SpecialEnergyBarInfo> ConfigList = new List<SpecialEnergyBarInfo>();

	private SpecialEnergyBarAoGuSiTaSlot? BarItem;

	private SpecialEnergyBarInfo? UltraConfig;

	private UCurveFloat? UltraCurve;

	private bool IsUltra;

	private bool IsUltraEnergyFull;

	private bool IsEnergyFullB;

	private int CountEnergyC;

	private TimerHandle? TimerHandle;

	private bool IsPlayWarnAnim;

	private float WarnTime;

	private BattleUiNiagaraItem? UltraRiseEffect;

	private Entity? Entity;

	protected override void OnRegisterComponent()
	{
		int num = 18;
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
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISliderComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUINiagara));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		ConfigList.Add(Config);
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(130601));
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(130602));
		UltraConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(130603);
		AttributeId = (EAttributeType)UltraConfig.AttributeId;
		MaxAttributeId = (EAttributeType)UltraConfig.MaxAttributeId;
		WarnTime = UltraConfig.ExtraFloatParams[0] * (float)TimeUtil.Instance.InverseMillisecond;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__23))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__24))]
	protected override UniTask InitKeyItem(UUIItem keyItemContainer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyItemContainer = keyItemContainer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCurve_003Ed__25))]
	private UniTask LoadCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurve_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurve_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		UltraRiseEffect = new BattleUiNiagaraItem(GetUiNiagara(17));
		UltraRiseEffect.Duration = 500f;
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		bool isUltra = TagComponent?.HasTag(UltraTag) ?? false;
		RefreshUltraState(isUltra, isStart: true);
		OnAttributeChangedB(isStart: true);
		int count = TagComponent?.GetTagCount(EnergyTag) ?? 0;
		OnEnergyTagChangedC(count, isStart: true);
		RefreshBarPercent(isStart: true);
		RefreshKeyItem();
		Entity = (Entity?)(object)RoleData?.EntityHandle?.Entity;
	}

	protected override void OnBeforeDestroy()
	{
		if (UltraRiseEffect != null)
		{
			UltraRiseEffect.Stop();
			UltraRiseEffect = null;
		}
		base.OnBeforeDestroy();
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(16);
		base.ClearAllTweenAnim();
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(UltraTag, OnUltraTagChange);
		ListenForTagCountChanged(EnergyTag, OnEnergyTagChange);
		ListenForAttributeChanged((EAttributeType)ConfigList[1].AttributeId, AttributeChangedB);
		ListenForAttributeChanged((EAttributeType)ConfigList[1].MaxAttributeId, MaxAttributeChangedB);
		if (Entity != null)
		{
			EventSystem.Instance.AddWithTarget<bool, float>(Entity, EEventName.OnAbsoluteTimeStop, OnAbsoluteTimeStop);
		}
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		RemoveListenAttributeChanged((EAttributeType)ConfigList[1].AttributeId, AttributeChangedB);
		RemoveListenAttributeChanged((EAttributeType)ConfigList[1].MaxAttributeId, MaxAttributeChangedB);
		if (Entity != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)Entity, EEventName.OnAbsoluteTimeStop, (Delegate)new Action<bool, float>(OnAbsoluteTimeStop));
		}
	}

	private void OnUltraTagChange(int tagId, bool tagExist)
	{
		RefreshUltraState(tagExist);
	}

	private void OnEnergyTagChange(int count, int tagId, int exactTagId, int oldCount)
	{
		OnEnergyTagChangedC(count);
	}

	private void AttributeChangedB(EAttributeType attributeId, float newValue, float oldValue)
	{
		OnAttributeChangedB();
	}

	private void MaxAttributeChangedB(EAttributeType attributeId, float newValue, float oldValue)
	{
		OnAttributeChangedB();
	}

	protected void OnAttributeChangedB(bool isStart = false)
	{
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)ConfigList[1].AttributeId);
		float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)ConfigList[1].MaxAttributeId);
		float fillAmount = 0f;
		if (currentValue2 > 0f)
		{
			fillAmount = currentValue / currentValue2;
		}
		UUITexture texture = GetTexture(3);
		if (texture != null)
		{
			texture.SetFillAmount(fillAmount);
		}
		bool flag = currentValue >= currentValue2;
		if (IsEnergyFullB != flag || isStart)
		{
			IsEnergyFullB = flag;
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(!flag);
			}
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			if (flag)
			{
				StopTweenAnim(15);
				PlayTweenAnim(14);
			}
			else
			{
				StopTweenAnim(14);
				PlayTweenAnim(15);
			}
			if (!isStart)
			{
				RefreshKeyItem();
			}
		}
	}

	protected void OnEnergyTagChangedC(int count, bool isStart = false)
	{
		RefreshCountEnergyC(Math.Min(count, 2), isStart);
	}

	private void RefreshCountEnergyC(int count, bool isStart = false)
	{
		if (CountEnergyC != count || isStart)
		{
			CountEnergyC = count;
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(count > 0);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(count > 1);
			}
			if (!isStart)
			{
				RefreshKeyItem();
			}
		}
	}

	protected override void OnAttributeChanged()
	{
		base.OnAttributeChanged();
		if (PercentMachine.GetTargetPercent() > 0f)
		{
			UltraRiseEffect?.Play();
		}
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		GetTexture(5).SetFillAmount(curPercent);
		GetSlider(8).SetValue(curPercent, true);
		float num = -207f + 428f * curPercent;
		UCurveFloat? ultraCurve = UltraCurve;
		float anchorOffsetY = ((ultraCurve != null) ? ultraCurve.GetFloatValue(num) : curPercent);
		UUINiagara? uiNiagara = GetUiNiagara(12);
		((UUIItem)uiNiagara).SetAnchorOffsetX(num);
		((UUIItem)uiNiagara).SetAnchorOffsetY(anchorOffsetY);
		RefreshUltraEnergyFull(curPercent >= 1f, isStart);
		bool keyEnable = GetKeyEnable();
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}

	private void RefreshUltraEnergyFull(bool isFull, bool isStart = false)
	{
		if (IsUltraEnergyFull != isFull || isStart)
		{
			IsUltraEnergyFull = isFull;
			((UUIItem)GetTexture(5)).SetUIActive(!isFull);
			GetItem(7).SetUIActive(!isFull);
			((UUIItem)GetUiNiagara(12)).SetUIActive(!isFull);
			GetItem(11).SetUIActive(isFull);
		}
	}

	private void RefreshKeyItem()
	{
		if (CountEnergyC > 1)
		{
			BarItem?.SetKeyItemType(2);
		}
		else if (IsEnergyFullB)
		{
			BarItem?.SetKeyItemType(1);
		}
		else
		{
			BarItem?.SetKeyItemType(0);
		}
	}

	private void RefreshUltraState(bool isUltra, bool isStart = false)
	{
		if (IsUltra != isUltra || isStart)
		{
			IsUltra = isUltra;
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(!isUltra);
			}
			UUIItem? item2 = GetItem(10);
			if (item2 != null)
			{
				item2.SetUIActive(isUltra);
			}
		}
	}

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim == bPlay)
		{
			return;
		}
		IsPlayWarnAnim = bPlay;
		if (bPlay)
		{
			PlayTweenAnim(16);
			return;
		}
		StopTweenAnim(16);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
		if (!IsUltra)
		{
			PlayWarnAnim(bPlay: false);
		}
		else if (TimerSystem.Instance.Has(TimerHandle))
		{
			float nextRemainTime = TimerSystem.Instance.GetNextRemainTime(TimerHandle);
			if (nextRemainTime <= 0f)
			{
				PlayWarnAnim(bPlay: false);
			}
			else
			{
				PlayWarnAnim(nextRemainTime < WarnTime);
			}
		}
		else
		{
			PlayWarnAnim(bPlay: false);
		}
	}

	private void OnAbsoluteTimeStop(bool open, float duration)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		if (open)
		{
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TimerHandle = null;
			}), duration * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
		else if (TimerSystem.Instance.Has(TimerHandle))
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}
