using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorBrochureCompletedView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTeleportPlayerToEntity_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int configId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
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
						goto IL_00e5;
					}
					val2 = BlackScreenController.Instance.AddBlackScreenAsync("None", "SpringManorBrochureCompletedView");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerToEntity_003Ed__9>(ref val, ref this);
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
				val2 = SpringManorModel.Instance.TeleportPlayerToEntity(configId);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerToEntity_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_00e5;
				IL_00e5:
				val.GetResult();
				BlackScreenController.Instance.RemoveBlackScreen("Close", "SpringManorBrochureCompletedView");
				UiManager.Instance.ResetToBattleView();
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

	private PopupCaptionItem? CaptionItem;

	private int ConfigId;

	private int NextConfigId;

	public SpringManorBrochureCompletedView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(1, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickBtnConfirmL)),
			(5, new Action(OnClickBtnConfirmR))
		};
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
	}

	protected override void OnBeforeShow()
	{
		SpringManorBrochureCompletedViewOpenParam springManorBrochureCompletedViewOpenParam = OpenParam as SpringManorBrochureCompletedViewOpenParam;
		ConfigId = springManorBrochureCompletedViewOpenParam.ConfigId;
		SetDetailInfo();
	}

	private void SetDetailInfo()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBookItemById(ConfigId);
		if (!val.HasValue)
		{
			return;
		}
		UUIText? text = GetText(1);
		BookItem value;
		if (text != null)
		{
			value = val.Value;
			text.ShowTextNew(value.DescriptionTitle);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			value = val.Value;
			text2.ShowTextNew(value.DescriptionText);
		}
		NextConfigId = 0;
		SpringManorData springManorData = SpringManorModel.Instance?.ActivityData;
		if (springManorData != null)
		{
			NextConfigId = springManorData.GetNextLockBookItemId(ConfigId);
		}
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(NextConfigId > 0);
			}
		}
		value = val.Value;
		SetTextureByPath(value.ScreenIconDonePath, GetTexture(2));
		PopupCaptionItem? captionItem = CaptionItem;
		if (captionItem != null)
		{
			value = val.Value;
			captionItem.SetTitle(value.DescriptionTitle);
		}
	}

	private void OnClickBtnConfirmR()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (NextConfigId <= 0)
		{
			return;
		}
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBookItemById(NextConfigId);
		if (val.HasValue)
		{
			BookItem value = val.Value;
			if (value.TeleportEntityId > 0)
			{
				UniTaskExtensions.Forget(TeleportPlayerToEntity(NextConfigId));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CTeleportPlayerToEntity_003Ed__9))]
	private UniTask TeleportPlayerToEntity(int configId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportPlayerToEntity_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.configId = configId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportPlayerToEntity_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBtnConfirmL()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorBrochureView);
		CloseMe();
	}
}
