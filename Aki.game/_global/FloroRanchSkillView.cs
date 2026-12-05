using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchSkillView : UiViewBase
{
	private class EComponents
	{
		public const int SpineRole = 2;

		public const int LayoutSkillCard = 4;

		public const int ItemSkillCard = 5;

		public const int ButtonConfirm = 6;

		public const int ButtonClose = 7;

		public const int ItemTip = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchSkillView _003C_003E4__this;

		private FloroRanchActivityData _003CactivityData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchSkillView floroRanchSkillView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0231;
					}
					floroRanchSkillView.ResolveOpenParam();
					UUIButtonComponent? button = floroRanchSkillView.GetButton(6);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(floroRanchSkillView.CanSelect);
					}
					int playerGender = (int)PlayerInfoModel.Instance.GetPlayerGender();
					_003CactivityData_003E5__2 = FloroRanchModel.Instance.GetActivityData(floroRanchSkillView.ActivityDataType);
					FloroRanchActivity floroRanchParamConfig = _003CactivityData_003E5__2.GetFloroRanchParamConfig();
					string[] array = floroRanchParamConfig.Spine();
					string[] array2 = floroRanchParamConfig.SpineSkeletonData();
					int num2 = ((playerGender >= 0 && playerGender < array.Length && playerGender < array2.Length) ? playerGender : 0);
					string atlasPath = array[num2];
					string skeletonPath = array2[num2];
					val2 = floroRanchSkillView.SetSpineAssetByPath(atlasPath, skeletonPath, floroRanchSkillView.GetSpine(2));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				bool flag = _003CactivityData_003E5__2.ActivityDataType == EFloroRanchActivityDataType.Weekly;
				float num3 = 0.96f * (flag ? 0.255f : 1f);
				UActorComponent componentByClass = ((UActorComponent)floroRanchSkillView.GetSpine(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				((USceneComponent)((componentByClass is UUIItem) ? componentByClass : null)).SetRelativeScale3D(new FVector(num3, num3, num3));
				USpineSkeletonAnimationComponent? spine = floroRanchSkillView.GetSpine(2);
				if (spine != null)
				{
					spine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				}
				floroRanchSkillView.SkillLayout = new GenericLayout<FloroRanchSkillCardItem, FloroRanchSkillData>((UUILayoutBase)(object)floroRanchSkillView.GetHorizontalLayout(4), floroRanchSkillView.CreateSkillCard);
				List<FloroRanchSkillData> floroRanchSkillDataList = FloroRanchModel.Instance.GetFloroRanchSkillDataList();
				val2 = floroRanchSkillView.SkillLayout.RefreshByDataAsync(floroRanchSkillDataList, playGridAnim: true);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0231;
				IL_0231:
				val.GetResult();
				int player = LocalStorage.GetPlayer(FloroRanchModel.Instance.GetSkillStorageKeyByActivityType(floroRanchSkillView.ActivityDataType), 0);
				if (player != 0)
				{
					floroRanchSkillView.SelectedSkillId = player;
					floroRanchSkillView.SkillLayout.SelectGridProxyByKey(player);
				}
				UUIItem? item = floroRanchSkillView.GetItem(8);
				if (item != null)
				{
					item.SetUIActive(!floroRanchSkillView.CanSelect);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactivityData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactivityData_003E5__2 = null;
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

	private int SelectedSkillId;

	private EFloroRanchActivityDataType ActivityDataType;

	private bool CanSelect;

	private GenericLayout<FloroRanchSkillCardItem, FloroRanchSkillData>? SkillLayout;

	public FloroRanchSkillView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnConfirmBtnClick));
		num++;
		span2[num] = (7, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResolveOpenParam()
	{
		if (OpenParam is bool canSelect)
		{
			CanSelect = canSelect;
			ActivityDataType = EFloroRanchActivityDataType.Normal;
		}
		else if (OpenParam is FloroRanchSkillViewParam floroRanchSkillViewParam)
		{
			CanSelect = floroRanchSkillViewParam.CanSelect;
			ActivityDataType = floroRanchSkillViewParam.ActivityDataType;
		}
		else
		{
			CanSelect = false;
			ActivityDataType = EFloroRanchActivityDataType.Normal;
		}
	}

	private bool OnCanExecuteChange(int skillId)
	{
		return SelectedSkillId != skillId;
	}

	private void OnToggleCallback(int skillId)
	{
		SelectedSkillId = skillId;
		SkillLayout.SelectGridProxyByKey(skillId);
	}

	private FloroRanchSkillCardItem CreateSkillCard()
	{
		return new FloroRanchSkillCardItem
		{
			OnCanExecuteChangeFunc = OnCanExecuteChange,
			OnToggleCallBack = OnToggleCallback,
			CanSelect = CanSelect,
			ActivityDataType = ActivityDataType
		};
	}

	private void OnConfirmBtnClick()
	{
		LocalStorage.SetPlayer(FloroRanchModel.Instance.GetSkillStorageKeyByActivityType(ActivityDataType), SelectedSkillId);
		FloroRanchModel.Instance.GetActivityData(ActivityDataType).SaveSkillRedDot();
		EventSystem.Instance.Emit(EEventName.FloroRanchSkillChange, ActivityDataType, SelectedSkillId);
		CloseMe();
	}

	private void OnCloseBtnClick()
	{
		FloroRanchModel.Instance.GetActivityData(ActivityDataType).SaveSkillRedDot();
		EventSystem.Instance.Emit(EEventName.FloroRanchSkillRedDotRefresh, ActivityDataType);
		CloseMe();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "SkillCard")
		{
			if (configParams.Length < 2)
			{
				return null;
			}
			int index = int.Parse(configParams[1]);
			UUIItem val = SkillLayout?.GetItemByIndex(index);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
