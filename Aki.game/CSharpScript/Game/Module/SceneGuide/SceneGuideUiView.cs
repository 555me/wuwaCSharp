using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SceneGuide;

public class SceneGuideUiView : SceneUiView
{
	private enum EComponents
	{
		PnlIconList,
		PnlIconItem,
		TxtDialogue,
		TxtDebug
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneGuideUiView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Expected Obj, but got Unknown
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneGuideUiView sceneGuideUiView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fc;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015a;
				}
				sceneGuideUiView.CanRefresh = false;
				sceneGuideUiView.RefreshVersion++;
				sceneGuideUiView.UnregisterInputEvent();
				sceneGuideUiView.DesktopKeyItem?.SetActive(visibility: false);
				UUIItem? iconTemplate = sceneGuideUiView.IconTemplate;
				if (iconTemplate != null)
				{
					iconTemplate.SetUIActive(false);
				}
				GenericLayout<SceneGuideKeyIconItem, SceneGuideIconData>? iconLayout = sceneGuideUiView.IconLayout;
				if (iconLayout != null && iconLayout.IsLock)
				{
					UniTaskCompletionSource completion = new UniTaskCompletionSource();
					sceneGuideUiView.IconLayout.RefreshByData(Array.Empty<SceneGuideIconData>(), () =>
					{
						completion.TrySetResult();
					});
					UniTask task = completion.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00fc;
				}
				goto end_IL_000e;
				IL_00fc:
				val.GetResult();
				YieldAwaitable val3 = UniTask.Yield();
				val2 = val3.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__15>(ref val2, ref this);
					return;
				}
				goto IL_015a;
				IL_015a:
				val2.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneGuideUiView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneGuideUiView sceneGuideUiView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019e;
				}
				UUIHorizontalLayout horizontalLayout = sceneGuideUiView.GetHorizontalLayout(0);
				sceneGuideUiView.IconTemplate = sceneGuideUiView.GetItem(1);
				UUIItem? iconTemplate = sceneGuideUiView.IconTemplate;
				AActor obj = ((iconTemplate != null) ? ((UActorComponent)iconTemplate).GetOwner() : null);
				AUIBaseActor val2 = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				ULGUIComponentsRegistry componentsRegistry = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val2);
				AActor val3 = ((componentsRegistry != null && componentsRegistry.Components.Num() >= 2) ? componentsRegistry.Components.Get(0) : null);
				object templateSprite;
				if (componentsRegistry == null || componentsRegistry.Components.Num() < 2)
				{
					templateSprite = null;
				}
				else
				{
					AActor val4 = componentsRegistry.Components.Get(1);
					UActorComponent obj2 = ((val4 != null) ? val4.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISprite.StaticClass())) : null);
					templateSprite = ((obj2 is UUISprite) ? obj2 : null);
				}
				sceneGuideUiView.TemplateSprite = (UUISprite?)templateSprite;
				if (horizontalLayout != null && val2 != null && ((val3 != null) ? val3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null) != null && sceneGuideUiView.TemplateSprite != null)
				{
					sceneGuideUiView.IconLayout = new GenericLayout<SceneGuideKeyIconItem, SceneGuideIconData>((UUILayoutBase)(object)horizontalLayout, sceneGuideUiView.CreateKeyIconItem, val2);
					sceneGuideUiView.DesktopKeyItem = new SceneGuideInputMultiKeyItem();
					UUIText? text = sceneGuideUiView.GetText(3);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(false);
					}
					UniTask val5 = sceneGuideUiView.DesktopKeyItem.CreateByActorAsync(val3);
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_019e;
				}
				Log.Instance.Error((ELogModule)167, (ELogAuthor)75, "[SceneGuideUiView]图标布局或嵌套模板缺失", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_019e:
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

	private SceneGuideOpenParam? Param;

	private GenericLayout<SceneGuideKeyIconItem, SceneGuideIconData>? IconLayout;

	private readonly SceneGuideKeyIconResolver IconResolver = new SceneGuideKeyIconResolver();

	private readonly List<SceneGuideIconData> IconDataList = new List<SceneGuideIconData>();

	private readonly SceneGuideScaleDriver ScaleDriver = new SceneGuideScaleDriver();

	private SceneGuideInputMultiKeyItem? DesktopKeyItem;

	private UUIItem? IconTemplate;

	private UUISprite? TemplateSprite;

	private int RefreshVersion;

	private bool CanRefresh;

	private bool EventRegistered;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SceneGuideOpenParam param = (Param = SceneGuideOpenParam.Parse(GetOpenParamMap()));
		CanRefresh = true;
		RefreshText();
		RefreshIconList();
		RegisterInputEvent();
		ScaleDriver.Start(RootItem, param);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__15))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		UnregisterInputEvent();
		ScaleDriver.Stop();
	}

	protected override void OnBeforeDestroy()
	{
		CanRefresh = false;
		RefreshVersion++;
		UnregisterInputEvent();
		ScaleDriver.Stop();
		IconLayout?.ClearChildren();
		IconLayout = null;
		DesktopKeyItem = null;
		IconTemplate = null;
		TemplateSprite = null;
	}

	private SceneGuideKeyIconItem CreateKeyIconItem()
	{
		return new SceneGuideKeyIconItem();
	}

	private void RefreshText()
	{
		UUIText text = GetText(2);
		if (text == null)
		{
			Log.Instance.Warn((ELogModule)167, (ELogAuthor)75, "[SceneGuideUiView]文本组件缺失", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string text2 = Param?.TidText ?? string.Empty;
		if (string.IsNullOrEmpty(text2))
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		string text3 = Param?.EdTidText;
		if (!string.IsNullOrEmpty(text3) && ConfigMultiTextLang.GetLocalTextNew(text2, (string)null) == null)
		{
			text.Clear();
			text.SetText(text3, true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, text2);
		}
	}

	private void RefreshIconList()
	{
		GenericLayout<SceneGuideKeyIconItem, SceneGuideIconData> layout = IconLayout;
		if (!CanRefresh || layout == null || Param == null || DesktopKeyItem == null)
		{
			return;
		}
		int version = ++RefreshVersion;
		IconResolver.Resolve(Param, IconDataList);
		SceneGuideIconData[] data = IconDataList.ToArray();
		UUIItem? iconTemplate = IconTemplate;
		if (iconTemplate != null)
		{
			iconTemplate.SetUIActive(false);
		}
		DesktopKeyItem.SetActive(visibility: false);
		if (Info.Instance.IsInTouch())
		{
			layout.RefreshByData(data);
			return;
		}
		layout.RefreshByData(Array.Empty<SceneGuideIconData>(), () =>
		{
			if (CanRefresh && version == RefreshVersion && layout == IconLayout && IsShowOrShowing && !WaitToDestroy && !IsDestroyOrDestroying && !Info.Instance.IsInTouch())
			{
				UUIItem? iconTemplate2 = IconTemplate;
				if (iconTemplate2 != null && ((UnrealObject)iconTemplate2).IsValid())
				{
					UUISprite? templateSprite = TemplateSprite;
					if (templateSprite != null && ((UnrealObject)templateSprite).IsValid() && DesktopKeyItem != null && data.Length != 0)
					{
						((UUIItem)TemplateSprite).SetUIActive(false);
						DesktopKeyItem.RefreshKeys(data[0].KeyName, (data.Length > 1) ? data[1].KeyName : null, data.Length > 1 && data[1].IsCombinationContinuation);
						DesktopKeyItem.SetActive(visibility: true);
						IconTemplate.SetUIActive(true);
					}
				}
			}
		});
	}

	private void RegisterInputEvent()
	{
		if (!EventRegistered)
		{
			EventRegistered = true;
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
			EventSystem.Instance.Add(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnActionOrAxisKeyChanged));
			EventSystem.Instance.Add(EEventName.OnAxisKeyChanged, (Delegate)new Action<string>(OnActionOrAxisKeyChanged));
		}
	}

	private void UnregisterInputEvent()
	{
		if (EventRegistered)
		{
			EventRegistered = false;
			EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
			EventSystem.Instance.Remove(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnActionOrAxisKeyChanged));
			EventSystem.Instance.Remove(EEventName.OnAxisKeyChanged, (Delegate)new Action<string>(OnActionOrAxisKeyChanged));
		}
	}

	private void OnInputControllerChange(EInputControllerType oldType, EInputControllerType newType)
	{
		RefreshIconList();
	}

	private void OnActionOrAxisKeyChanged(string actionOrAxisName)
	{
		RefreshIconList();
	}
}
