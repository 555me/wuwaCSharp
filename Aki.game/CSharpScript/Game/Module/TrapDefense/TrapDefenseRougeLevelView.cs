using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRougeLevelView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int BtnKeyboardSet = 1;

		public const int ItemLevelTabPanel = 2;

		public const int ItemLevelNamePanel = 3;

		public const int ItemLevelMapPanel = 4;

		public const int ItemLevelTargetPanel = 5;

		public const int BtnSave = 6;

		public const int SpriteSaveIcon = 7;

		public const int TextSaveTitle = 8;

		public const int TexLevel = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseRougeLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseRougeLevelView trapDefenseRougeLevelView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)trapDefenseRougeLevelView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0083;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0160;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f2;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0285;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0285:
					val.GetResult();
					item = trapDefenseRougeLevelView.GetItem(5);
					trapDefenseRougeLevelView.PanelTargetInfo = new TrapDefenseLevelTargetPanel();
					val2 = trapDefenseRougeLevelView.PanelTargetInfo.Init(item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_0083:
					val.GetResult();
					trapDefenseRougeLevelView.PopupCaption = new PopupCaptionItem(trapDefenseRougeLevelView.GetItem(0));
					trapDefenseRougeLevelView.PopupCaption.SetCloseCallBack(trapDefenseRougeLevelView.OnBtnClose);
					trapDefenseRougeLevelView.PopupCaption.SetHelpBtnActive(state: true);
					trapDefenseRougeLevelView.PopupCaption.SetHelpCallBack(trapDefenseRougeLevelView.OnBtnHelp);
					item2 = trapDefenseRougeLevelView.GetItem(2);
					trapDefenseRougeLevelView.PanelLevelTab = new TrapDefenseRougeLevelTabPanel();
					trapDefenseRougeLevelView.PanelLevelTab.IsInstance = trapDefenseRougeLevelView.ViewModel.IsInstance;
					val2 = trapDefenseRougeLevelView.PanelLevelTab.Init(item2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0160;
					IL_01f2:
					val.GetResult();
					item3 = trapDefenseRougeLevelView.GetItem(4);
					trapDefenseRougeLevelView.PanelMapInfo = new TrapDefenseLevelMapPanel();
					trapDefenseRougeLevelView.PanelMapInfo.IsInstance = trapDefenseRougeLevelView.ViewModel.IsInstance;
					val2 = trapDefenseRougeLevelView.PanelMapInfo.Init(item3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0285;
					IL_0160:
					val.GetResult();
					trapDefenseRougeLevelView.PanelLevelTab.OnSelectLevelCallback = trapDefenseRougeLevelView.OnSelectLevelItem;
					item4 = trapDefenseRougeLevelView.GetItem(3);
					trapDefenseRougeLevelView.PanelNameInfo = new TrapDefenseLevelNamePanel();
					val2 = trapDefenseRougeLevelView.PanelNameInfo.Init(item4);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01f2;
				}
				val.GetResult();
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

	public TrapDefenseRougeLevelViewModel ViewModel = TrapDefenseModel.Instance.ViewModelRougeLevel;

	public PopupCaptionItem PopupCaption;

	public TrapDefenseRougeLevelTabPanel PanelLevelTab;

	public TrapDefenseLevelNamePanel PanelNameInfo;

	public TrapDefenseLevelMapPanel PanelMapInfo;

	public TrapDefenseLevelTargetPanel PanelTargetInfo;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnKeyboardSet));
		num++;
		span2[num] = (6, new Action(OnClickBtnSave));
		BtnBindInfo = list2;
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
		TrapDefenseModel.Instance.RougeModeData.CheckModeOpenRedDotState();
		InitData();
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	protected override void OnBeforeDestroy()
	{
	}

	protected override void OnBeforeHide()
	{
		ViewModel.Model.RougeModeData.SaveCacheReachOpenTimeLevels();
	}

	public void OnClickBtnKeyboardSet()
	{
		ViewModel.Model.OpenViewKeySetting();
	}

	public void OnClickBtnSave()
	{
		int helpIdLevelSaveProgress = TrapDefenseConfig.Instance.GetHelpIdLevelSaveProgress();
		HelpController.Instance.OpenHelpById(helpIdLevelSaveProgress);
	}

	public void OnBtnHelp()
	{
		int helpIdRougeLevel = TrapDefenseConfig.Instance.GetHelpIdRougeLevel();
		HelpController.Instance.OpenHelpById(helpIdRougeLevel);
	}

	public void OnBtnClose()
	{
		CloseMe();
	}

	public void InitData()
	{
		if (ViewModel.JumpLevelData != null)
		{
			PanelLevelTab.InitSelectLevel(ViewModel.JumpLevelData);
		}
	}

	public void UpdateData()
	{
		PanelLevelTab.UpdateModeData();
		UpdateSaveState();
	}

	public void UpdateSaveState()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseLevelData curSelectLevel = PanelLevelTab.CurSelectLevel;
		bool flag = curSelectLevel != null && curSelectLevel.Config.IsCanSave;
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		if (flag)
		{
			ETrapDefenseTextKey eTrapDefenseTextKey = (curSelectLevel.IsLeaved ? ETrapDefenseTextKey.LevelExistSaveTitle : ETrapDefenseTextKey.LevelCanSaveTitle);
			UUIText? text = GetText(8);
			if (text != null)
			{
				text.ShowTextNew(eTrapDefenseTextKey.ToString());
			}
		}
	}

	public void OnSelectLevelItem(TrapDefenseLevelData data)
	{
		PanelNameInfo.UpdateData(data);
		PanelMapInfo.UpdateData(data);
		PanelTargetInfo.UpdateData(data);
		UpdateSaveState();
		string levelImage = data.Config.LevelImage;
		SetTextureByPath(levelImage, GetTexture(9));
		UiViewSequence?.StopSequenceByKey("Switch");
		UiViewSequence?.PlaySequencePurely("Switch");
	}
}
