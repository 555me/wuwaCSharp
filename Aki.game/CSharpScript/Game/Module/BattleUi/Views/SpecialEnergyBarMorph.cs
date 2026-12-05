using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarMorph : SpecialEnergyBarBase
{
	private enum EChildType
	{
		IconTexture,
		KeyContainerItem,
		StartEffect,
		ExtraEffect,
		SlotContainerItem,
		FrontIconTexture,
		AnimItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarMorph _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarMorph specialEnergyBarMorph = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012b;
				}
				Type specialEnergyBarClass = specialEnergyBarMorph.GetSpecialEnergyBarClass();
				if (!(specialEnergyBarClass == null))
				{
					specialEnergyBarMorph.BarItem = (SpecialEnergyBarBase)Activator.CreateInstance(specialEnergyBarClass);
					specialEnergyBarMorph.BarItem.InitData(specialEnergyBarMorph.RoleData, specialEnergyBarMorph.Config, needInitKeyItem: false);
					if (specialEnergyBarClass == typeof(SpecialEnergyBarSlot))
					{
						(specialEnergyBarMorph.BarItem as SpecialEnergyBarSlot).IsMorph = true;
					}
					else if (specialEnergyBarClass == typeof(SpecialEnergyBarPoint))
					{
						(specialEnergyBarMorph.BarItem as SpecialEnergyBarPoint).IsMorph = true;
					}
					else if (specialEnergyBarClass == typeof(SpecialEnergyBarPointGraduate))
					{
						(specialEnergyBarMorph.BarItem as SpecialEnergyBarPointGraduate).IsMorph = true;
					}
					UniTask val2 = specialEnergyBarMorph.BarItem.InitByPathAsync(specialEnergyBarMorph.GetItem(4), specialEnergyBarMorph.Config.PrefabPath);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_012b;
				}
				goto end_IL_000e;
				IL_012b:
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
	private struct _003CInitByPathAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarMorph _003C_003E4__this;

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
			SpecialEnergyBarMorph specialEnergyBarMorph = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarMorph.CreateByResourceIdAsync("UiItem_BarPointMorp", parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitByPathAsync_003Ed__15>(ref val2, ref this);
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
				specialEnergyBarMorph.AddEvents();
				specialEnergyBarMorph.RefreshVisible();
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

		public SpecialEnergyBarMorph _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarMorph specialEnergyBarMorph = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						specialEnergyBarMorph.InitBarItem(),
						specialEnergyBarMorph.LoadEffects(),
						specialEnergyBarMorph.InitKeyItem(specialEnergyBarMorph.GetItem(1))
					});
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

	[StaticVariableRuleIgnore]
	private static readonly Type[] SpecialEnergyBarClassList = new Type[10]
	{
		null,
		null,
		null,
		typeof(SpecialEnergyBarPoint),
		typeof(SpecialEnergyBarSlot),
		null,
		null,
		null,
		null,
		typeof(SpecialEnergyBarPointGraduate)
	};

	private const double EFFECT_DURATION = 500.0;

	private readonly SpecialEnergyBaIconHandle IconHandle = new SpecialEnergyBaIconHandle();

	private readonly SpecialEnergyBaIconHandle FrontIconHandle = new SpecialEnergyBaIconHandle();

	protected SpecialEnergyBarBase? BarItem;

	private double StartEffectFinishTime;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool NeedRefreshIconOnKeyEnable;

	private bool ExtraEffectActive;

	protected bool NeedExtraEffectOnKeyEnable;

	protected int KeyEnableNiagaraIndex = -1;

	protected int ReplaceFullEffectIndex = -1;

	protected int ReplaceStartEffectIndex = -1;

	[AsyncStateMachine(typeof(_003CInitByPathAsync_003Ed__15))]
	public override UniTask InitByPathAsync(UUIItem parentItem, string prefabPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitByPathAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitByPathAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnInitData()
	{
		base.OnInitData();
		if (Config != null)
		{
			KeyEnableNiagaraIndex = Config.KeyEnableNiagaraIndex;
			NeedExtraEffectOnKeyEnable = KeyEnableNiagaraIndex >= 0;
			List<float> extraFloatParams = Config.ExtraFloatParams;
			int count = extraFloatParams.Count;
			if (count > 1)
			{
				ReplaceFullEffectIndex = (int)extraFloatParams[1];
			}
			if (count > 2)
			{
				ReplaceStartEffectIndex = (int)extraFloatParams[2];
			}
		}
	}

	protected override void OnStart()
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		UUITexture[] iconTextureList = new UUITexture[1] { GetTexture(0) };
		IconHandle.Init(iconTextureList, GetItem(6));
		if (!string.IsNullOrEmpty(Config?.EnableIconPath))
		{
			NeedRefreshIconOnKeyEnable = true;
		}
		else
		{
			NeedRefreshIconOnKeyEnable = false;
			IconHandle.SetIcon((!string.IsNullOrEmpty(Config?.IconPath)) ? Config.IconPath : null);
		}
		FrontIconHandle.Init(new UUITexture[1] { GetTexture(5) });
		FrontIconHandle.SetIcon((!string.IsNullOrEmpty(Config?.FrontIconPath)) ? Config.FrontIconPath : null);
		if (StartEffectFinishTime == 0.0)
		{
			((UUIItem)GetUiNiagara(2)).SetUIActive(false);
		}
		RefreshBuff();
		if (NeedExtraEffectOnKeyEnable)
		{
			UNiagaraSystem valueOrDefault = ListExtensions.GetValueOrDefault<UNiagaraSystem>((IReadOnlyList<UNiagaraSystem>)NiagaraList, KeyEnableNiagaraIndex);
			if (valueOrDefault != null)
			{
				GetUiNiagara(3).SetNiagaraSystem(valueOrDefault);
				SpecialEnergyBarInfo? config = Config;
				string text = ((config != null) ? ListExtensions.GetValueOrDefault<string>((IReadOnlyList<string>)config.OtherEffectColorList, KeyEnableNiagaraIndex) : null);
				if (!string.IsNullOrEmpty(text))
				{
					FColor val = FColor.FromHex(text);
					FLinearColor val2 = new FLinearColor(ref val);
					GetUiNiagara(3).SetNiagaraVarLinearColor("Color", val2);
				}
			}
			((UUIItem)GetUiNiagara(3)).SetUIActive(false);
		}
		if (ReplaceFullEffectIndex >= 0)
		{
			UNiagaraSystem valueOrDefault2 = ListExtensions.GetValueOrDefault<UNiagaraSystem>((IReadOnlyList<UNiagaraSystem>)NiagaraList, ReplaceFullEffectIndex);
			if (valueOrDefault2 != null && BarItem != null)
			{
				BarItem.ReplaceFullEffect(valueOrDefault2);
				if (BarItem is SpecialEnergyBarSlot specialEnergyBarSlot)
				{
					specialEnergyBarSlot.UpdateFullEffectOffsetBySlotWidth();
				}
			}
		}
		if (ReplaceStartEffectIndex >= 0)
		{
			UNiagaraSystem valueOrDefault3 = ListExtensions.GetValueOrDefault<UNiagaraSystem>((IReadOnlyList<UNiagaraSystem>)NiagaraList, ReplaceStartEffectIndex);
			if (valueOrDefault3 != null)
			{
				GetUiNiagara(2).SetNiagaraSystem(valueOrDefault3);
			}
		}
		RefreshBarPercent(isStart: true);
	}

	protected void RefreshBuff()
	{
		SpecialEnergyBarInfo? config = Config;
		if (config != null)
		{
			_ = config.BuffId;
			if (true)
			{
				Buff = BuffComponent?.GetBuffById(Config.BuffId);
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}

	public override void OnChangeVisibleByTagChange(bool visible)
	{
		if (visible)
		{
			RefreshBuff();
			if (IsShowOrShowing)
			{
				((UUIItem)GetUiNiagara(2)).SetUIActive(true);
				StartEffectFinishTime = 500.0 + Time.Instance.Now;
			}
		}
		else
		{
			Buff = null;
			BuffHandle = 0;
			IconHandle.PlayEndAnim(isPlay: false);
		}
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__22))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual Type? GetSpecialEnergyBarClass()
	{
		return ListExtensions.GetValueOrDefault<Type>((IReadOnlyList<Type>)SpecialEnergyBarClassList, Config.PrefabType);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		IconHandle.OnBeforeDestroy();
		FrontIconHandle.OnBeforeDestroy();
	}

	protected void RefreshBarPercent(bool isStart = false)
	{
		bool keyEnable = GetKeyEnable();
		RefreshIcon(keyEnable);
		RefreshExtraEffectOnKeyEnable(keyEnable);
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}

	protected void RefreshIcon(bool bEnable)
	{
		if (NeedRefreshIconOnKeyEnable)
		{
			string icon = Config.IconPath;
			if (bEnable && !string.IsNullOrEmpty(Config.EnableIconPath))
			{
				icon = Config.EnableIconPath;
			}
			IconHandle.SetIcon(icon);
		}
	}

	protected void RefreshExtraEffectOnKeyEnable(bool bEnable)
	{
		if (NeedExtraEffectOnKeyEnable && ExtraEffectActive != bEnable)
		{
			ExtraEffectActive = bEnable;
			((UUIItem)GetUiNiagara(3)).SetUIActive(bEnable);
		}
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	protected override void OnKeyEnableChanged()
	{
		RefreshBarPercent();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
		if (StartEffectFinishTime > 0.0 && StartEffectFinishTime <= Time.Instance.Now)
		{
			((UUIItem)GetUiNiagara(2)).SetUIActive(false);
			StartEffectFinishTime = 0.0;
		}
		if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
		{
			RefreshBuff();
		}
		if (Buff != null)
		{
			IconHandle.PlayEndAnim(Buff.GetRemainDuration() < Config.ExtraFloatParams[0]);
		}
	}

	public override void ReplaceFullEffect(UNiagaraSystem niagara)
	{
		BarItem.ReplaceFullEffect(niagara);
	}
}
