using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FreeRunningQteView(UiViewInfo viewInfo) : PanelQteView(viewInfo)
{
	private enum EPadChildType
	{
		AnimItem,
		BtnClick,
		Icon
	}

	private enum EDesktopChildType
	{
		AnimItem,
		KeyItemContainer,
		KeyItem,
		Icon,
		BtnClick
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadIcon_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FreeRunningQteView _003C_003E4__this;

		public TSoftObjectPtr<ULGUITexturePackerSpriteData> iconRef;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FreeRunningQteView freeRunningQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FreeRunningQteView freeRunningQteView2 = _003C_003E4__this;
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					TSoftObjectPtr<ULGUITexturePackerSpriteData> val = iconRef;
					string iconPath = ((val != null) ? ((FSoftObjectPtr)val).ToAssetPathName() : null);
					if (!string.IsNullOrEmpty(iconPath))
					{
						ResourceSystem.Instance.LoadAsync<ULGUITexturePackerSpriteData>(iconPath, (Action<ULGUITexturePackerSpriteData, string>)((ULGUITexturePackerSpriteData? sprite, string _) =>
						{
							if (sprite == null)
							{
								Log.Instance.Error((ELogModule)199, (ELogAuthor)68, "QTE加载图标失败, iconPath[" + iconPath + "]", default(ReadOnlySpan<(string, object)>));
							}
							else
							{
								UUISprite? iconItem = freeRunningQteView2.IconItem;
								if (iconItem != null)
								{
									((UUISpriteBase)iconItem).SetSprite((ULGUISpriteData_BaseObject)(object)sprite, false);
								}
								promise.TrySetResult();
							}
						}), 100, freeRunningQteView.MemoryTag);
					}
					else
					{
						Log.Instance.Error((ELogModule)199, (ELogAuthor)68, "QTE图标路径不存在", default(ReadOnlySpan<(string, object)>));
						promise.TrySetResult();
					}
					UniTask task = promise.Task;
					val2 = task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadIcon_003Ed__26>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FreeRunningQteView _003C_003E4__this;

		private UUISprite _003Cicon_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FreeRunningQteView freeRunningQteView = _003C_003E4__this;
			try
			{
				UniTask val;
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						if (!freeRunningQteView.IsMobile)
						{
							UUIItem item = freeRunningQteView.GetItem(2);
							if (item != null)
							{
								freeRunningQteView.KeyItem = new CombineKeyItem();
								val = freeRunningQteView.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
									return;
								}
								goto IL_00a1;
							}
						}
						goto IL_00a8;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a1;
				IL_0145:
				val2.GetResult();
				((UUIItem)_003Cicon_003E5__2).SetUIActive(true);
				goto IL_0158;
				IL_0158:
				freeRunningQteView.IsQteStart = false;
				freeRunningQteView.IsQteInteractive = false;
				goto end_IL_000e;
				IL_00a8:
				_003Cicon_003E5__2 = freeRunningQteView.GetSprite(freeRunningQteView.IsMobile ? 2 : 3);
				PanelQteContext context = PanelQteModel.Instance.GetContext();
				if (_003Cicon_003E5__2 != null)
				{
					freeRunningQteView.IconItem = _003Cicon_003E5__2;
					val = freeRunningQteView.LoadIcon(context.Config.Icon);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
						return;
					}
					goto IL_0145;
				}
				goto IL_0158;
				IL_00a1:
				val2.GetResult();
				goto IL_00a8;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cicon_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cicon_003E5__2 = null;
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

	private CombineKeyItem? KeyItem;

	private TimerHandle? DelayTimer;

	private UUIItem? AnimItem;

	private UUIButtonComponent? BtnClick;

	private UUISprite? IconItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private Number LoopDuration = Number.op_Implicit(0);

	private bool HasBindAction;

	private string QteAction = string.Empty;

	private bool IsQteInteractive;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		if (IsMobile)
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (2, typeof(UUISprite));
			ComponentRegisterInfos = list;
		}
		else
		{
			int num2 = 5;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			num++;
			span[num] = (3, typeof(UUISprite));
			num++;
			span[num] = (4, typeof(UUIButtonComponent));
			ComponentRegisterInfos = list2;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (IsMobile)
		{
			AnimItem = GetItem(0);
			BtnClick = GetButton(1);
			UUIButtonComponent? btnClick = BtnClick;
			if (btnClick != null)
			{
				btnClick.OnPointDownCallBack.Bind((Action)OnPress);
			}
		}
		else
		{
			AnimItem = GetItem(0);
			BtnClick = GetButton(4);
			UUIButtonComponent? btnClick2 = BtnClick;
			if (btnClick2 != null)
			{
				((UActorComponent)btnClick2).SetActive(false, false);
			}
		}
		LevelSequencePlayer = new LevelSequencePlayer(AnimItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		InitQteData();
	}

	protected override void OnAfterPlayStartSequence()
	{
		OnViewSequenceEndEvent();
	}

	protected override void OnBeforeDestroyImplement()
	{
		LevelSequencePlayer?.Clear();
	}

	private void OnViewSequenceEndEvent()
	{
		if (!IsQteEnd)
		{
			UUIItem? animItem = AnimItem;
			if (animItem != null)
			{
				animItem.SetUIActive(true);
			}
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (!(sequenceName == "Start") || IsQteEnd)
		{
			return;
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
		if (LoopDuration > Number.op_Implicit(0))
		{
			if (IsPause)
			{
				SetPlayRate("Loop", 0f);
			}
			else
			{
				SetPlayRate("Loop", 1f / Number.op_Implicit(LoopDuration));
			}
		}
		int handleId = (int)(OpenParam ?? ((object)0));
		PanelQteModel.Instance.ResetLeftTime(handleId);
		if (!IsMobile)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			KeyItem?.Show();
		}
		IsQteStart = true;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (PanelQteModel.Instance.IsInQte != true)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)68, "界面打开时qte已经结束了", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.FreeRunningQteView);
		}
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		ResumeQte();
	}

	protected override void OnBeforeHide()
	{
		PauseQte();
		base.OnBeforeHide();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		if (IsMobile)
		{
			UUIButtonComponent? btnClick = BtnClick;
			if (btnClick != null)
			{
				((FScriptDelegate)btnClick.OnPointDownCallBack).Unbind();
			}
		}
		StopDelayTimer();
	}

	protected override void RefreshVisible()
	{
	}

	private void StopDelayTimer()
	{
		if (DelayTimer != null)
		{
			TimerSystem.Instance.Remove(DelayTimer);
			DelayTimer = null;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadIcon_003Ed__26))]
	private UniTask LoadIcon(TSoftObjectPtr<ULGUITexturePackerSpriteData>? iconRef)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadIcon_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.iconRef = iconRef;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadIcon_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitQteData()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)(OpenParam ?? ((object)0));
		if (PanelQteModel.Instance.IsInQte != true)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)68, "界面打开时qte已经结束了", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.FreeRunningQteView);
			return;
		}
		PanelQteContext context = PanelQteModel.Instance.GetContext();
		if (num != context.QteHandleId)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)68, "qte handleId 不匹配", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.FreeRunningQteView);
			return;
		}
		LoopDuration = Number.op_Implicit(context.Config.Duration);
		QteAction = context.Config.Action;
		IsQteInteractive = true;
		EventSystem.Instance.Emit(EEventName.FreeRunningQteStart, QteAction);
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnTriggerUiTimeDilation);
		BindAction();
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnTriggerUiTimeDilation);
		UnbindAction();
	}

	private void BindAction()
	{
		if (!HasBindAction)
		{
			HasBindAction = true;
			if (!IsMobile)
			{
				PanelQteContext context = PanelQteModel.Instance.GetContext();
				QteAction = context.Config.Action;
				KeyItem?.RefreshAction(QteAction);
				InputDistributeController.Instance.BindAction(QteAction, OnInputCallback);
			}
		}
	}

	private void UnbindAction()
	{
		if (HasBindAction)
		{
			HasBindAction = false;
			if (!IsMobile)
			{
				InputDistributeController.Instance.UnBindAction(QteAction, OnInputCallback);
				QteAction = string.Empty;
			}
		}
	}

	private void OnTriggerUiTimeDilation()
	{
		if (Time.Instance.TimeDilation == 0f)
		{
			PauseQte();
		}
		else
		{
			ResumeQte();
		}
	}

	private bool IsValidInput()
	{
		if (IsQteEnd || (!IsQteStart && !IsQteInteractive))
		{
			return false;
		}
		if (QteAction == "幻象1")
		{
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				return false;
			}
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (val == null)
			{
				return false;
			}
			RoleSceneInteractComponent component = val.GetComponent<RoleSceneInteractComponent>();
			if (component == null || !component.CanActivateFixHook())
			{
				return false;
			}
		}
		return true;
	}

	private void OnInputCallback(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		if (IsValidInput() && actionType == InputDistributeDefine.EActionType.Press)
		{
			OnInput();
		}
	}

	private void OnPress()
	{
		if (IsValidInput())
		{
			OnInput();
		}
	}

	private void OnInput()
	{
		int handleId = (int)(OpenParam ?? ((object)0));
		PanelQteModel.Instance.SetQteResult(handleId, success: true);
		PanelQteController.Instance.StopQte(handleId);
	}

	protected override void HandleQteEnd()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		if (DelayTimer == null)
		{
			if (!IsMobile)
			{
				GetItem(1).SetUIActive(false);
			}
			LevelSequencePlayer?.StopCurrentSequence();
			if (PanelQteModel.Instance.IsQteSuccess())
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Success");
			}
			else
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Fail");
			}
			DelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				DelayTimer = null;
				UiManager.Instance.CloseView(EUiViewName.FreeRunningQteView);
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void SetPlayRate(string sequenceName, float playRate)
	{
		AActor owner = ((UActorComponent)AnimItem).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		if (obj == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj).GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
			}
		}
	}

	private void PauseQte()
	{
		IsPause = true;
		if (DelayTimer != null)
		{
			DelayTimer.Pause();
		}
		SetPlayRate("Loop", 0f);
	}

	private void ResumeQte()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (IsPause)
		{
			if (DelayTimer != null)
			{
				DelayTimer.Resume();
			}
			SetPlayRate("Loop", 1f / Number.op_Implicit(LoopDuration));
			IsPause = false;
		}
	}
}
