using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotographDropDownSetup : PhotographSetupBase
{
	private class EChildType
	{
		public const int OptionNameText = 0;

		public const int ItemDropDown = 1;

		public const int ItemRedDot = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographDropDownSetup _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographDropDownSetup photographDropDownSetup = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photographDropDownSetup.DropDown = new CommonDropDown<TableTextArgNew, PhotoDropDown>(photographDropDownSetup.GetItem(1), photographDropDownSetup.CreateDropDownItem, photographDropDownSetup.CreateTitleItem);
					UniTask val = photographDropDownSetup.DropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				photographDropDownSetup.DropDown.SetOnSelectCall(photographDropDownSetup.OnSelectChange);
				photographDropDownSetup.DropDown.SetOnOpenCall(photographDropDownSetup.OnDropDownOpen);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private CommonDropDown<TableTextArgNew, PhotoDropDown>? DropDown;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Start01");
	}

	public override void Initialize(EPhotoSetupValueType setupValueType)
	{
		SetupValueType = setupValueType;
		Refresh();
		RefreshRedDot();
	}

	public override void InitializeById(int setupId)
	{
		base.InitializeById(setupId);
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(IsPhotoSetupRedDotVisible());
		}
	}

	public override void Refresh()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			PhotoSetup value = SetupConfig.Value;
			if (value.Type == 2)
			{
				value = SetupConfig.Value;
				string name = value.Name;
				UUIText text = GetText(0);
				LguiUtil.Instance.SetLocalTextNew(text, name);
				RefreshDropDown();
			}
		}
	}

	private void RefreshDropDown()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhotoDropDown> photoDropDownDataList = PhotographConfig.Instance.GetPhotoDropDownDataList(SetupValueType);
		List<PhotoDropDown> list = new List<PhotoDropDown>();
		for (int i = 0; i < photoDropDownDataList.Count; i++)
		{
			PhotoDropDown item = photoDropDownDataList[i];
			if (item.IsShowInLowDevice || !Info.Instance.IsLowMemoryDevice)
			{
				list.Add(item);
			}
		}
		float? photographOption = PhotographModel.Instance.GetPhotographOption(SetupValueType);
		int defaultIndex = -1;
		for (int j = 0; j < list.Count; j++)
		{
			PhotoDropDown val = list[j];
			if ((float)val.Id == photographOption)
			{
				defaultIndex = j;
			}
		}
		DropDown.InitScroll(list, GetDropDownTextId, defaultIndex);
	}

	private TableTextArgNew GetDropDownTextId(PhotoDropDown data)
	{
		return new TableTextArgNew(data.TextId);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer = null;
	}

	private void OnDropDownOpen()
	{
		MarkPhotoSetupRedDotAsRead(() =>
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		});
	}

	private void OnSelectChange(int index, PhotoDropDown data)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PhotoSetup value;
		if (SetupValueType == EPhotoSetupValueType.ImageQuality)
		{
			PhotographController instance = PhotographController.Instance;
			value = SetupConfig.Value;
			instance.SetPhotographOption((EPhotoSetupValueType)value.ValueType, data.Id);
		}
		value = SetupConfig.Value;
		if (value.IsLocalStorage)
		{
			Dictionary<int, int> dictionary = LocalStorage.GetGlobal<Dictionary<int, int>>(ELocalStorageGlobalKey.PhotographSetupOption) ?? new Dictionary<int, int>();
			dictionary[(int)SetupValueType] = data.Id;
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.PhotographSetupOption, dictionary);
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
