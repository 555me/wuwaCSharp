using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteSelectOptionPanel : CommonQteItemBase<CommonQteSelectOptionContext>
{
	private enum EDesktopChildType
	{
		DesktopOptionItem1,
		DesktopOptionItem2,
		DesktopOptionItem3,
		DesktopOptionItem4,
		DesktopOptionPanel,
		GamepadOptionPanel,
		GamepadOptionItem1,
		GamepadOptionItem2,
		GamepadOptionItem3,
		GamepadOptionItem4,
		DesktopProgressPanel,
		DesktopProgressBar,
		GamepadProgressPanel,
		GamepadProgressBar,
		DesktopOffsetPanel,
		GamepadOffsetPanel,
		AttachRootItem
	}

	private enum EMobileChildType
	{
		OptionItem1,
		OptionItem2,
		OptionItem3,
		OptionItem4,
		ProgressPanel,
		ProgressBar,
		OffsetPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteSelectOptionPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteSelectOptionPanel commonQteSelectOptionPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0258;
				}
				SCommonQte_SelectOption sCommonQte_SelectOption = CommonQteModel.Instance?.GetCommonQteConfig(commonQteSelectOptionPanel.PreloadQteId)?.BaseConfig?.SelectOptionConfig;
				if ((UnrealScriptStructProxy)(object)sCommonQte_SelectOption != (UnrealScriptStructProxy)null)
				{
					List<UniTask> list = new List<UniTask>();
					TArray<SCommonQteButton> uIConfigList = sCommonQte_SelectOption.UIConfigList;
					int num2 = Math.Min(4, uIConfigList.Num());
					bool flag = Info.Instance.IsInTouch();
					UUIItem[] array = null;
					UUIItem[] array2 = null;
					if (flag)
					{
						array = new UUIItem[4]
						{
							commonQteSelectOptionPanel.GetItem(0),
							commonQteSelectOptionPanel.GetItem(1),
							commonQteSelectOptionPanel.GetItem(2),
							commonQteSelectOptionPanel.GetItem(3)
						};
					}
					else
					{
						array = new UUIItem[4]
						{
							commonQteSelectOptionPanel.GetItem(0),
							commonQteSelectOptionPanel.GetItem(1),
							commonQteSelectOptionPanel.GetItem(2),
							commonQteSelectOptionPanel.GetItem(3)
						};
						array2 = new UUIItem[4]
						{
							commonQteSelectOptionPanel.GetItem(6),
							commonQteSelectOptionPanel.GetItem(7),
							commonQteSelectOptionPanel.GetItem(8),
							commonQteSelectOptionPanel.GetItem(9)
						};
					}
					for (int i = 0; i < num2; i++)
					{
						SCommonQteButton config = uIConfigList.Get(i);
						UUIItem val2 = array[i];
						CommonQteSelectOptionItem commonQteSelectOptionItem = new CommonQteSelectOptionItem();
						commonQteSelectOptionItem.Init(i, config, commonQteSelectOptionPanel);
						commonQteSelectOptionPanel.OptionItemList.Add(commonQteSelectOptionItem);
						list.Add(commonQteSelectOptionItem.CreateByActorAsync(((UActorComponent)val2).GetOwner()));
						if (array2 != null)
						{
							UUIItem val3 = array2[i];
							CommonQteSelectOptionItem commonQteSelectOptionItem2 = new CommonQteSelectOptionItem();
							commonQteSelectOptionItem2.Init(i, config, commonQteSelectOptionPanel);
							commonQteSelectOptionPanel.GamepadOptionItemList.Add(commonQteSelectOptionItem2);
							list.Add(commonQteSelectOptionItem2.CreateByActorAsync(((UActorComponent)val3).GetOwner()));
						}
					}
					for (int j = num2; j < array.Length; j++)
					{
						UUIItem obj = array[j];
						if (obj != null)
						{
							obj.SetUIActive(false);
						}
					}
					if (array2 != null)
					{
						for (int k = num2; k < array2.Length; k++)
						{
							UUIItem obj2 = array2[k];
							if (obj2 != null)
							{
								obj2.SetUIActive(false);
							}
						}
					}
					UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0258;
				}
				goto end_IL_000e;
				IL_0258:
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

	private const int MAX_OPTION_NUM = 4;

	private const int OPTION_ITEM_OFFSET = 112;

	private int PreloadQteId;

	private readonly List<CommonQteSelectOptionItem> OptionItemList = new List<CommonQteSelectOptionItem>();

	private readonly List<CommonQteSelectOptionItem> GamepadOptionItemList = new List<CommonQteSelectOptionItem>();

	private UUISliderComponent? ProgressBar;

	private UUISliderComponent? GamepadProgressBar;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		if (Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos = new List<(int, Type)>
			{
				(0, typeof(UUIItem)),
				(1, typeof(UUIItem)),
				(2, typeof(UUIItem)),
				(3, typeof(UUIItem)),
				(4, typeof(UUIItem)),
				(5, typeof(UUISliderComponent)),
				(6, typeof(UUIItem))
			};
			return;
		}
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUISliderComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUISliderComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem))
		};
	}

	public override void SetPreloadQte(int qteId)
	{
		PreloadQteId = qteId;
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

	protected override void OnStart()
	{
		base.OnStart();
		if (Info.Instance.IsInTouch())
		{
			ProgressBar = GetSlider(5);
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			ProgressBar = GetSlider(11);
			GamepadProgressBar = GetSlider(13);
			UUIItem? item2 = GetItem(10);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			SetAttachRootItem(GetItem(16));
		}
		InitOptionItemOffset();
		RefreshOnInputControllerChange();
		SetUiActive(visibility: false);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		foreach (CommonQteSelectOptionItem optionItem in OptionItemList)
		{
			optionItem.Destroy();
		}
		OptionItemList.Clear();
		foreach (CommonQteSelectOptionItem gamepadOptionItem in GamepadOptionItemList)
		{
			gamepadOptionItem.Destroy();
		}
		GamepadOptionItemList.Clear();
	}

	private void OnInputControllerChange(EInputControllerType _1, EInputControllerType _2)
	{
		RefreshOnInputControllerChange();
	}

	protected void RefreshOnInputControllerChange()
	{
		if (GamepadOptionItemList.Count == 0)
		{
			return;
		}
		bool flag = Info.Instance.IsInGamepad();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(15);
		if (item4 != null)
		{
			item4.SetUIActive(flag);
		}
		CommonQteSelectOptionContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && !commonQteContext.IsPermanent)
		{
			UUIItem? item5 = GetItem(10);
			if (item5 != null)
			{
				item5.SetUIActive(!flag);
			}
			UUIItem? item6 = GetItem(12);
			if (item6 != null)
			{
				item6.SetUIActive(flag);
			}
		}
		else
		{
			UUIItem? item7 = GetItem(10);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
			UUIItem? item8 = GetItem(12);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
		}
	}

	private void InitOptionItemOffset()
	{
		switch (OptionItemList.Count)
		{
		case 2:
			OptionItemList[0].SetAnchorOffsetX(112f);
			break;
		case 3:
			OptionItemList[1].SetAnchorOffsetX(112f);
			break;
		case 4:
			OptionItemList[1].SetAnchorOffsetX(112f);
			OptionItemList[2].SetAnchorOffsetX(112f);
			break;
		}
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteSelectOptionContext;
	}

	public override void SetQteContext(CommonQteContextBase context)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (!(context is CommonQteSelectOptionContext commonQteSelectOptionContext))
		{
			return;
		}
		QteHandle = context.HandleId;
		CommonQteContext = commonQteSelectOptionContext;
		if (!commonQteSelectOptionContext.IsPermanent)
		{
			if (Info.Instance.IsInTouch())
			{
				UUIItem? item = GetItem(4);
				if (item != null)
				{
					item.SetUIActive(true);
				}
			}
			else
			{
				UUIItem? item2 = GetItem(10);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
				UUIItem? item3 = GetItem(12);
				if (item3 != null)
				{
					item3.SetUIActive(true);
				}
			}
		}
		if (commonQteSelectOptionContext.IsAttachToActor())
		{
			if (Info.Instance.IsInTouch())
			{
				UUIItem? item4 = GetItem(6);
				if (item4 != null)
				{
					item4.SetAnchorOffset(Vector2D.ZeroVector);
				}
			}
			else
			{
				UUIItem? item5 = GetItem(14);
				if (item5 != null)
				{
					item5.SetAnchorOffset(Vector2D.ZeroVector);
				}
				UUIItem? item6 = GetItem(15);
				if (item6 != null)
				{
					item6.SetAnchorOffset(Vector2D.ZeroVector);
				}
			}
		}
		foreach (CommonQteSelectOptionItem optionItem in OptionItemList)
		{
			optionItem.SetQteContext(context);
		}
		foreach (CommonQteSelectOptionItem gamepadOptionItem in GamepadOptionItemList)
		{
			gamepadOptionItem.SetQteContext(context);
		}
		SetQteActive(context);
		PlayQteStart();
	}

	protected override void OnPlayQteStart()
	{
		IsQteStart = true;
		IsQteInteractive = true;
		SetUiActive(visibility: true);
		foreach (CommonQteSelectOptionItem optionItem in OptionItemList)
		{
			optionItem.PlayQteStart();
		}
		foreach (CommonQteSelectOptionItem gamepadOptionItem in GamepadOptionItemList)
		{
			gamepadOptionItem.PlayQteStart();
		}
	}

	protected override void OnHandleQteEnd()
	{
		foreach (CommonQteSelectOptionItem item in new List<CommonQteSelectOptionItem>(OptionItemList))
		{
			item.PlayQteEnd();
		}
		foreach (CommonQteSelectOptionItem item2 in new List<CommonQteSelectOptionItem>(GamepadOptionItemList))
		{
			item2.PlayQteEnd();
		}
	}

	public void OnOptionItemPlayEnded(CommonQteSelectOptionItem optionItem)
	{
		int num = OptionItemList.IndexOf(optionItem);
		if (num != -1)
		{
			OptionItemList.RemoveAt(num);
		}
		else if (GamepadOptionItemList.Count > 0)
		{
			int num2 = GamepadOptionItemList.IndexOf(optionItem);
			if (num2 != -1)
			{
				GamepadOptionItemList.RemoveAt(num2);
			}
		}
		if (OptionItemList.Count == 0 && GamepadOptionItemList.Count == 0)
		{
			Destroy();
		}
	}

	protected override void OnTickQteItem(float delta)
	{
		if (!CommonQteContext.IsPermanent)
		{
			float num = CommonQteContext?.GetRemainingTimeProgress() ?? 1f;
			UUISliderComponent? progressBar = ProgressBar;
			if (progressBar != null)
			{
				progressBar.SetValue(num, true);
			}
			UUISliderComponent? gamepadProgressBar = GamepadProgressBar;
			if (gamepadProgressBar != null)
			{
				gamepadProgressBar.SetValue(num, true);
			}
		}
	}

	protected override bool IsUseBaseAction()
	{
		return false;
	}
}
