using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MusicalInstrument;

public class GuqinView(UiViewInfo info) : MusicalInstrumentBaseView(info)
{
	private enum EComponent
	{
		CaptionItem,
		NormalMode,
		SpecialMode,
		HighGroup,
		MiddleGroup,
		LowGroup,
		PnlTopQte,
		PnlQteLayout,
		QteKeyItem,
		BtnVisible
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateKeyItems_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuqinView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinView guqinView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int[] array = new int[3] { 3, 4, 5 };
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < array.Length; i++)
					{
						TArray<UUIItem> attachUIChildren = guqinView.GetItem(array[i]).GetAttachUIChildren();
						List<MusicalInstrumentKeyItem> list2 = new List<MusicalInstrumentKeyItem>();
						guqinView.KeyItems.Add(list2);
						int j = 0;
						for (int num2 = attachUIChildren.Num(); j < num2; j++)
						{
							GuqinKeyItem guqinKeyItem = new GuqinKeyItem
							{
								RowIndex = i,
								ColumnIndex = j,
								OnPointerDownCallback = guqinView.OnKeyItemPointerDown
							};
							list2.Add(guqinKeyItem);
							list.Add(guqinKeyItem.CreateThenShowByActorAsync(((UActorComponent)attachUIChildren.Get(j)).GetOwner()));
						}
						ZitherKeyGroupView zitherKeyGroupView = new ZitherKeyGroupView
						{
							KeyItems = list2
						};
						guqinView.KeyGroupViews.Add(zitherKeyGroupView);
						list.Add(zitherKeyGroupView.CreateThenShowByActorAsync(((UActorComponent)guqinView.GetItem(array[i]).GetParentAsUIItem()).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateKeyItems_003Ed__12>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuqinView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinView guqinView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					guqinView.FundamentalToneToggleItem = new GuqinModeToggleItem();
					guqinView.FundamentalToneToggleItem.AudioType = EZitherAudioType.FundamentalTone;
					guqinView.FundamentalToneToggleItem.SelectCallback = guqinView.OnSelectAudioType;
					guqinView.OverToneToggleItem = new GuqinModeToggleItem();
					guqinView.OverToneToggleItem.AudioType = EZitherAudioType.OverTone;
					guqinView.OverToneToggleItem.SelectCallback = guqinView.OnSelectAudioType;
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						guqinView.FundamentalToneToggleItem.CreateThenShowByActorAsync(((UActorComponent)guqinView.GetItem(1)).GetOwner()),
						guqinView.OverToneToggleItem.CreateThenShowByActorAsync(((UActorComponent)guqinView.GetItem(2)).GetOwner()),
						guqinView.CreateKeyItems()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private GuqinModeToggleItem? FundamentalToneToggleItem;

	private GuqinModeToggleItem? OverToneToggleItem;

	private GenericLayout<GuqinQteItem, MusicalInstrumentQteItemData>? QteLayout;

	private EZitherAudioType AudioType = EZitherAudioType.FundamentalTone;

	private readonly List<ZitherKeyGroupView> KeyGroupViews = new List<ZitherKeyGroupView>();

	private readonly List<EZitherGamepadPitchType> HeldPitchTypes = new List<EZitherGamepadPitchType>();

	protected override EInstrumentType GetMusicalInstrumentType()
	{
		return (EInstrumentType)0;
	}

	protected override GuqinSubModel GetSubModel()
	{
		return (GuqinSubModel)MusicalInstrumentModel.Instance.GetSubModel((EInstrumentType)0);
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateKeyItems_003Ed__12))]
	private UniTask CreateKeyItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateKeyItems_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateKeyItems_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AddEvents();
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseBtnClick);
		CaptionItem.SetHelpCallBack(OnHelpBtnClick);
		FundamentalToneToggleItem?.SetToggleState((EToggleState)1, fireEvent: true);
		InitQteMode();
		if (Info.Instance.IsInGamepad())
		{
			OnGamepadChangePitch(EZitherGamepadPitchType.Middle);
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)now == 2)
		{
			OnGamepadChangePitch(EZitherGamepadPitchType.Middle);
			return;
		}
		foreach (ZitherKeyGroupView keyGroupView in KeyGroupViews)
		{
			keyGroupView.Refresh(isInteractive: true);
		}
	}

	private void InitQteMode()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		MusicalInstrumentQteData qteData = GetSubModel().GetQteData();
		if (qteData == null)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			return;
		}
		CaptionItem?.SetUiActive(visibility: false);
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		UUIItem? item5 = GetItem(1);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUIItem? item6 = GetItem(2);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
		QteLayout = new GenericLayout<GuqinQteItem, MusicalInstrumentQteItemData>(GetLayoutBase(7), InitGuqinQteItem, (AUIBaseActor)((UActorComponent)GetItem(8)).GetOwner());
		QteLayout?.RefreshByData(qteData.ItemDataList);
		FocusCurrentQte();
	}

	private GuqinQteItem InitGuqinQteItem()
	{
		return new GuqinQteItem
		{
			GetKeyConfigCallback = GetKeyConfigCallback
		};
	}

	private GuqinKeyConfig? GetKeyConfigCallback(int rowIndex, int columnIndex)
	{
		return GetSubModel().GetKeyConfig(rowIndex, columnIndex);
	}

	private void OnSelectAudioType(EZitherAudioType audioType)
	{
		AudioType = audioType;
		if (AudioType == EZitherAudioType.FundamentalTone)
		{
			OverToneToggleItem?.SetToggleState((EToggleState)0, fireEvent: true);
		}
		else
		{
			FundamentalToneToggleItem?.SetToggleState((EToggleState)0, fireEvent: true);
		}
		foreach (List<MusicalInstrumentKeyItem> keyItem in KeyItems)
		{
			foreach (GuqinKeyItem item in keyItem)
			{
				item.RefreshMode(audioType);
			}
		}
		UiViewSequence?.PlayOrReplaySequenceByName("Switch");
	}

	private void OnCloseBtnClick()
	{
		Exit();
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(662);
	}

	protected override void OnQtePerformance(int rowIndex, int columnIndex, bool success)
	{
		if (success)
		{
			QteLayout?.RefreshWithoutDataSync();
		}
	}

	protected override void PostAudioEventByIndex(int rowIndex, int columnIndex)
	{
		GuqinKeyConfig keyConfig = GetSubModel().GetKeyConfig(rowIndex, columnIndex);
		if (keyConfig != null)
		{
			string text = ((AudioType == EZitherAudioType.FundamentalTone) ? keyConfig.FundamentalToneAudioEvent : keyConfig.OverToneAudioEvent);
			AudioSystem.Instance.PostEvent(text, (AActor)(object)Global.BaseCharacter, (Nullable)null);
			MusicalInstrumentController.Instance.SyncServerRequest(text);
		}
	}

	public void OnGamepadChangePitch(EZitherGamepadPitchType pitchType)
	{
		for (int i = 0; i < KeyGroupViews.Count; i++)
		{
			KeyGroupViews[i].Refresh(i == (int)pitchType);
		}
	}

	public void OnGamepadPressPitch(EZitherGamepadPitchType pitchType)
	{
		int num = HeldPitchTypes.IndexOf(pitchType);
		if (num >= 0)
		{
			HeldPitchTypes.RemoveAt(num);
		}
		HeldPitchTypes.Add(pitchType);
		OnGamepadChangePitch(pitchType);
	}

	public void OnGamepadReleasePitch(EZitherGamepadPitchType pitchType)
	{
		int num = HeldPitchTypes.IndexOf(pitchType);
		if (num >= 0)
		{
			HeldPitchTypes.RemoveAt(num);
		}
		EZitherGamepadPitchType pitchType2 = ((HeldPitchTypes.Count <= 0) ? EZitherGamepadPitchType.Middle : HeldPitchTypes[HeldPitchTypes.Count - 1]);
		OnGamepadChangePitch(pitchType2);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
	}
}
