using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemInformationView : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenSystemBoard inParams;

		public GeneralContext context;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017e;
				}
				CustomPromise<bool> customPromise = new CustomPromise<bool>();
				TOpenViewCallBack finishCallback = (bool isSuccess, int _) =>
				{
					customPromise.SetResult(isSuccess);
				};
				OpenSystemParam param = new OpenSystemParam
				{
					FadeBeforeHide = (inParams.FadeInScreenWhenClose == true)
				};
				IInformationViewConfig informationViewConfig = inParams.InformationViewConfig;
				int valueOrDefault = ((informationViewConfig != null) ? informationViewConfig.InfoDisplayGroup : ((int?)null)).GetValueOrDefault();
				bool flag = false;
				if (valueOrDefault != 0)
				{
					InfoDisplayController instance = InfoDisplayController.Instance;
					GeneralContext generalContext = context;
					flag = instance.OpenInfoDisplayGroup(valueOrDefault, finishCallback, param, generalContext != null && generalContext.Type == EGeneralContextType.Plot);
					goto IL_0116;
				}
				_ = inParams.BoardId;
				if (inParams.BoardId != 0)
				{
					InfoDisplayController instance2 = InfoDisplayController.Instance;
					int boardId = inParams.BoardId;
					GeneralContext generalContext2 = context;
					flag = instance2.OpenInfoDisplay(boardId, finishCallback, param, generalContext2 != null && generalContext2.Type == EGeneralContextType.Plot);
					goto IL_0116;
				}
				result = false;
				goto end_IL_0007;
				IL_0116:
				if (flag)
				{
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteOpenView_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_017e;
				}
				result = false;
				goto end_IL_0007;
				IL_017e:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public OpenSystemInformationView(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__1))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.inParams = inParams;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			return null;
		}
		EUiViewName? result = null;
		IInformationViewConfig informationViewConfig = inParams.InformationViewConfig;
		int valueOrDefault = ((informationViewConfig != null) ? informationViewConfig.InfoDisplayGroup : ((int?)null)).GetValueOrDefault();
		Nullable val = ((valueOrDefault > 0) ? ConfigInfoDisplayGroupById.GetConfig(valueOrDefault, true) : ((Nullable)null));
		int num;
		InfoDisplayGroup val2;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			val2 = val.GetValueOrDefault();
			num = val2.InfoListLength;
		}
		int num2;
		if (num <= 0)
		{
			num2 = inParams.BoardId;
		}
		else
		{
			val2 = val.Value;
			num2 = val2.InfoList(0);
		}
		int id = num2;
		switch ((InfoDisplayController.EInfoDisplayViewEnum)InfoDisplayModuleConfig.Instance.GetInfoDisplayType(id))
		{
		case InfoDisplayController.EInfoDisplayViewEnum.TypeOne:
			result = EUiViewName.InfoDisplayTypeOneView;
			break;
		case InfoDisplayController.EInfoDisplayViewEnum.TypeTwo:
			result = EUiViewName.InfoDisplayTypeTwoView;
			break;
		case InfoDisplayController.EInfoDisplayViewEnum.TypeThree:
			result = EUiViewName.InfoDisplayTypeThreeView;
			break;
		case InfoDisplayController.EInfoDisplayViewEnum.TypeFour:
			result = EUiViewName.InfoDisplayTypeFourNewView;
			break;
		case InfoDisplayController.EInfoDisplayViewEnum.TypeFive:
			result = EUiViewName.InfoDisplayTypeFiveView;
			break;
		}
		return result;
	}
}
