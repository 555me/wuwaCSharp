using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Dango;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssPluginItem : UiPanelBase
{
	private class EPluginComponent
	{
		public const int Toggle = 0;

		public const int Texture = 1;

		public const int LevelText = 2;

		public const int SpriteBg = 3;

		public const int SpriteNew = 4;

		public const int TextureQuality = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequence_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssPluginItem _003C_003E4__this;

		public string name;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssPluginItem dangoAbyssPluginItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = dangoAbyssPluginItem.Sequence.PlaySequenceAsync(name, stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequence_003Ed__13>(ref val2, ref this);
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

	private readonly int Index = -1;

	private readonly bool IsEquipView = true;

	private AbyssDangoRoleSlotData? CurrentData;

	public PluginEquipViewModel? ViewModel;

	public LevelSequencePlayer? Sequence;

	public DangoAbyssPluginItem(int index, bool isEquipView)
	{
		Index = index;
		IsEquipView = isEquipView;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Sequence = new LevelSequencePlayer(RootItem);
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
	}

	protected override void OnBeforeDestroy()
	{
		((FMulticastScriptDelegate)GetExtendToggle(0).OnUndeterminedClicked).Clear();
	}

	public void Refresh(AbyssDangoRoleSlotData? data)
	{
		if (data == null)
		{
			SetDangoLock();
			return;
		}
		RefreshEffect(CurrentData, data);
		CurrentData = data;
		RefreshState();
		RefreshTexture();
		RefreshSpriteBg(newState: false);
	}

	private void SetDangoLock()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int dangoId = ViewModel.GetDangoId();
		int slotUnlockLevel = DangoAbyssModel.Instance.GetSlotUnlockLevel(dangoId, Index);
		GetExtendToggle(0).SetToggleState((EToggleState)2, false, false, false);
		GetText(2).SetText(StringUtils.Format("Lv.{0}", new string[1] { slotUnlockLevel.ToString() }), true);
		((UUIItem)GetText(2)).SetUIActive(true);
		((UUIItem)GetTexture(1)).SetUIActive(false);
		((UUIItem)GetTexture(5)).SetUIActive(false);
		((UUIItem)GetSprite(3)).SetUIActive(true);
		((UUIItem)GetSprite(4)).SetUIActive(false);
	}

	private void RefreshEffect(AbyssDangoRoleSlotData? oldData, AbyssDangoRoleSlotData? newData)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		int dangoId = newData?.GetDangoId() ?? 0;
		if (!DangoAbyssModel.Instance.GetSlotLockState(dangoId, Index))
		{
			switch (DangoAbyssModel.Instance.GetSlotSwitchTypeByData(oldData, newData))
			{
			case DangoAbyssDefine.ESlotSwitchType.PutOn:
				PlaySequence("DropIn");
				break;
			case DangoAbyssDefine.ESlotSwitchType.Replace:
				PlaySequence("Replace");
				break;
			case DangoAbyssDefine.ESlotSwitchType.TakeOff:
				PlaySequence("MoveAway");
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySequence_003Ed__13))]
	public UniTask PlaySequence(string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequence_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequence_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshState()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		int dangoId = CurrentData.GetDangoId();
		int slotUnlockLevel = DangoAbyssModel.Instance.GetSlotUnlockLevel(dangoId, Index);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		int slotIndex = ViewModel.GetSlotIndex();
		bool slotLockState = DangoAbyssModel.Instance.GetSlotLockState(dangoId, Index);
		bool flag = slotIndex == Index;
		GetText(2).SetText(StringUtils.Format("Lv.{0}", new string[1] { slotUnlockLevel.ToString() }), true);
		((UUIItem)GetText(2)).SetUIActive(slotLockState);
		if (flag && !slotLockState && IsEquipView)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		else if (!slotLockState)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)2, false, false, false);
		}
	}

	private void RefreshTexture()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		int equipId = CurrentData.GetEquipId();
		Nullable dangoItemById = DangoAbyssConfig.Instance.GetDangoItemById(equipId);
		if (equipId > 0 && dangoItemById.HasValue)
		{
			AbyssItem value = dangoItemById.Value;
			if (!(value.IconMiddle == ""))
			{
				string pluginItemQualityIcon = DangoAbyssModel.Instance.GetPluginItemQualityIcon(equipId);
				value = dangoItemById.Value;
				SetTextureByPath(value.IconMiddle, GetTexture(1));
				SetTextureByPath(pluginItemQualityIcon, GetTexture(5));
				((UUIItem)GetTexture(1)).SetUIActive(true);
				((UUIItem)GetTexture(5)).SetUIActive(true);
				DangoAbyssDefine.ESlotType slotTypeByIndex = DangoAbyssConfig.Instance.GetSlotTypeByIndex(Index);
				UUITexture? texture = GetTexture(1);
				DangoAbyssDefine.iconSizeBySlotType.TryGetValue(slotTypeByIndex, out var value2);
				((UUIItem)texture).SetWidth((float)value2);
				((UUIItem)texture).SetHeight((float)value2);
				return;
			}
		}
		((UUIItem)GetTexture(1)).SetUIActive(false);
		((UUIItem)GetTexture(5)).SetUIActive(false);
	}

	private void RefreshSpriteBg(bool newState)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		AbyssDangoRoleSlotData currentData = CurrentData;
		Nullable dangoItemById = DangoAbyssConfig.Instance.GetDangoItemById(currentData.GetEquipId());
		int num;
		if (currentData.GetEquipId() != 0 && dangoItemById.HasValue)
		{
			AbyssItem value = dangoItemById.Value;
			if (!(value.Icon == ""))
			{
				num = 1;
				goto IL_004e;
			}
		}
		num = ((!newState) ? 1 : 0);
		goto IL_004e;
		IL_004e:
		bool flag = (byte)num != 0;
		((UUIItem)GetSprite(3)).SetUIActive(flag);
		((UUIItem)GetSprite(4)).SetUIActive(!flag);
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		OnUndeterminedClicked();
	}

	private void OnUndeterminedClicked()
	{
		Log.Instance.Info((ELogModule)202, (ELogAuthor)76, $"OnToggleClick, {Index}", default(ReadOnlySpan<(string, object)>));
		int dangoId = ViewModel.GetDangoId();
		if (DangoAbyssModel.Instance.GetDangoIfLock(dangoId))
		{
			return;
		}
		if (DangoAbyssModel.Instance.GetSlotLockState(dangoId, Index))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoAbyssLockSlotToLevelUp);
			confirmBoxDataNew.FunctionMap.Add(2, OnClickLevelUpConfirm);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		ViewModel.SetSlotIndex(Index);
		if (!IsEquipView)
		{
			UiManager.Instance.OpenView(EUiViewName.DangoAbyssPluginEquipView, ViewModel);
		}
	}

	private void OnClickLevelUpConfirm()
	{
		int dangoId = ViewModel.GetDangoId();
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssLevelUpView, dangoId);
	}
}
