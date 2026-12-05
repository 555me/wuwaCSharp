using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineTipsPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseAndHideAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineTipsPanel questMultiLineTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (questMultiLineTipsPanel.SequencePlayer == null)
					{
						goto IL_0093;
					}
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = questMultiLineTipsPanel.SequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAndHideAsync_003Ed__11>(ref val2, ref this);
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
				goto IL_0093;
				IL_0093:
				questMultiLineTipsPanel.SetUiActive(visibility: false);
				questMultiLineTipsPanel.HideCallback?.Invoke();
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
	private struct _003CShowAndPlayStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineTipsPanel questMultiLineTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				questMultiLineTipsPanel.SetUiActive(visibility: true);
				if (questMultiLineTipsPanel.SequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = questMultiLineTipsPanel.SequencePlayer.PlaySequenceAsync("Start", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowAndPlayStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0098;
				}
				goto end_IL_000e;
				IL_0098:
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

	private QuestMultiLineComponentData? ComponentData;

	private Action? HideCallback;

	private Func<bool>? HideSelfBtnInterceptor;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUITexture)),
			(8, typeof(UUISprite)),
			(9, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(HideSelf)) };
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void RefreshTips(QuestMultiLineComponentData componentData)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		ComponentData = componentData;
		bool flag = QuestMultiLineUtils.IsMultiPersonAvatar(ComponentData);
		((UUIItem)GetTexture(0)).SetUIActive(!flag);
		((UUIItem)GetTexture(9)).SetUIActive(flag);
		if (flag)
		{
			SetTextureByPath(QuestMultiLineUtils.GetMultiPersonAvatarTexture(ComponentData), GetTexture(9));
		}
		else
		{
			SetTextureByPath(QuestMultiLineUtils.GetComponentIconTexture(ComponentData), GetTexture(0));
		}
		string headIconBgInTip = ComponentData.HeadIconBgInTip;
		if (!string.IsNullOrEmpty(headIconBgInTip))
		{
			((UUIItem)GetSprite(8)).SetUIActive(true);
			SetSpriteByPath(headIconBgInTip, GetSprite(8), setSize: false);
		}
		else
		{
			((UUIItem)GetSprite(8)).SetUIActive(false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), ComponentData.TipsTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), ComponentData.TipsArea);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), ComponentData.TipsStatusDesc);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), ComponentData.TipsDesc);
		QuestComponentStatusType value = QuestMultiLineConfig.GetComponentStatusConfigById(ComponentData.StatusType).Value;
		string statusIcon = value.StatusIcon;
		if (!string.IsNullOrEmpty(statusIcon))
		{
			((UUIItem)GetSprite(3)).SetUIActive(true);
			SetSpriteByPath(statusIcon, GetSprite(3), setSize: false);
		}
		else
		{
			((UUIItem)GetSprite(3)).SetUIActive(false);
		}
	}

	public void SetHideCallback(Action? callback)
	{
		HideCallback = callback;
	}

	public void SetHideSelfBtnInterceptor(Func<bool>? interceptor)
	{
		HideSelfBtnInterceptor = interceptor;
	}

	[AsyncStateMachine(typeof(_003CShowAndPlayStartAsync_003Ed__10))]
	public UniTask ShowAndPlayStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowAndPlayStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowAndPlayStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAndHideAsync_003Ed__11))]
	public UniTask PlayCloseAndHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAndHideAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAndHideAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideSelf()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Func<bool>? hideSelfBtnInterceptor = HideSelfBtnInterceptor;
		if (hideSelfBtnInterceptor == null || !hideSelfBtnInterceptor())
		{
			PlayCloseAndHideAsync();
			AudioSystem.Instance.PostEvent("play_ui_ia_com_close");
		}
	}
}
