using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class LordGymFourthLittleLoadingView : UiViewBase, IUiViewCameraBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandlePostLoadSceneAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSceneLoad;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (isSceneLoad)
					{
						LordGymModel.Instance.EnterLordGymFourthBossScene();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__5>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private bool IsAdvancing;

	public LordGymFourthLittleLoadingView(UiViewInfo viewInfo)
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
			LordGymController.Instance.LoadLordModelByEntranceIdFourth(initialLordEntranceId, autoPlayMaterialAnimation: true, playBossAudio: true);
			LordGymModel.Instance.PreloadFourthSceneEffect(initialLordEntranceId);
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

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__5))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isSceneLoad = isSceneLoad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnStartSequenceFinished(string _)
	{
		if (!IsAdvancing)
		{
			IsAdvancing = true;
			LordGymModel.Instance.PlayFourthSceneEffect(GetInitialLordEntranceId());
			CloseAndOpenBossSelectView();
			PlaySequence("Sync");
		}
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
	}

	private void CloseAndOpenBossSelectView()
	{
		LordGymLordEntranceSelectViewParam param = OpenParam as LordGymLordEntranceSelectViewParam;
		UiManager.Instance.CloseAndOpenView(EUiViewName.LordGymFourthLittleLoadingView, EUiViewName.LordGymFourthBossSelectView, param);
	}
}
