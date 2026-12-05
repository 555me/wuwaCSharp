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

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolExamView(UiViewInfo viewInfo) : SolarSchoolHideHudViewBase(viewInfo)
{
	private class EComponents
	{
		public const int SpineItem = 0;

		public const int TxtQuestion = 1;

		public const int PnlPic = 2;

		public const int TexPic = 3;

		public const int OptionLayout = 4;

		public const int OptionItem = 5;

		public const int TexRoleShadow = 6;

		public const int TexRoleShadowLight = 7;

		public const int PnlBg = 8;

		public const int PnlSpineM = 9;

		public const int PnlSpineF = 10;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CShowResult_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass13_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.ShowSelfSpineAsync(obj.success ? ESolarSchoolSpineScene.ChoiceCorrect : ESolarSchoolSpineScene.ChoiceFail);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CShowResult_003Eb__0_003Ed>(ref val2, ref this);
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

		public SolarSchoolExamView _003C_003E4__this;

		public bool success;

		[AsyncStateMachine(typeof(_003C_003CShowResult_003Eb__0_003Ed))]
		internal UniTask _003CShowResult_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CShowResult_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CShowResult_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal void _003CShowResult_003Eb__1(float _)
		{
			_003C_003E4__this.ResultTimer = null;
			_003C_003E4__this.Handler?.OnResultConfirmed();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolExamView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolExamView solarSchoolExamView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0105;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0165;
				}
				UUIItem? item = solarSchoolExamView.GetItem(0);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				UniTask val3;
				if (val2 != null)
				{
					bool flag = SolarSchoolGamePlayModel.Instance.GetPlayerGender() == EPlayerGender.Male;
					UUIItem? item2 = solarSchoolExamView.GetItem(0);
					item2.SetUIParent(solarSchoolExamView.GetItem(flag ? 9 : 10), false);
					item2.SetAnchorOffsetX(0f);
					item2.SetAnchorOffsetY(0f);
					solarSchoolExamView.SpineItem = new SolarSchoolCharacterSpineItem();
					val3 = solarSchoolExamView.SpineItem.CreateByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0105;
				}
				Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Exam] 考试界面缺少 SpineItem 组件", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0165:
				val.GetResult();
				goto end_IL_000e;
				IL_0105:
				val.GetResult();
				val3 = solarSchoolExamView.ShowSelfSpineAsync(ESolarSchoolSpineScene.ChoiceEnter);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_0165;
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
	private struct _003CShowSelfSpineAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolExamView _003C_003E4__this;

		public ESolarSchoolSpineScene scene;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolExamView solarSchoolExamView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				if (solarSchoolExamView.SpineItem != null)
				{
					val = solarSchoolExamView.SpineItem.ShowByRoleSpineAsync(SolarSchoolUtils.GetRoleSpineIdByScene(scene)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowSelfSpineAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				goto end_IL_000e;
				IL_0083:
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

	private const string MaleRoleShadowLightResourceId = "TexRoleShadowLight_Male";

	private const string FemaleRoleShadowLightResourceId = "TexRoleShadowLight_Female";

	private const string MaleRoleShadowMaskResourceId = "TexRoleShadowMask_Male";

	private const string FemaleRoleShadowMaskResourceId = "TexRoleShadowMask_Female";

	private GenericLayout<SolarSchoolExamOptionItem, int>? OptionLayout;

	private SolarSchoolCharacterSpineItem? SpineItem;

	private ISolarSchoolExamViewHandler? Handler;

	private bool ChoiceInteractable = true;

	private TimerHandle? ResultTimer;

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIRenderableMask));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void ShowEvent(SolarSchoolExamEvent evt, IReadOnlyList<int> choiceIds)
	{
		ChoiceInteractable = true;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), evt.Desc);
		TrySetTextureByPath(evt.Image, GetTexture(3));
		OptionLayout.RefreshByData(choiceIds, null, playGridAnim: true);
	}

	public void ShowResult(bool success)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.success = success;
		int paramInt = SolarSchoolConfig.Instance.GetParamInt(SolarSchoolGamePlayModel.Instance.GetActivityId(), "ExamResultHoldDuration");
		ClearResultTimer();
		UniTaskExtensions.Forget(RunAsyncTask(new UiAsyncTask("SolarSchoolExamResultSpine", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass13_0._003C_003CShowResult_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass13_0._003C_003CShowResult_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass13_0._003C_003CShowResult_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		})));
		ResultTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.ResultTimer = null;
			CS_0024_003C_003E8__locals5._003C_003E4__this.Handler?.OnResultConfirmed();
		}), (float)paramInt, (Stat)null, (string)null, true, 1f);
	}

	private SolarSchoolExamOptionItem CreateOptionItem()
	{
		return new SolarSchoolExamOptionItem
		{
			OnClickChoiceBack = OnChoiceItemClicked,
			CanSelectFunc = () => ChoiceInteractable
		};
	}

	private void OnChoiceItemClicked(int gridIndex, int choiceId)
	{
		ChoiceInteractable = false;
		OptionLayout?.SelectGridProxy(gridIndex);
		OptionLayout?.GetLayoutItemByKey(choiceId)?.ShowCorrectness();
		Handler?.OnChoiceSelected(choiceId);
	}

	private void SetRoleShadowTextures()
	{
		bool flag = SolarSchoolGamePlayModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		SetRoleShadowLightTexture(flag ? "TexRoleShadowLight_Male" : "TexRoleShadowLight_Female");
		SetRoleShadowMaskTexture(flag ? "TexRoleShadowMask_Male" : "TexRoleShadowMask_Female");
	}

	private void SetRoleShadowLightTexture(string resourceId)
	{
		UUITexture texture = GetTexture(7);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureShowUntilLoaded(resourcePath, texture);
	}

	private void SetRoleShadowMaskTexture(string resourceId)
	{
		UUIRenderableMask renderableMask = GetRenderableMask(8);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetRenderableMaskTextureByPath(resourcePath, renderableMask);
	}

	private void ClearResultTimer()
	{
		if (ResultTimer != null)
		{
			ResultTimer.Remove();
			ResultTimer = null;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(4);
		Func<SolarSchoolExamOptionItem> gridProxyCreateFunction = CreateOptionItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		OptionLayout = new GenericLayout<SolarSchoolExamOptionItem, int>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		SetRoleShadowTextures();
		Handler = OpenParam as ISolarSchoolExamViewHandler;
		if (Handler != null)
		{
			Handler.OnViewReady(this);
		}
	}

	[AsyncStateMachine(typeof(_003CShowSelfSpineAsync_003Ed__22))]
	private UniTask ShowSelfSpineAsync(ESolarSchoolSpineScene scene)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowSelfSpineAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.scene = scene;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowSelfSpineAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		ClearResultTimer();
		SpineItem = null;
		Handler?.OnViewClosed();
		Handler = null;
	}
}
