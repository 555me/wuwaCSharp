using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Forging.View;

public class WeaponAttributeView : UiPanelBase
{
	public class StarItem : UiPanelBase, IGridProxy<EStartState>
	{
		public class EStarItemComponents
		{
			public const int ImgStarOn = 0;

			public const int ImgStarOff = 1;

			public const int ImgStarNext = 2;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCreateByActorAsync_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public StarItem _003C_003E4__this;

			public AActor actor;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				StarItem starItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = starItem.CreateByActorAsync(actor, null, false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByActorAsync_003Ed__19>(ref val2, ref this);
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
		private struct _003CCreateThenShowByActorAsync_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public StarItem _003C_003E4__this;

			public AActor actor;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				StarItem starItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = starItem.CreateThenShowByActorAsync(actor, null, false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShowByActorAsync_003Ed__18>(ref val2, ref this);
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

		public IScrollViewDelegate<IGridProxy<EStartState>, EStartState>? ScrollViewDelegate { get; set; }

		public int GridIndex { get; set; }

		public int DisplayIndex { get; set; }

		public void Refresh(EStartState data, bool isSelected, int gridIndex)
		{
			if (data == EStartState.ON)
			{
				((UUIItem)GetSprite(0)).SetUIActive(true);
				((UUIItem)GetSprite(1)).SetUIActive(false);
			}
			else
			{
				((UUIItem)GetSprite(0)).SetUIActive(false);
				((UUIItem)GetSprite(1)).SetUIActive(true);
			}
		}

		public void Clear()
		{
		}

		public void OnSelected(bool fireEvent)
		{
		}

		public void OnDeselected(bool fireEvent)
		{
		}

		public void CreateThenShowByActor(AActor actor)
		{
			CreateThenShowByActor(actor, null);
		}

		[AsyncStateMachine(typeof(_003CCreateThenShowByActorAsync_003Ed__18))]
		public UniTask CreateThenShowByActorAsync(AActor actor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003CCreateThenShowByActorAsync_003Ed__18 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.actor = actor;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003CCreateThenShowByActorAsync_003Ed__18>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003CCreateByActorAsync_003Ed__19))]
		public UniTask CreateByActorAsync(AActor actor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003CCreateByActorAsync_003Ed__19 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.actor = actor;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003CCreateByActorAsync_003Ed__19>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		public object GetKey(EStartState data, int gridIndex)
		{
			return data;
		}

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUISprite));
			num2++;
			span[num2] = (1, typeof(UUISprite));
			num2++;
			span[num2] = (2, typeof(UUISprite));
			ComponentRegisterInfos = list;
			BtnBindInfo = new List<(int, Delegate)>();
		}

		protected override void OnStart()
		{
			((UUIItem)GetSprite(2)).SetUIActive(false);
		}

