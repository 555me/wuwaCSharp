using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class TaskEndTipsView : GenericPromptFloatTipsBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TaskEndTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TaskEndTipsView taskEndTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				}
				if (taskEndTipsView._viewData != null && TaskEndIconSp.TryGetValue(taskEndTipsView._viewData.QuestType, out string value))
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
					UUISprite sprite = taskEndTipsView.GetSprite(2);
					if (!string.IsNullOrEmpty(resourcePath) && sprite != null)
					{
						((UUIItem)sprite).SetUIActive(true);
						UniTask val2 = taskEndTipsView.SetSpriteAsync(resourcePath, sprite, setSize: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_00d0;
					}
					if (sprite != null)
					{
						((UUIItem)sprite).SetUIActive(false);
					}
				}
				goto end_IL_000e;
				IL_00d0:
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

	private const int IconIndex = 2;

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EQuestCommonTipType, string> TaskEndIconSp = new Dictionary<EQuestCommonTipType, string>
	{
		{
			(EQuestCommonTipType)0,
			"SP_IconMap_Task_02_3_UI"
		},
		{
			(EQuestCommonTipType)1,
			"SP_IconMap_Task_03_3_UI"
		},
		{
			(EQuestCommonTipType)2,
			"SP_IconMap_Task_11_3_UI"
		},
		{
			(EQuestCommonTipType)3,
			"SP_IconMap_Task_10_4_UI"
		},
		{
			(EQuestCommonTipType)4,
			"SP_IconMap_Task_14_3_UI"
		},
		{
			(EQuestCommonTipType)5,
			"SP_IconMap_Task_06_UI"
		},
		{
			(EQuestCommonTipType)6,
			"SP_IconMap_Task_18_3_UI"
		}
	};

	private TaskEndTipsViewData? _viewData;

	public TaskEndTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUISprite)));
	}

	protected override void OnBeforeCreate()
	{
		_viewData = OpenParam as TaskEndTipsViewData;
		TaskEndTipsViewData? viewData = _viewData;
		float? duration = ((viewData != null && viewData.Duration.HasValue) ? new float?(_viewData.Duration.Value) : ((float?)null));
		PromptParamHub<object> openParam = new PromptParamHub<object>
		{
			TypeId = 12,
			Duration = duration
		};
		OpenParam = openParam;
		base.OnBeforeCreate();
		OpenParam = _viewData;
	}

	protected override void SetMainText(params IReadOnlyList<object?> param)
	{
		if (_viewData != null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(MainText, _viewData.TipTextKey);
		}
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
		UUIText? extraText = ExtraText;
		if (extraText != null)
		{
			((UUIItem)extraText).SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
