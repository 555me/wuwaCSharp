using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class GridEventChoice : UiPanelBase, IEventStepItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GridEventChoice _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GridEventChoice gridEventChoice = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					gridEventChoice.FinishItemInstance = new GridEventChoiceFinish();
					UniTask val = gridEventChoice.FinishItemInstance.CreateByActorAsync(((UActorComponent)gridEventChoice.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
	private struct _003CRefresh_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GridEventChoice _003C_003E4__this;

		public IList<EventOption> options;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Expected Obj, but got Unknown
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GridEventChoice CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_030a;
				}
				CS_0024_003C_003E8__locals13.CanInteract = false;
				Nullable rogueEventStepById = MapRogueConfig.Instance.GetRogueEventStepById(CS_0024_003C_003E8__locals13.StepId);
				if (rogueEventStepById.HasValue)
				{
					RogueResEventStep value = rogueEventStepById.Value;
					bool flag = !StringUtils.IsEmpty(value.TitleKey);
					value = rogueEventStepById.Value;
					bool flag2 = !StringUtils.IsEmpty(value.TextKey);
					CS_0024_003C_003E8__locals13.GetItem(0).SetUIActive(flag | flag2);
					value = rogueEventStepById.Value;
					string titleKey = value.TitleKey;
					value = rogueEventStepById.Value;
					CS_0024_003C_003E8__locals13.SetTitle(titleKey, value.TagColor);
					UUIText text = CS_0024_003C_003E8__locals13.GetText(4);
					if (flag2)
					{
						LguiUtil instance = LguiUtil.Instance;
						value = rogueEventStepById.Value;
						instance.SetLocalTextNew(text, value.TextKey);
					}
					((UUIItem)text).SetUIActive(flag2);
					CS_0024_003C_003E8__locals13.ToggleDataMap.Clear();
					List<IToggleItemData> list = new List<IToggleItemData>();
					int num2 = -1;
					for (int i = 0; i < options.Count; i++)
					{
						EventOption val2 = options[i];
						int configId = val2.ConfigId;
						Nullable rogueEventStepById2 = MapRogueConfig.Instance.GetRogueEventStepById(configId);
						if (rogueEventStepById2.HasValue)
						{
							if (val2.MustSelect)
							{
								num2 = i;
							}
							CondInfo condInfo = val2.CondInfo;
							bool flag3 = ((condInfo != null && condInfo.Id != 0) ? 1 : 0) > (false ? 1 : 0);
							bool flag4 = !flag3 || val2.CondInfo.Current >= val2.CondInfo.Target;
							ToggleItemData toggleItemData = new ToggleItemData
							{
								Id = configId
							};
							value = rogueEventStepById2.Value;
							toggleItemData.Icon = value.Icon;
							value = rogueEventStepById2.Value;
							toggleItemData.TitleId = value.TitleKey;
							value = rogueEventStepById2.Value;
							toggleItemData.DescId = value.TextKey;
							toggleItemData.IsDisabled = !flag4;
							object progressId;
							if (!flag3)
							{
								progressId = null;
							}
							else
							{
								value = rogueEventStepById2.Value;
								progressId = value.ProcessText;
							}
							toggleItemData.ProgressId = (string?)progressId;
							toggleItemData.ProgressParams = ((!flag3) ? null : new string[2]
							{
								val2.CondInfo.Current.ToString(),
								val2.CondInfo.Target.ToString()
							});
							ToggleItemData toggleItemData2 = toggleItemData;
							list.Add(toggleItemData2);
							CS_0024_003C_003E8__locals13.ToggleDataMap.Add(configId, toggleItemData2);
						}
					}
					if (num2 >= 0)
					{
						for (int j = 0; j < list.Count; j++)
						{
							list[j].IsDisabled = num2 != j;
						}
					}
					UniTask val3 = CS_0024_003C_003E8__locals13.ToggleLayout.RefreshByDataAsync(list, playGridAnim: true);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_030a;
				}
				goto end_IL_000e;
				IL_030a:
				val.GetResult();
				CS_0024_003C_003E8__locals13.SetActive(visibility: true);
				TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					CS_0024_003C_003E8__locals13.CanInteract = true;
					CS_0024_003C_003E8__locals13.CanInteractCallback?.Invoke(CS_0024_003C_003E8__locals13.StepId, CS_0024_003C_003E8__locals13.StepType);
				}), (float)(ConfigCommonParamById.GetIntConfig("MapRogueEventChoiceForbiddenDuration") ?? 100), (Stat)null, (string)null, true, 1f);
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

	protected GenericLayout<GridEventChoiceToggle, IToggleItemData>? ToggleLayout;

	protected Dictionary<int, IToggleItemData> ToggleDataMap = new Dictionary<int, IToggleItemData>();

	protected GridEventChoiceFinish? FinishItemInstance;

	private bool CanInteract;

	public Action<int, int>? ExecuteStep { get; set; }

	public int StepId { get; }

	public EStepType StepType { get; }

	public Action<int, EStepType>? CanInteractCallback { get; set; }

	public GridEventChoice(int stepId, EStepType stepType = EStepType.Choose)
	{
		StepId = stepId;
		StepType = stepType;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ToggleLayout = new GenericLayout<GridEventChoiceToggle, IToggleItemData>((UUILayoutBase)(object)GetVerticalLayout(5), OnCreateToggleItem);
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__22))]
	public UniTask Refresh(IList<EventOption> options)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.options = options;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetTitle(string tagId, string? tagColor = null)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(2);
		UUISprite sprite = GetSprite(3);
		UUIItem item = GetItem(1);
		if (StringUtils.IsEmpty(tagId))
		{
			item.SetUIActive(false);
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(text, tagId);
		if (tagColor != null)
		{
			FColor color = FColor.FromHex(tagColor);
			((UUIItem)sprite).SetColor(color);
		}
		item.SetUIActive(true);
	}

	public void MaskClick()
	{
	}

	private GridEventChoiceToggle OnCreateToggleItem()
	{
		return new GridEventChoiceToggle
		{
			OnExtendToggleStateChanged = OnExtendToggleStateChanged,
			OnCanExecuteChangeFunc = OnCanExecuteChangeFunc
		};
	}

	private void OnExtendToggleStateChanged(EToggleState state, int optionId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0 && ToggleDataMap.TryGetValue(optionId, out IToggleItemData value))
		{
			FinishItemInstance.Refresh(value);
			UUIItem? rootUiItem = ToggleLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(false);
			}
			FinishItemInstance.SetActive(visibility: true);
			ExecuteStep?.Invoke(StepId, optionId);
		}
	}

	private bool OnCanExecuteChangeFunc(EToggleState state, int optionId)
	{
		return CanInteract;
	}
}