		public void SetState(bool isOn)
		{
		}
	}

	private class EWeaponAttributeComponents
	{
		public const int TxtSkillGrade = 0;

		public const int TxtSkillName = 1;

		public const int TxtLevel = 2;

		public const int PnlStar = 3;

		public const int PnlAttr = 4;

		public const int FirstAttributeItem = 5;

		public const int SecondAttributeItem = 6;
	}

	private Nullable WeaponConfig;

	private Nullable WeaponBreachConfig;

	private GenericLayout<StarItem, EStartState>? StarView;

	private AttributeItemInternal? FirstAttributeComponent;

	private AttributeItemInternal? SecondAttributeComponent;

	private const int CurrentLevel = 1;

	private const int CurrentBreach = 0;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		if (FirstAttributeComponent == null)
		{
			FirstAttributeComponent = new AttributeItemInternal();
			FirstAttributeComponent.CreateThenShowByActor(((UActorComponent)GetItem(5)).GetOwner());
		}
		if (SecondAttributeComponent == null)
		{
			SecondAttributeComponent = new AttributeItemInternal();
			SecondAttributeComponent.CreateThenShowByActor(((UActorComponent)GetItem(6)).GetOwner());
		}
		StarView = new GenericLayout<StarItem, EStartState>((UUILayoutBase)(object)GetHorizontalLayout(3), InitStarItem);
		TArray<UUIItem> attachUIChildren = StarView.GetRootUiItem().GetAttachUIChildren();
		for (int i = 0; i < attachUIChildren.Num(); i++)
		{
			attachUIChildren.Get(i).SetUIActive(false);
		}
	}

	private StarItem InitStarItem()
	{
		return new StarItem();
	}

	private void RefreshSkillNameText()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		WeaponConfig instance = global::WeaponConfig.Instance;
		WeaponConf value = WeaponConfig.Value;
		Nullable weaponResonanceConfig = instance.GetWeaponResonanceConfig(value.ResonId, 1);
		if (weaponResonanceConfig.HasValue)
		{
			UUIText? text = GetText(1);
			WeaponReson value2 = weaponResonanceConfig.Value;
			text.ShowTextNew(value2.Name);
		}
	}

	private void RefreshStar()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		WeaponModel instance = WeaponModel.Instance;
		WeaponConf value = WeaponConfig.Value;
		List<EStartState> data = new List<EStartState>(instance.GetWeaponBreachMaxLevel(value.BreachId));
		StarView.RefreshByData(data);
	}

	private void RefreshWeaponLevel()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		WeaponBreach value = WeaponBreachConfig.Value;
		int levelLimit = value.LevelLimit;
		LguiUtil.Instance.SetLocalText(GetText(2), "ForgingWeaponLevel", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, levelLimit }));
	}

	private void RefreshWeaponAttribute()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		AttributeItemInternal? firstAttributeComponent = FirstAttributeComponent;
		WeaponConf value = WeaponConfig.Value;
		ConfigPropValue value2 = value.FirstPropId.Value;
		int id = value2.Id;
		value = WeaponConfig.Value;
		value2 = value.FirstPropId.Value;
		firstAttributeComponent.UpdateParam(id, value2.IsRatio);
		WeaponModel instance = WeaponModel.Instance;
		value = WeaponConfig.Value;
		int firstCurve = value.FirstCurve;
		value = WeaponConfig.Value;
		value2 = value.FirstPropId.Value;
		float curveValue = instance.GetCurveValue(firstCurve, value2.Value, 1, 0);
		FirstAttributeComponent.SetCurrentValue(curveValue);
		AttributeItemInternal? secondAttributeComponent = SecondAttributeComponent;
		value = WeaponConfig.Value;
		value2 = value.SecondPropId.Value;
		int id2 = value2.Id;
		value = WeaponConfig.Value;
		value2 = value.SecondPropId.Value;
		secondAttributeComponent.UpdateParam(id2, value2.IsRatio);
		WeaponModel instance2 = WeaponModel.Instance;
		value = WeaponConfig.Value;
		int secondCurve = value.SecondCurve;
		value = WeaponConfig.Value;
		value2 = value.SecondPropId.Value;
		float curveValue2 = instance2.GetCurveValue(secondCurve, value2.Value, 1, 0);
		SecondAttributeComponent.SetCurrentValue(curveValue2);
		LguiUtil.Instance.SetLocalText(GetText(0), "WeaponResonanceItemLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>("1"));
	}

	public void RefreshTips(IWeaponForgingData data)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(data.ItemId);
		WeaponConfig instance = global::WeaponConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		WeaponConfig = instance.GetWeaponConfigByItemId(value.ItemId);
		WeaponConfig instance2 = global::WeaponConfig.Instance;
		WeaponConf value2 = WeaponConfig.Value;
		WeaponBreachConfig = instance2.GetWeaponBreach(value2.BreachId, 1);
		RefreshSkillNameText();
		RefreshWeaponLevel();
		RefreshStar();
		RefreshWeaponAttribute();
	}
}
