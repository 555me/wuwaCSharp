using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class LordGymThird5LittleLoadingView : UiViewBase, IUiViewCameraBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandlePostLoadSceneAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSceneLoad;

		public LordGymThird5LittleLoadingView _003C_003E4__this;

		private void MoveNext()
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			LordGymThird5LittleLoadingView lordGymThird5LittleLoadingView = _003C_003E4__this;
			try
			{
				if (isSceneLoad)
				{
					LordGymModel.Instance.EnterLordGymThird5BossScene();
				}
				Nullable uiCameraMappingConfig = UiCameraConfig.Instance.GetUiCameraMappingConfig("LordGymThird5StartCamera");
				object obj;
				UiCameraMapping valueOrDefault;
				if (!uiCameraMappingConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					valueOrDefault = uiCameraMappingConfig.GetValueOrDefault();
					obj = valueOrDefault.DefaultUiCameraSettingsName;
				}
				string text = (string)obj;
				uiCameraMappingConfig = UiCameraConfig.Instance.GetUiCameraMappingConfig("LordGymThird5BossSelectView");
				object obj2;
				if (!uiCameraMappingConfig.HasValue)
				{
					obj2 = null;
				}
				else
				{
					valueOrDefault = uiCameraMappingConfig.GetValueOrDefault();
					obj2 = valueOrDefault.DefaultUiCameraSettingsName;
				}
				string text2 = (string)obj2;
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("startSettingsName", text ?? "");
					buffer[1] = ("bossSettingsName", text2 ?? "");
					instance.Error((ELogModule)107, (ELogAuthor)79, "[LordGymLittleLoading] camera settings name missing", (ReadOnlySpan<(string, object)>)buffer);
					lordGymThird5LittleLoadingView.CloseAndOpenBossSelectView();
				}
				else
				{
					lordGymThird5LittleLoadingView.BossSettingsName = text2;
					lordGymThird5LittleLoadingView.StartHandle = UiCameraModel.Instance.PushCameraHandleByHandleName(text, blend: false);
				}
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

	private UiCameraHandleData? StartHandle;

	private string? BossSettingsName;

	private bool IsAdvancing;

	public LordGymThird5LittleLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStartImplementImplement()
	{
		UiViewSequence.AddSequenceFinishEvent("Start", OnStartSequenceFinished);
	}

	protected override void OnHandleLoadScene()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!UiSceneManager.Instance.HasLordSkeletalHandle())
		{
			UiSceneManager.Instance.InitLordSkeletalHandle();
		}
		int initialLordEntranceId = GetInitialLordEntranceId();
		if (initialLordEntranceId > 0)
		{
			LordGymController.Instance.CreateLordModelByEntranceId();
			LordGymController.Instance.LoadLordModelByEntranceIdThird5(initialLordEntranceId, autoPlayMaterialAnimation: true, playBossAudio: true);
			LordGymModel.Instance.PreloadThird5SceneEffect(initialLordEntranceId);
		}
	}

	private int GetInitialLordEntranceId()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLordGymEntranceSetById.GetConfig((OpenParam as LordGymLordEntranceSelectViewParam)?.EntranceSetId ?? 0, true);
		if (!config.HasValue)
		{
			return 0;
		}
		LordGymEntranceSet value = config.Value;
		int lordEntranceListLength = value.LordEntranceListLength;
		if (lordEntranceListLength == 0)
		{
			return 0;
		}
		LordGymModel instance = LordGymModel.Instance;
		int num = 0;
		int num2 = 0;
		if (instance.EntranceEntityId > 0 && UiSceneManager.Instance.HasLordSkeletalHandle())
		{
			num2 = instance.EntranceEntityId;
			num = -1;
			for (int i = 0; i < lordEntranceListLength; i++)
			{
				value = config.Value;
				if (value.LordEntranceList(i) == num2)
				{
					num = i;
					break;
				}
			}
		}
		else
		{
			num2 = instance.LastChallengeLordEntranceId;
			if (num2 > 0)
			{
				num = -1;
				for (int j = 0; j < lordEntranceListLength; j++)
				{
					value = config.Value;
					if (value.LordEntranceList(j) == num2)
					{
						num = j;
						break;
					}
				}
			}
		}
		num = ((num >= 0) ? num : 0);
		value = config.Value;
		return value.LordEntranceList(num);
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__7))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSceneLoad = isSceneLoad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnStartSequenceFinished(string _)
	{
		if (!IsAdvancing && !string.IsNullOrEmpty(BossSettingsName))
		{
			IsAdvancing = true;
			LordGymModel.Instance.PlayThird5SceneEffect(GetInitialLordEntranceId());
			UiCameraModel.Instance.PushCameraHandleByHandleName(BossSettingsName, blend: true, playSequence: true, "10015", checkSameHandle: false, (UiCameraDefine.IFinishData handleData) =>
			{
				CloseAndOpenBossSelectView();
			});
			PlaySequence("Sync");
		}
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (StartHandle != null)
		{
			UiCameraModel.Instance.PopCameraHandle(StartHandle);
			StartHandle = null;
		}
	}

	private void CloseAndOpenBossSelectView()
	{
		LordGymLordEntranceSelectViewParam param = OpenParam as LordGymLordEntranceSelectViewParam;
		UiManager.Instance.CloseAndOpenView(EUiViewName.LordGymThird5LittleLoadingView, EUiViewName.LordGymThird5BossSelectView, param);
	}
}
