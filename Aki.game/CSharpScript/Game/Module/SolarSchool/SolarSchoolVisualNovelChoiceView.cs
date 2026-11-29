using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelChoiceView : SolarSchoolHideHudViewBase
{
	private static class EComponents
	{
		public const int CharacterSpineItem = 0;

		public const int QuestionText = 1;

		public const int ChoiceLayout = 2;

		public const int ChoiceTemplateItem = 3;

		public const int RoleShadowTexture = 4;

		public const int TexRoleShadowLight = 5;

		public const int PnlBg = 6;

		public const int ReviewButton = 7;

		public const int MenuButton = 8;

		public const int PnlSpineM = 9;

		public const int PnlSpineF = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelChoiceView _003C_003E4__this;

		private SolarSchoolVisualNovelChoiceViewParam _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Expected Obj, but got Unknown
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelChoiceView solarSchoolVisualNovelChoiceView = _003C_003E4__this;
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
						goto IL_027c;
					}
					_003Cparam_003E5__2 = (SolarSchoolVisualNovelChoiceViewParam)solarSchoolVisualNovelChoiceView.OpenParam;
					solarSchoolVisualNovelChoiceView.Context = _003Cparam_003E5__2.Context;
					solarSchoolVisualNovelChoiceView.ChoiceSelected = _003Cparam_003E5__2.OnChoiceSelected;
					solarSchoolVisualNovelChoiceView.CanSelect = _003Cparam_003E5__2.CanSelect;
					solarSchoolVisualNovelChoiceView.SetButtonUiActive(7, solarSchoolVisualNovelChoiceView.Context.ReviewButtonVisible);
					solarSchoolVisualNovelChoiceView.SetButtonUiActive(8, solarSchoolVisualNovelChoiceView.Context.MenuButtonVisible);
					AActor owner = ((UActorComponent)solarSchoolVisualNovelChoiceView.GetItem(0)).GetOwner();
					bool flag = SolarSchoolGamePlayModel.Instance.GetPlayerGender() == EPlayerGender.Male;
					UUIItem? item = solarSchoolVisualNovelChoiceView.GetItem(0);
					item.SetUIParent(solarSchoolVisualNovelChoiceView.GetItem(flag ? 9 : 10), false);
					item.SetAnchorOffsetX(0f);
					item.SetAnchorOffsetY(0f);
					solarSchoolVisualNovelChoiceView.CharacterSpineItem = new SolarSchoolCharacterSpineItem();
					solarSchoolVisualNovelChoiceView.CharacterSpineItem.SetAssetCache(_003Cparam_003E5__2.Context.Assets);
					val2 = solarSchoolVisualNovelChoiceView.CharacterSpineItem.CreateByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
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
				UUILayoutBase layoutBase = solarSchoolVisualNovelChoiceView.GetLayoutBase(2);
				AUIBaseActor gridActor = (AUIBaseActor)((UActorComponent)solarSchoolVisualNovelChoiceView.GetItem(3)).GetOwner();
				solarSchoolVisualNovelChoiceView.ChoiceLayout = new GenericLayout<SolarSchoolVisualNovelChoiceItem, VisualNovelChoiceOption>(layoutBase, solarSchoolVisualNovelChoiceView.CreateChoiceItem, gridActor);
				solarSchoolVisualNovelChoiceView.SetRoleShadowTextures();
				LguiUtil.Instance.SetLocalTextNew(solarSchoolVisualNovelChoiceView.GetText(1), _003Cparam_003E5__2.ChoiceData.QuestionTextKey);
				int roleSpineIdByScene = SolarSchoolUtils.GetRoleSpineIdByScene(ESolarSchoolSpineScene.ChoiceEnter);
				UniTask<bool> val3 = solarSchoolVisualNovelChoiceView.CharacterSpineItem.ShowByRoleSpineAsync(roleSpineIdByScene);
				UniTask val4 = solarSchoolVisualNovelChoiceView.ChoiceLayout.RefreshByDataAsync(_003Cparam_003E5__2.ChoiceData.Options, playGridAnim: true);
				val2 = UniTask.WhenAll(new UniTask[2]
				{
					val3.AsUniTask(),
					val4
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_027c;
				IL_027c:
				val.GetResult();
				solarSchoolVisualNovelChoiceView.SetPlaybackRate(_003Cparam_003E5__2.Context.PlaybackRate);
				solarSchoolVisualNovelChoiceView.SetPaused(_003Cparam_003E5__2.Context.IsPaused);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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

	private const string MALE_ROLE_SHADOW_LIGHT_RESOURCE_ID = "TexRoleShadowLight_Male";

	private const string FEMALE_ROLE_SHADOW_LIGHT_RESOURCE_ID = "TexRoleShadowLight_Female";

	private const string MALE_ROLE_SHADOW_MASK_RESOURCE_ID = "TexRoleShadowMask_Male";

	private const string FEMALE_ROLE_SHADOW_MASK_RESOURCE_ID = "TexRoleShadowMask_Female";

	private GenericLayout<SolarSchoolVisualNovelChoiceItem, VisualNovelChoiceOption>? ChoiceLayout;

	private SolarSchoolCharacterSpineItem? CharacterSpineItem;

	private VisualNovelContext? Context;

	private Func<bool>? CanSelect;

	private float PlaybackRate = 1f;

	private bool IsPaused;

	public event Action<int>? ChoiceSelected;

	public SolarSchoolVisualNovelChoiceView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILayoutBase));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIRenderableMask));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnReviewButtonClicked));
		num++;
		span2[num] = (8, new Action(OnMenuButtonClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		Context = null;
		ChoiceSelected = null;
		ChoiceLayout = null;
		CharacterSpineItem = null;
		CanSelect = null;
		PlaybackRate = 1f;
		IsPaused = false;
	}

	public void SetPaused(bool paused)
	{
		IsPaused = paused;
		CharacterSpineItem?.Character?.SetPaused(paused);
	}

	public void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = Math.Max(playbackRate, 0.01f);
		CharacterSpineItem?.Character?.SetPlaybackRate(PlaybackRate);
	}

	private SolarSchoolVisualNovelChoiceItem CreateChoiceItem()
	{
		return new SolarSchoolVisualNovelChoiceItem
		{
			ChoiceSelected = OnChoiceSelected,
			CanSelect = CanSelectChoice
		};
	}

	private void SetRoleShadowTextures()
	{
		bool flag = SolarSchoolGamePlayModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		SetRoleShadowLightTexture(flag ? "TexRoleShadowLight_Male" : "TexRoleShadowLight_Female");
		SetRoleShadowMaskTexture(flag ? "TexRoleShadowMask_Male" : "TexRoleShadowMask_Female");
	}

	private void SetRoleShadowLightTexture(string resourceId)
	{
		UUITexture texture = GetTexture(5);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureShowUntilLoaded(resourcePath, texture);
	}

	private void SetRoleShadowMaskTexture(string resourceId)
	{
		UUIRenderableMask renderableMask = GetRenderableMask(6);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetRenderableMaskTextureByPath(resourcePath, renderableMask);
	}

	private void OnChoiceSelected(int optionIndex)
	{
		if (CanSelectChoice())
		{
			ChoiceSelected?.Invoke(optionIndex);
		}
	}

	private bool CanSelectChoice()
	{
		if (!IsPaused)
		{
			return CanSelect?.Invoke() ?? false;
		}
		return false;
	}

	private void OnReviewButtonClicked()
	{
		if (Context != null && CanSelectChoice())
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolVisualNovelReviewView, Context);
		}
	}

	private void OnMenuButtonClicked()
	{
		if (Context != null && CanSelectChoice())
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolSettingView, new SolarSchoolSettingViewParam
			{
				HideLimitTimeRewardButton = true,
				HideNormalRewardButton = true,
				HideGalleryButton = true
			});
		}
	}
}
