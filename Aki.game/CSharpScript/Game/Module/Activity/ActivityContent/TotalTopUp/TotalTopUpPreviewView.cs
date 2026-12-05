using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPreviewView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUpPreviewView _003C_003E4__this;

		private ITotalTopUpPreviewViewParam _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPreviewView totalTopUpPreviewView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				}
				_003Cparam_003E5__2 = totalTopUpPreviewView.OpenParam as ITotalTopUpPreviewViewParam;
				if (_003Cparam_003E5__2 != null)
				{
					List<UniTask> list = new List<UniTask>();
					totalTopUpPreviewView.CaptionItem = new PopupCaptionItem(totalTopUpPreviewView.GetItem(0));
					totalTopUpPreviewView.CaptionItem.SetCloseCallBack(totalTopUpPreviewView.OnClickedCloseButton);
					totalTopUpPreviewView.CaptionItem.SetHelpBtnActive(state: false);
					TotalTopUpReward rewardConfig = _003Cparam_003E5__2.RewardConfig;
					string previewContentId = rewardConfig.PreviewContentId;
					if (string.IsNullOrEmpty(previewContentId))
					{
						TotalTopUpUtil.Error("奖励预览内容路径为空", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						if (TotalTopUpViewDefine.Instance.TotalTopUpPreviewSubViewConstructorMap.TryGetValue((ETotalTopUpPreviewFunction)rewardConfig.PreviewFunction, out Func<TotalTopUpPreviewSubView> value))
						{
							totalTopUpPreviewView.SubView = value();
							UniTask item = totalTopUpPreviewView.SubView.CreateByResourceIdAsync(previewContentId, totalTopUpPreviewView.GetItem(1));
							list.Add(item);
							UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
								return;
							}
							goto IL_0170;
						}
						TotalTopUpUtil.Error("未找到奖励预览子界面构造函数", ("Function", (object)rewardConfig.PreviewFunction));
					}
				}
				goto end_IL_000e;
				IL_0170:
				val.GetResult();
				totalTopUpPreviewView.SubView.SetUiActive(visibility: true);
				totalTopUpPreviewView.SubView.ShowPreview(_003Cparam_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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

	private TotalTopUpPreviewSubView? SubView;

	public TotalTopUpPreviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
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

	private void OnClickedCloseButton()
	{
		CloseMe();
	}
}
