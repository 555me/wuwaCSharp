using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.SkipInterface;

[Controller(0)]
public class SkipInterfaceController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestAccessPathConfig_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					AccessPathConfigRequest val = AccessPathConfigRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)17988, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestAccessPathConfig_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AccessPathConfigResponse val3 = (AccessPathConfigResponse)val2.GetResult();
				if (val3 != null)
				{
					SkipInterfaceModel.Instance.FullUpdateAccessPathTimeServerConfig((IReadOnlyList<AccessPathConfig>)val3.Configs);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestConditionGroupState_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<int, HashSet<int>>> _003C_003Et__builder;

		public List<int> conditionGroupIds;

		private Dictionary<int, HashSet<int>> _003CresultMap_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Expected Obj, but got Unknown
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Dictionary<int, HashSet<int>> result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003CresultMap_003E5__2 = new Dictionary<int, HashSet<int>>();
					ConditionGroupStateRequest val = ConditionGroupStateRequest.Create();
					val.ConditionModule = 24;
					List<int>.Enumerator enumerator = conditionGroupIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							val.ConditionGroupIds.Add(current);
							Log.Instance.Info((ELogModule)222, (ELogAuthor)109, "复合途径向服务器请求条件组完成状态", new ReadOnlySpan<(string, object)>(("conditionGroupId", (object)current)));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = Net.Instance.CallAsync((ERequestMessageId)25166, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestConditionGroupState_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ConditionGroupStateResponse val3 = (ConditionGroupStateResponse)val2.GetResult();
				if (val3 == null || (int)val3.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)222, (ELogAuthor)109, "复合途径请求条件组完成状态失败", default(ReadOnlySpan<(string, object)>));
					result = _003CresultMap_003E5__2;
				}
				else
				{
					IEnumerator<ConditionGroupFinishInfo> enumerator2 = val3.ConditionGroupFinishInfos.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							ConditionGroupFinishInfo current2 = enumerator2.Current;
							HashSet<int> hashSet = new HashSet<int>();
							IEnumerator<int> enumerator3 = current2.FinishConditions.GetEnumerator();
							try
							{
								while (enumerator3.MoveNext())
								{
									int current3 = enumerator3.Current;
									hashSet.Add(current3);
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator3?.Dispose();
								}
							}
							_003CresultMap_003E5__2[current2.ConditionGroupId] = hashSet;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator2?.Dispose();
						}
					}
					result = _003CresultMap_003E5__2;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CresultMap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CresultMap_003E5__2 = null;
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

	private readonly Action<EUiViewName> OnPreOpenView = SkipTaskManager.CheckContainRingView;

	private static SkipInterfaceController? _Instance;

	public static SkipInterfaceController Instance => _Instance;

	protected override bool OnInit()
	{
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		SkipTaskManager.Clear();
		return true;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OpenViewBegined, OnPreOpenView);
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)EnterGameSuccess);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OpenViewBegined, OnPreOpenView);
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)EnterGameSuccess);
	}

	private void EnterGameSuccess()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RequestAccessPathConfig();
	}

	[AsyncStateMachine(typeof(_003CRequestAccessPathConfig_003Ed__6))]
	private UniTask RequestAccessPathConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestAccessPathConfig_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestAccessPathConfig_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestConditionGroupState_003Ed__7))]
	public UniTask<Dictionary<int, HashSet<int>>> RequestConditionGroupState(List<int> conditionGroupIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestConditionGroupState_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<int, HashSet<int>>>.Create();
		obj.conditionGroupIds = conditionGroupIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestConditionGroupState_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static SkipInterfaceController GetOrCreateInstance()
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
		_Instance = new SkipInterfaceController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkipInterfaceController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
