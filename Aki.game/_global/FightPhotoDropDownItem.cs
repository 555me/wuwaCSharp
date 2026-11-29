using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotoDropDownItem : FightPhotoSetupBase
{
	private enum EChildType
	{
		ItemDropDown,
		TxtTitle,
		TextResolution
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoDropDownItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoDropDownItem fightPhotoDropDownItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fightPhotoDropDownItem.DropDown = new CommonDropDown<TableTextArgNew, PhotoDropDown>(fightPhotoDropDownItem.GetItem(0), fightPhotoDropDownItem.CreateDropDownItem, fightPhotoDropDownItem.CreateTitleItem);
					UniTask val = fightPhotoDropDownItem.DropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				fightPhotoDropDownItem.DropDown.SetOnSelectCall(fightPhotoDropDownItem.OnSelectChange);
				EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)fightPhotoDropDownItem.OnViewPortSizeChange);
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

	private CommonDropDown<TableTextArgNew, PhotoDropDown>? DropDown;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (EventSystem.Instance.Has(EEventName.UIViewPortSizeChanged, OnViewPortSizeChange))
		{
			EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChange);
		}
	}

	public override void Refresh()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			FightPhotoSetup value = SetupConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			RefreshDropDown();
			RefreshResolutionText();
		}
	}

	private int GetSelectedDropDownId()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		FightPhotoModel instance = FightPhotoModel.Instance;
		FightPhotoSetup value = SetupConfig.Value;
		int? fightPhotoSetupOption = instance.GetFightPhotoSetupOption((EFightPhotoSetupOptionType)value.Id);
		if (!fightPhotoSetupOption.HasValue)
		{
			value = SetupConfig.Value;
			return value.DefaultDropDownIndex;
		}
		return fightPhotoSetupOption.GetValueOrDefault();
	}

	private void RefreshDropDown()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		FightPhotoSetup value = SetupConfig.Value;
		int[] dropDownListArray = value.GetDropDownListArray();
		List<PhotoDropDown> list = new List<PhotoDropDown>();
		int[] array = dropDownListArray;
		for (int i = 0; i < array.Length; i++)
		{
			Nullable config = ConfigPhotoDropDownById.GetConfig(array[i], true);
			if (config.HasValue)
			{
				PhotoDropDown value2 = config.Value;
				if (value2.IsShowInLowDevice || !Info.Instance.IsLowMemoryDevice)
				{
					list.Add(config.Value);
				}
			}
		}
		int selectedId = GetSelectedDropDownId();
		DropDown.InitScroll(list, GetDropDownTextId, list.FindIndex((PhotoDropDown d) => d.Id == selectedId));
	}

	private void RefreshResolutionText()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(2);
		if (text == null)
		{
			return;
		}
		FightPhotoSetup value = SetupConfig.Value;
		if (value.Id != 1)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		Nullable config = ConfigPhotoDropDownById.GetConfig(GetSelectedDropDownId(), true);
		if (!config.HasValue)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		PhotoDropDown value2 = config.Value;
		float num = float.Parse(value2.Param()[0]);
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		int value3 = (int)Math.Round(viewportSize.X * num);
		int value4 = (int)Math.Round(viewportSize.Y * num);
		((UUIItem)text).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(text, "FightPhoto_CurrentResolutionText", new _003C_003Ez__ReadOnlySingleElementList<object>($"{value3}×{value4}"));
	}

	private TableTextArgNew GetDropDownTextId(PhotoDropDown data)
	{
		return new TableTextArgNew(data.TextId);
	}

	private void OnSelectChange(int index, PhotoDropDown data)
	{
		OnSetupValueChange(data.Id);
		RefreshResolutionText();
	}

	private void OnViewPortSizeChange()
	{
		if (SetupConfig.HasValue)
		{
			RefreshResolutionText();
		}
	}

	private OneTextDropDownItem CreateDropDownItem(UUIItem uiItem, PhotoDropDown data)
	{
		return new OneTextDropDownItem(uiItem);
	}

	private OneTextTitleItem CreateTitleItem(UUIItem uiItem)
	{
		return new OneTextTitleItem(uiItem);
	}
}
