using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi;

public class RoleLevelUpSuccessAttributeView : UiViewBase
{
	private enum ERoleSuccessAttributeNode
	{
		Title,
		TipsText,
		TipsButton,
		AttributeSlot,
		PanelArrow,
		PanelLevel,
		DynScrollView,
		ButtonScrollView,
		AttributeContent,
		AttributeSlotWider,
		StrengthItem,
		SoarStrengthItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLevelUpSuccessAttributeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLevelUpSuccessAttributeView roleLevelUpSuccessAttributeView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				roleLevelUpSuccessAttributeView.GetItem(10).SetUIActive(false);
				roleLevelUpSuccessAttributeView.GetItem(11).SetUIActive(false);
				IStrengthUpgradeData strengthUpgradeData = roleLevelUpSuccessAttributeView.Data.StrengthUpgradeData;
				if (strengthUpgradeData != null)
				{
					UUIItem item = roleLevelUpSuccessAttributeView.GetItem(10);
					switch (strengthUpgradeData.AttributeId)
					{
					case EFormationAttributeId.Strength:
						item = roleLevelUpSuccessAttributeView.GetItem(10);
						break;
					case EFormationAttributeId.SoarStrength:
						item = roleLevelUpSuccessAttributeView.GetItem(11);
						break;
					}
					roleLevelUpSuccessAttributeView.StrengthItem = new StrengthUpgradeBarItem();
					UniTask val2 = roleLevelUpSuccessAttributeView.StrengthItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00e4;
				}
				goto end_IL_000e;
				IL_00e4:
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

	private ILevelUpSuccessAttributeData? Data;

	private LevelShowItem? LevelPanel;

	private StrengthUpgradeBarItem? StrengthItem;

	private DynamicScrollView<AttributeDynScrollItem, AttributeSlotDynItem, IAttributeInfo>? AttributeDynScrollView;

	private AttributeSlotDynItem? AttributeSlotDynItem;

	public RoleLevelUpSuccessAttributeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIDynScrollViewComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickButton)),
			(7, new Action(OnClickButton))
		};
	}

	protected override void OnBeforeCreate()
	{
		if (OpenParam == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)38, "RoleLevelUpSuccessAttributeView 打开失败,未传入界面数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Data = (ILevelUpSuccessAttributeData)OpenParam;
		SetAudio();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(5);
		LevelPanel = new LevelShowItem();
		LevelPanel.CreateThenShowByActor(((UActorComponent)item).GetOwner());
		bool valueOrDefault = Data.WiderScrollView == true;
		GetItem(9).SetUIActive(valueOrDefault);
		GetItem(3).SetUIActive(!valueOrDefault);
		UUIItem val = (valueOrDefault ? GetItem(9) : GetItem(3));
		UUIDynScrollViewComponent uIDynScrollViewComponent = GetUIDynScrollViewComponent(6);
		((ULGUIBehaviour)uIDynScrollViewComponent).RootUIComp.Get().SetWidth(val.GetWidth());
		GetItem(8).SetWidth(val.GetWidth());
		AttributeSlotDynItem = new AttributeSlotDynItem();
		AttributeDynScrollView = new DynamicScrollView<AttributeDynScrollItem, AttributeSlotDynItem, IAttributeInfo>(uIDynScrollViewComponent, val, AttributeSlotDynItem, (IAttributeInfo _1, UUIItem _2, int _3) => new AttributeDynScrollItem());
		UniTaskExtensions.Forget(AttributeDynScrollView.Init());
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		LevelPanel.Destroy();
		LevelPanel = null;
		AttributeDynScrollView.ClearChildren();
		AttributeDynScrollView = null;
	}

	private void SetAudio()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string audioId = Data.AudioId;
		if (audioId != null)
		{
			Audio value = AudioConfig.Instance.GetAudioPath(audioId).Value;
			string path = value.Path;
			SetAudioEvent(path);
		}
	}

	private void OnClickButton()
	{
		Data.ClickFunction?.Invoke();
		CloseMe();
	}

	public void Refresh()
	{
		SetTitle();
		SetTipsText();
		RefreshLevelPanel();
		RefreshStrengthInfo();
		RefreshAttributePanel();
		RefreshArrowPanel();
	}

	private void SetTipsText()
	{
		string text = Data.ClickText ?? "Text_BackToView_Text";
		GetText(1).ShowTextNew(text);
	}

	private void SetTitle()
	{
		string text = Data.Title ?? "Text_LevelUpSuccessful_Text";
		GetText(0).ShowTextNew(text);
	}

	private void RefreshLevelPanel()
	{
		ILevelInfo levelInfo = Data.LevelInfo;
		if (levelInfo != null)
		{
			LevelPanel.Refresh(levelInfo.PreUpgradeLv, levelInfo.UpgradeLv, levelInfo.FormatStringId, levelInfo.IsMaxLevel);
		}
		GetItem(5).SetUIActive(levelInfo != null);
	}

	private void RefreshStrengthInfo()
	{
		IStrengthUpgradeData strengthUpgradeData = Data.StrengthUpgradeData;
		if (strengthUpgradeData != null)
		{
			StrengthItem.Update(strengthUpgradeData);
		}
	}

	private void RefreshAttributePanel()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (Data.AttributeInfo == null || Data.AttributeInfo.Count == 0)
		{
			((ULGUIBehaviour)GetUIDynScrollViewComponent(6)).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			AttributeDynScrollView.RefreshByData(Data.AttributeInfo.ToArray());
		}
	}

	private void RefreshArrowPanel()
	{
		GetItem(4).SetUIActive(Data.IsShowArrow == true);
	}
}
