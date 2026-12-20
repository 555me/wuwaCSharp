using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

[Controller(0)]
public class FishingQteController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenGameplay_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass0_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass0_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = FishingQteModel.Instance.GameplayStart(obj.pbEntityId, obj.creatureDataId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COpenGameplay_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					obj.callback(result);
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

		public Action<bool> openCallback;

		public int pbEntityId;

		public long creatureDataId;

		public Action<bool> callback;

		internal void _003COpenGameplay_003Eb__0(bool success)
		{
			if (success)
			{
				UiManager.Instance.OpenView(EUiViewName.FishingQteView);
				openCallback?.Invoke(success);
			}
		}

		[AsyncStateMachine(typeof(_003C_003COpenGameplay_003Eb__1_003Ed))]
		internal UniTask _003COpenGameplay_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenGameplay_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenGameplay_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private static FishingQteController? _Instance;

	public static FishingQteController Instance => _Instance;

	public void OpenGameplay(Entity entity, Action<bool>? openCallback = null)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals8.openCallback = openCallback;
		CS_0024_003C_003E8__locals8.pbEntityId = entity.GetComponent<CreatureDataComponent>().GetPbDataId();
		CS_0024_003C_003E8__locals8.creatureDataId = entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		BaseInfoComponent? baseInfo = entity.GetComponent<CreatureDataComponent>().GetBaseInfo();
		CS_0024_003C_003E8__locals8.callback = (bool success) =>
		{
			if (success)
			{
				UiManager.Instance.OpenView(EUiViewName.FishingQteView);
				CS_0024_003C_003E8__locals8.openCallback?.Invoke(success);
			}
		};
		if (baseInfo != null)
		{
			IEntityCategory category = baseInfo.Category;
			if (((category != null) ? category.FishingMechanismType : ((Nullable)null)) == (Nullable)0)
			{
				UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass0_0._003C_003COpenGameplay_003Eb__1_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass0_0._003C_003COpenGameplay_003Eb__1_003Ed obj2 = default;
					obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj2._003C_003E4__this = CS_0024_003C_003E8__locals8;
					obj2._003C_003E1__state = -1;
					obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass0_0._003C_003COpenGameplay_003Eb__1_003Ed>(ref obj2);
					return obj2._003C_003Et__builder.Task;
				}));
				return;
			}
		}
		bool obj = FishingQteModel.Instance.GameplayStartByTempFishPoint(CS_0024_003C_003E8__locals8.creatureDataId);
		CS_0024_003C_003E8__locals8.callback(obj);
	}

	public void FishingGetRequest(long creatureDataId, Action<bool, int?>? callback = null)
	{
		FishingCompleteRequest val = FishingCompleteRequest.Create();
		val.EntityId = creatureDataId;
		Net.Instance.Call((ERequestMessageId)22340, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			FishingCompleteResponse val2 = (FishingCompleteResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(arg1: false, 0);
			}
			else
			{
				bool flag = (int)val2.ErrorCode == 0;
				if (!flag)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26914);
					callback?.Invoke(arg1: false, 0);
				}
				else
				{
					FishingQteModel.Instance.SetTempGetDataListFromServer((IEnumerable<FishingItemInfo>)val2.Items, EFishingQteGetItemTagType.None);
					FishingQteModel.Instance.SetTempGetDataListFromServer((IEnumerable<FishingItemInfo>)val2.DoubleItems, EFishingQteGetItemTagType.Multiply);
					FishingQteModel.Instance.SetTempGetDataListFromServer((IEnumerable<FishingItemInfo>)val2.ExtraItems, EFishingQteGetItemTagType.Extra);
					callback?.Invoke(flag, val2.Items.Count);
				}
			}
		}), 0);
	}

	public void OpenFishingSuccessView(List<DockyardItemBlockOriginalData> dataList, Action<bool>? callback = null)
	{
		UiManager.Instance.OpenView(EUiViewName.FishingQteSuccessView, dataList, (bool success, int viewId) =>
		{
			callback?.Invoke(success);
		});
	}

	public static FishingQteController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FishingQteController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FishingQteController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
