using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Menu;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolVolumeSwitchItem : SyncGridProxyAbstract<EFunction>
{
	private class EComponents
	{
		public const int Title = 0;

		public const int Value = 1;

		public const int LeftButton = 2;

		public const int RightButton = 3;

		public const int DetailItem = 4;

		public const int DetailText = 5;

		public const int DetailSprite = 6;

		public const int RecommendIcon = 7;

		public const int DetailToggleTransition = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDetailSprite_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuData menuData;

		public SolarSchoolVolumeSwitchItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVolumeSwitchItem solarSchoolVolumeSwitchItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					(string, string) detailSpritePath = menuData.GetDetailSpritePath();
					string item = detailSpritePath.Item1;
					string item2 = detailSpritePath.Item2;
					string path = (menuData.GetEnable() ? item : item2);
					solarSchoolVolumeSwitchItem.SetSpriteByPath(path, solarSchoolVolumeSwitchItem.GetSprite(6), setSize: false);
					UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition = solarSchoolVolumeSwitchItem.GetUiExtendToggleSpriteTransition(8);
					EToggleTransitionState[] array = new EToggleTransitionState[9];
					RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E.A9707FC4F04497C62D560AEB95D584BE36D387441EA528D9E4A38C0A5750D0F2));
					UniTask val = solarSchoolVolumeSwitchItem.SetExtendToggleSpriteTransitionByStateList(path, uiExtendToggleSpriteTransition, array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDetailSprite_003Ed__8>(ref val2, ref this);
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

	private EFunction FunctionId;

	private UUIExtendToggle? DetailToggle;

	private bool IsDetailVisible;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggleSpriteTransition));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnLeftClick));
		num++;
		span2[num] = (3, new Action(OnRightClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		DetailToggle = (UUIExtendToggle?)(object)((componentByClass is UUIExtendToggle) ? componentByClass : null);
		UUIExtendToggle? detailToggle = DetailToggle;
		if (detailToggle != null)
		{
			detailToggle.SetToggleGroup((AActor)null);
		}
		UUIExtendToggle? detailToggle2 = DetailToggle;
		if (detailToggle2 != null)
		{
			detailToggle2.SetToggleStateForce((EToggleState)0, false, true, false);
		}
		UUIExtendToggle? detailToggle3 = DetailToggle;
		if (detailToggle3 != null)
		{
			detailToggle3.CanExecuteChange.Bind((Func<bool>)OnDetailClicked);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? detailToggle = DetailToggle;
		if (detailToggle != null)
		{
			((FScriptDelegate)detailToggle.CanExecuteChange).Unbind();
		}
		DetailToggle = null;
	}

	public override void Refresh(EFunction functionId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		FunctionId = functionId;
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId((int)functionId);
		if (menuConfigByFunctionId.HasValue)
		{
			MenuData menuData = new MenuData(menuConfigByFunctionId.Value);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), menuData.FunctionName);
			if (menuData.HasDetailText())
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(5), menuData.GetDetailTextId());
			}
			else
			{
				IsDetailVisible = false;
			}
			int currentIndex = GetCurrentIndex(menuData);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), menuData.OptionsNameList[currentIndex]);
			((UUISelectableComponent)GetButton(2)).SetSelfInteractive(currentIndex > 0);
			((UUISelectableComponent)GetButton(3)).SetSelfInteractive(currentIndex < menuData.OptionsValueList.Count - 1);
			GetItem(4).SetUIActive(IsDetailVisible);
			UUIExtendToggle? detailToggle = DetailToggle;
			if (detailToggle != null)
			{
				detailToggle.SetToggleStateForce((EToggleState)0, false, true, false);
			}
			((UUIItem)GetSprite(7)).SetUIActive(menuData.IsRecommendIndex(currentIndex));
			((UUIItem)GetSprite(6)).SetUIActive(menuData.ShowHelpBtn());
			UniTaskExtensions.Forget(RefreshDetailSprite(menuData));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshDetailSprite_003Ed__8))]
	private UniTask RefreshDetailSprite(MenuData menuData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDetailSprite_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.menuData = menuData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDetailSprite_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool OnDetailClicked()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId((int)FunctionId);
		if (!menuConfigByFunctionId.HasValue)
		{
			return false;
		}
		MenuData menuData = new MenuData(menuConfigByFunctionId.Value);
		IsDetailVisible = !IsDetailVisible && menuData.HasDetailText();
		GetItem(4).SetUIActive(IsDetailVisible);
		return false;
	}

	private int GetCurrentIndex(MenuData menuData)
	{
		int currentValueSafely = GameSettingsManager.Instance.GetCurrentValueSafely(FunctionId, menuData.OptionsDefault);
		for (int i = 0; i < menuData.OptionsValueList.Count; i++)
		{
			if (menuData.OptionsValueList[i] == currentValueSafely)
			{
				return i;
			}
		}
		for (int j = 0; j < menuData.OptionsValueList.Count; j++)
		{
			if (menuData.OptionsValueList[j] == menuData.OptionsDefault)
			{
				return j;
			}
		}
		return 0;
	}

	private void OnLeftClick()
	{
		ChangeValue(-1);
	}

	private void OnRightClick()
	{
		ChangeValue(1);
	}

	private void ChangeValue(int direction)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId((int)FunctionId);
		if (menuConfigByFunctionId.HasValue)
		{
			MenuData menuData = new MenuData(menuConfigByFunctionId.Value);
			int num = GetCurrentIndex(menuData) + direction;
			if (num >= 0 && num < menuData.OptionsValueList.Count)
			{
				MenuController.Instance.HandleFireSaveMenuChange(menuData, menuData.OptionsValueList[num]);
				Refresh(FunctionId);
			}
		}
	}
}
