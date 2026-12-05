using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SpecialItemSummonShowView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialItemSummonShowView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialItemSummonShowView specialItemSummonShowView = _003C_003E4__this;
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
						goto IL_0136;
					}
					specialItemSummonShowView.AssembleButton = new ButtonItem();
					val2 = specialItemSummonShowView.AssembleButton.CreateByActorAsync(((UActorComponent)specialItemSummonShowView.GetItem(17)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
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
				specialItemSummonShowView.AssembleButton.SetLocalTextNew("GoToSummonAssemble");
				specialItemSummonShowView.AssembleButton.SetFunction(specialItemSummonShowView.OnClickAssembleButton);
				specialItemSummonShowView.EffectPreviewButton = new ButtonItem();
				val2 = specialItemSummonShowView.EffectPreviewButton.CreateByActorAsync(((UActorComponent)specialItemSummonShowView.GetItem(59)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_0136;
				IL_0136:
				val.GetResult();
				specialItemSummonShowView.EffectPreviewButton.SetFunction(specialItemSummonShowView.OnClickEffectPreviewButton);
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

	private const string SUMMON_CASE_TAG = "SummonCase";

	private const string CAMERA_CONFIG_ID = "藏品预览界面";

	private const string CAMERA_HANDLE_NAME = "Cam_Summon";

	private const string VIEW_NAME = "SpecialItemSummonShowView";

	private const string LOOP_SECTION = "Loop";

	private const string DEFAULT_SECTION = "Default";

	private const string CAPTION_TITLE_KEY = "SummonPreview";

	private const string CAPTION_ICON_RESOURCE_ID = "SummonPreviewTitle_Icon";

	private const string ASSEMBLE_BUTTON_TEXT_KEY = "GoToSummonAssemble";

	private const string EFFECT_PREVIEW_ENABLE_TEXT_KEY = "PrefabTextItem_2948403725_Text";

	private const string EFFECT_PREVIEW_DISABLE_TEXT_KEY = "SummonPreviewIng";

	private const int HELP_GROUP_ID = 672;

	private const float SECTION_CHECK_INTERVAL = 0.2f;

	[StaticVariableRuleIgnore]
	private static readonly int[] DisableNodeList = new int[15]
	{
		2, 3, 4, 6, 7, 8, 9, 13, 31, 45,
		46, 47, 50, 38, 52
	};

	private PopupCaptionItem? CaptionItem;

	private int ItemId;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private bool NeedCheckSection;

	private float SectionCheckElapsed;

	private string DisplayMontagePath = "";

	private ButtonItem? AssembleButton;

	private ButtonItem? EffectPreviewButton;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIDraggableComponent)),
			(31, typeof(UUIItem)),
			(45, typeof(UUIItem)),
			(46, typeof(UUIItem)),
			(47, typeof(UUIItem)),
			(50, typeof(UUIItem)),
			(51, typeof(UUIItem)),
			(52, typeof(UUIItem)),
			(59, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(38, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnClickOnlyUiToggle)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ItemId = (int)(OpenParam ?? ((object)0));
		DisplayMontagePath = GetPreviewMontagePath();
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseView);
		CaptionItem.SetTitleLocalText("SummonPreview");
		CaptionItem.SetTitleIconByResourceId("SummonPreviewTitle_Icon");
		CaptionItem.SetHelpBtnActive(state: true);
		CaptionItem.SetHelpCallBack(OnClickedHelpButton);
		HideRedundantNodes();
		SetupEffectPreviewButton();
		RefreshView();
	}

	private void SetupEffectPreviewButton()
	{
		EffectPreviewButton?.SetUiActive(visibility: true);
		EffectPreviewButton?.SetEnableClick(state: false);
		EffectPreviewButton?.SetLocalTextNew("SummonPreviewIng");
	}

	private void HideRedundantNodes()
	{
		int[] disableNodeList = DisableNodeList;
		foreach (int name in disableNodeList)
		{
			UUIItem? item = GetItem(name);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		SpecialItemSummonUiModelUtil.CreateSummon();
		SpecialItemSummonUiModelUtil.SetTransform("SummonCase");
		InitCameraInputData();
	}

	protected override void OnBeforeShow()
	{
		TryPushCamera(useBlend: false);
		SpecialItemSummonUiModelUtil.ShowSummon(isShow: true);
		int previewModelId = GetPreviewModelId();
		if (previewModelId > 0)
		{
			SpecialItemSummonUiModelUtil.LoadSummon(previewModelId, DisplayMontagePath, OnSummonLoadFinished);
		}
		else
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)96, "[SpecialItemSummon] modelId<=0 跳过加载模型", default(ReadOnlySpan<(string, object)>));
		}
		CameraInputBinding.Unbind();
	}

	private void OnSummonLoadFinished()
	{
		if (!(DisplayMontagePath == ""))
		{
			SpecialItemSummonUiModelUtil.PlayDisplayMontage(DisplayMontagePath, "Loop");
			SetEffectPreviewButtonEnable(enable: true);
		}
	}

	protected override void OnBeforeHide()
	{
		CameraInputBinding.Unbind();
	}

	protected override void OnHandleReleaseScene()
	{
		SpecialItemSummonUiModelUtil.DestroySummon();
	}

	private void TryPushCamera(bool useBlend = true)
	{
		UiCameraHandleData handleData = UiCameraUtil.CreateHandleData("Cam_Summon", "Cam_Summon");
		if (useBlend)
		{
			UiLayer.Instance.SetShowMaskLayer("SpecialItemSummonShowView", show: true);
			UiCameraModel.Instance.PushCameraHandle(handleData, blend: true, playSequence: true, "1001", checkSameHandle: true, (UiCameraDefine.IFinishData _) =>
			{
				UiLayer.Instance.SetShowMaskLayer("SpecialItemSummonShowView", show: false);
			});
		}
		else
		{
			UiCameraModel.Instance.PushCameraHandle(handleData, blend: false, playSequence: false);
		}
	}

	private UiCameraInputBindingData GetCameraInputData()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		SUiRoleCameraSetting value = UiRoleCameraConfig.Instance.GetRoleCameraConfig("藏品预览界面").Value;
		FVectorDouble val = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("SummonCase").Value, (ECollectActorType)1).D_K2_GetActorLocation();
		return new UiCameraInputBindingData
		{
			DragComponent = GetDraggable(29),
			CameraSettingConfig = value,
			SourceLocation = FVectorDouble.op_Implicit(ref val)
		};
	}

	private void InitCameraInputData()
	{
		UiCameraInputBindingData cameraInputData = GetCameraInputData();
		CameraInputBinding.Configure(cameraInputData);
	}

	private void RefreshView()
	{
		RefreshAssembleButton();
		ItemConfig itemConfig = InventoryConfig.Instance?.GetItemConfigData(ItemId);
		if (itemConfig == null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "");
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), itemConfig.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), itemConfig.BgDescription ?? "");
		}
	}

	private void RefreshAssembleButton()
	{
		bool uiActive = InventoryModel.Instance.GetItemCountByConfigId(ItemId) > 0;
		AssembleButton?.SetUiActive(uiActive);
	}

	private int GetPreviewModelId()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SpecialItemConfig.Instance?.GetConfig(ItemId);
		if (!val.HasValue)
		{
			return 0;
		}
		SpecialItem valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.PreviewModelId;
	}

	private string GetPreviewMontagePath()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SpecialItemConfig.Instance?.GetConfig(ItemId);
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			SpecialItem valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.PreviewMontage;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	private void OnCloseView()
	{
		CloseMe();
	}

	private void OnClickedHelpButton()
	{
		HelpController.Instance.OpenHelpById(672);
	}

	private void OnClickAssembleButton(int data)
	{
		RouletteController.Instance.OpenAssemblyView(ERouletteType.Explore, null, null, ItemId, locateEquippableSpecialItem: true);
	}

	private void OnClickOnlyUiToggle(EToggleState toggleState)
	{
		bool state = GetItem(28).bIsUIActive;
		if (!state)
		{
			GetItem(28).SetUIActive(!state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
		}
		else
		{
			PlaySequence("UiOut", () =>
			{
				if (!IsDestroyOrDestroying)
				{
					GetItem(28).SetUIActive(!state);
				}
			}, blockClick: true);
		}
		if (state)
		{
			CameraInputBinding.Bind();
			return;
		}
		CameraInputBinding.Unbind();
		TryPushCamera();
		InitCameraInputData();
	}

	private void OnClickEffectPreviewButton(int data)
	{
		SpecialItemSummonUiModelUtil.JumpToDisplaySection(DisplayMontagePath, "Default");
		SetEffectPreviewButtonEnable(enable: false);
		NeedCheckSection = true;
		SectionCheckElapsed = 0f;
	}

	protected override void OnTick(float delta)
	{
		if (!NeedCheckSection)
		{
			return;
		}
		SectionCheckElapsed += delta;
		if (!(SectionCheckElapsed < 0.2f))
		{
			SectionCheckElapsed = 0f;
			string text = SpecialItemSummonUiModelUtil.GetCurrentDisplaySection().ToString();
			if (text != null && text.StartsWith("Loop"))
			{
				NeedCheckSection = false;
				SetEffectPreviewButtonEnable(enable: true);
			}
		}
	}

	private void SetEffectPreviewButtonEnable(bool enable)
	{
		EffectPreviewButton?.SetEnableClick(enable);
		EffectPreviewButton?.SetLocalTextNew(enable ? "PrefabTextItem_2948403725_Text" : "SummonPreviewIng");
	}
}
