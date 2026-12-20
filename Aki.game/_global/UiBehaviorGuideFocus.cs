using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class UiBehaviorGuideFocus : IUiBehavior
{
	private GuideStepInfo? GuideStepInfo;

	private string? FocusConfViewName;

	private string? RealViewName;

	private Nullable FocusConfig;

	private UiPanelBase? Owner;

	private UUIGuideMarkComponent? UiGuideMark;

	public UiBehaviorGuideFocus(UiPanelBase owner)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		UiPanelBase? owner2 = Owner;
		object obj;
		if (owner2 == null)
		{
			obj = null;
		}
		else
		{
			AActor? rootActor = owner2.GetRootActor();
			obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIGuideMarkComponent.StaticClass())) : null);
		}
		UiGuideMark = (UUIGuideMarkComponent?)((obj is UUIGuideMarkComponent) ? obj : null);
	}

	public void SetOwner(UiPanelBase owner)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		UiPanelBase? owner2 = Owner;
		object obj;
		if (owner2 == null)
		{
			obj = null;
		}
		else
		{
			AActor? rootActor = owner2.GetRootActor();
			obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIGuideMarkComponent.StaticClass())) : null);
		}
		UiGuideMark = (UUIGuideMarkComponent?)((obj is UUIGuideMarkComponent) ? obj : null);
	}

	public void SetParam(params object[] @params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		GuideStepInfo = @params[0] as GuideStepInfo;
		FocusConfig = (GuideFocusNew)GuideStepInfo.ViewData.ViewConf;
		if (GuideTestUtil.CheckIsGmTest(FocusConfig.Value))
		{
			GuideTestParam guideTestParams = GuideTestUtil.GuideTestParams;
			FocusConfViewName = guideTestParams.ViewName;
		}
		else
		{
			GuideFocusNew value = FocusConfig.Value;
			if (!string.IsNullOrEmpty(value.DynamicTabName))
			{
				value = FocusConfig.Value;
				FocusConfViewName = value.DynamicTabName;
			}
			else
			{
				value = FocusConfig.Value;
				FocusConfViewName = value.ViewName;
			}
		}
		UiPanelBase owner = Owner;
		if (owner is UiViewBase)
		{
			EUiViewName? eUiViewName = (owner as UiViewBase).ViewInfo?.Name;
			RealViewName = (eUiViewName.HasValue ? ((string)eUiViewName.GetValueOrDefault()) : null);
		}
		else if (owner is UiTabViewBase)
		{
			RealViewName = (owner as UiTabViewBase).GetViewName();
		}
		else if (GuideDefine.isCustomTabViewForGuide(owner))
		{
			RealViewName = ((GuideDefine.ICustomTabViewForGuide)owner).GetViewName();
		}
	}

	public UniTask OnUiCreateAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void OnUiStart()
	{
	}

	public void OnUiShow()
	{
		if (GuideStepInfo != null)
		{
			if (GuideStepInfo.StateMachine.CurrentState != EGuideStepState.Executing)
			{
				GuideStepInfo.TryEnterExecuting();
			}
			else
			{
				GuideStepInfo.GuideView?.Show();
			}
		}
	}

	public void OnUiHide()
	{
		if (GuideStepInfo != null)
		{
			GuideStepInfo.GuideView?.Hide();
		}
	}

	public void CleanGuideStep()
	{
		GuideStepInfo = null;
	}

	public void OnDestroy()
	{
		if (GuideStepInfo == null)
		{
			return;
		}
		RealViewName = null;
		FocusConfViewName = null;
		GuideStepInfo guideStepInfo = GuideStepInfo;
		if (guideStepInfo != null && guideStepInfo.StateMachine?.CurrentState == EGuideStepState.Executing)
		{
			GuideBaseView? guideView = guideStepInfo.GuideView;
			if (guideView == null || !guideView.IsFinish)
			{
				guideStepInfo.SwitchState(EGuideStepState.Break);
			}
		}
		GuideStepInfo = null;
	}

	public bool PrepareForOpenGuideFocus()
	{
		GuideStepInfo.ViewData.ResetAttachedUiItem();
		if (RealViewName != FocusConfViewName)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("当前打开的界面名称", RealViewName);
			buffer[1] = ("引导应该依附的界面", FocusConfViewName);
			buffer[2] = ("引导组id", GuideStepInfo.OwnerGroup.Id);
			buffer[3] = ("聚焦引导Id", GuideStepInfo.Id);
			instance.Warn((ELogModule)52, (ELogAuthor)16, "聚焦引导配置依附的界面与实际打开的界面不一致", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!TryAttachUiItem())
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "聚焦引导步骤  因找不到挂点ui而挂起", new ReadOnlySpan<(string, object)>(("GuideStepInfo!.Id", (object)GuideStepInfo.Id)));
			return false;
		}
		UiPanelBase attachedView = GuideStepInfo.ViewData.GetAttachedView();
		if (attachedView?.GetRootActor() == null || (attachedView != null && !attachedView.GetActive()))
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "聚焦引导步骤  附着界面不可见而挂起", new ReadOnlySpan<(string, object)>(("GuideStepInfo!.Id", (object)GuideStepInfo.Id)));
			return false;
		}
		return true;
	}

	private bool TryAttachUiItem()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (Owner == null)
		{
			return false;
		}
		if (Owner.GetRootItem() == null || !Owner.GetActive())
		{
			return false;
		}
		GuideFocusNew value = FocusConfig.Value;
		if (TryAttachGmTest())
		{
			return true;
		}
		if (TryMultiAttach())
		{
			return true;
		}
		if (TryAttachUiItemByGuideMark(value.GuideMarkName, value.GuideMarkNameForShow))
		{
			return true;
		}
		if (TryAttachUiItemByExtraParam(value.ExtraParam()))
		{
			return true;
		}
		if (TryAttachUiItemByHook(value.HookName, value.HookNameForShow))
		{
			return true;
		}
		return false;
	}

	private bool TryMultiAttach()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		GuideStepInfo guideStepInfo = GuideStepInfo;
		GuideFocusNew value = FocusConfig.Value;
		string[] array = value.MultiGuideBox();
		if (array == null || array.Length == 0)
		{
			return false;
		}
		if (UiGuideMark == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)75, "未挂载UiGuideMark组件", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		if ((int)UiGuideMark.Type != 0)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)75, "UiGuideMark组件类型错误, 应为Parent, 请检查预制体", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		if (UiGuideMark.Children.Num() == 0)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "UiGuideMark组件下节点列表为空@2,这可能是对应节点还未生成", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		List<UUIItem> list = new List<UUIItem>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			AActor val = DictionaryExtension.GetValueOrNull<string, TWeakObjectPtr<AActor>>((IReadOnlyDictionary<string, TWeakObjectPtr<AActor>>)UiGuideMark.Children, text)?.Get();
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("步骤Id", guideStepInfo.Id);
				buffer[1] = ("节点名称", text);
				instance.Error((ELogModule)52, (ELogAuthor)75, "UiGuideMark组件下未找到指定名称的节点", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			UUIItem uIItem = ((AUIBaseActor)val).GetUIItem();
			if (uIItem == null)
			{
				return false;
			}
			list.Add(uIItem);
		}
		guideStepInfo.ViewData.SetMultiAttachItems(list);
		guideStepInfo.ViewData.SetAttachedUiItem(list[0]);
		guideStepInfo.ViewData.SetAttachedUiItemForShow(list[0]);
		return true;
	}

	private bool TryAttachUiItemByGuideMark(string configName, string configNameForShow)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		GuideStepInfo guideStepInfo = GuideStepInfo;
		string text = configNameForShow;
		if (string.IsNullOrEmpty(configName))
		{
			return false;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = configName;
		}
		if (UiGuideMark == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)75, "未挂载UiGuideMark组件, 尝试其他方式获取聚焦控件", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		if ((int)UiGuideMark.Type != 0)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)75, "UiGuideMark组件类型错误, 应为Parent, 请检查预制体", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		if (UiGuideMark.Children.Num() == 0)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "UiGuideMark组件下节点列表为空@1,这可能是对应节点还未生成", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		AActor val = DictionaryExtension.GetValueOrNull<string, TWeakObjectPtr<AActor>>((IReadOnlyDictionary<string, TWeakObjectPtr<AActor>>)UiGuideMark.Children, configName)?.Get();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("步骤Id", guideStepInfo.Id);
			buffer[1] = ("要寻找的Mark名字", configName);
			instance.Warn((ELogModule)52, (ELogAuthor)96, "UiGuideMark索引-没找到对应目标或目标无效,这可能是对应节点还未生成", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		UUIItem uIItem = ((AUIBaseActor)val).GetUIItem();
		if (uIItem == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "UiGuideMark索引-目标无效@2", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		guideStepInfo.ViewData.SetAttachedUiItem(uIItem);
		AActor val2 = DictionaryExtension.GetValueOrNull<string, TWeakObjectPtr<AActor>>((IReadOnlyDictionary<string, TWeakObjectPtr<AActor>>)UiGuideMark.Children, text)?.Get();
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "UiGuideMark索引-目标无效@3", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		UUIItem uIItem2 = ((AUIBaseActor)val2).GetUIItem();
		if (uIItem2 == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "UiGuideMark索引-目标无效@4", new ReadOnlySpan<(string, object)>(("步骤Id", (object)guideStepInfo.Id)));
			return false;
		}
		guideStepInfo.ViewData.SetAttachedUiItemForShow(uIItem2);
		return true;
	}

	private bool TryAttachUiItemByExtraParam(string[] configExtraParams)
	{
		GuideStepInfo guideStepInfo = GuideStepInfo;
		if (configExtraParams.Length != 0)
		{
			UUIItem[] guideUiItemAndUiItemForShowEx = Owner.GetGuideUiItemAndUiItemForShowEx(configExtraParams);
			if (guideUiItemAndUiItemForShowEx == null || guideUiItemAndUiItemForShowEx.Length != 2)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "聚焦引导  额外参数解析失败", new ReadOnlySpan<(string, object)>(("stepInfo!.Id", (object)guideStepInfo.Id)));
				return false;
			}
			GuideStepViewData viewData = guideStepInfo.ViewData;
			viewData.SetAttachedUiItem(guideUiItemAndUiItemForShowEx[0]);
			viewData.SetAttachedUiItemForShow(guideUiItemAndUiItemForShowEx[1]);
			UUIScrollViewComponent guideScrollViewToLock = Owner.GetGuideScrollViewToLock();
			if (guideScrollViewToLock != null)
			{
				viewData.TryLockScrollView(guideScrollViewToLock);
			}
			return true;
		}
		return false;
	}

	private bool TryAttachUiItemByHook(string configHookName, string configHookNameForShow)
	{
		GuideStepInfo guideStepInfo = GuideStepInfo;
		UUIItem guideUiItem = Owner.GetGuideUiItem(configHookName);
		string text = configHookNameForShow;
		if (StringUtils.IsEmpty(text))
		{
			text = configHookName;
		}
		text = text?.Replace("New:", "");
		if (guideUiItem == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("当前打开的界面名称", RealViewName);
			buffer[1] = ("引导应该依附的界面", FocusConfViewName);
			buffer[2] = ("引导组id", guideStepInfo.OwnerGroup.Id);
			buffer[3] = ("聚焦引导Id", guideStepInfo.Id);
			buffer[4] = ("出错的挂点名称", configHookName);
			instance.Warn((ELogModule)52, (ELogAuthor)16, "挂接组件(GuideHookRegistry)未找到该挂接点名称，可能是等待出现或配置错误", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		UUIItem guideUiItem2 = Owner.GetGuideUiItem(text);
		if (guideUiItem2 == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("当前打开的界面名称", RealViewName);
			buffer2[1] = ("引导应该依附的界面", FocusConfViewName);
			buffer2[2] = ("引导组id", guideStepInfo.OwnerGroup.Id);
			buffer2[3] = ("聚焦引导Id", guideStepInfo.Id);
			buffer2[4] = ("出错的挂点名称", text);
			instance2.Warn((ELogModule)52, (ELogAuthor)16, "挂接组件(GuideHookRegistry)未找到该挂接点（展示用）名称，可能是等待出现或配置错误", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		guideStepInfo.ViewData.SetAttachedUiItem(guideUiItem);
		guideStepInfo.ViewData.SetAttachedUiItemForShow(guideUiItem2);
		return true;
	}

	private bool TryAttachGmTest()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!GuideTestUtil.CheckIsGmTest(FocusConfig.Value))
		{
			return false;
		}
		GuideTestParam guideTestParams = GuideTestUtil.GuideTestParams;
		if (!string.IsNullOrEmpty(guideTestParams.HookName))
		{
			GuideTestUtil.Debug("聚焦引导GM测试模式, 通过HookName挂点:" + guideTestParams.HookName, default(ReadOnlySpan<(string, object)>));
			return TryAttachUiItemByHook(guideTestParams.HookName, guideTestParams.HookNameForShow);
		}
		if (!string.IsNullOrEmpty(guideTestParams.MarkName))
		{
			GuideTestUtil.Debug("聚焦引导GM测试模式, 通过GuideMarkName挂点:" + guideTestParams.MarkName, default(ReadOnlySpan<(string, object)>));
			return TryAttachUiItemByGuideMark(guideTestParams.MarkName, guideTestParams.MarkNameForShow);
		}
		if (guideTestParams.ExtraParams != null && guideTestParams.ExtraParams.Length != 0)
		{
			GuideTestUtil.Debug("聚焦引导GM测试模式, 通过ExtraParam挂点:" + string.Join(",", guideTestParams.ExtraParams), default(ReadOnlySpan<(string, object)>));
			return TryAttachUiItemByExtraParam(guideTestParams.ExtraParams);
		}
		return false;
	}
}
