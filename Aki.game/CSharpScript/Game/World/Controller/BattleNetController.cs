using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.World.Controller;

public class BattleNetController : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestBatchCaptureEntity_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<int>> _003C_003Et__builder;

		public List<int> entityIds;

		private Dictionary<long, int> _003CtmpIdMap_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Expected Obj, but got Unknown
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<int> result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0195;
				}
				double now = Time.Instance.Now;
				if (!(now - LastBatchRequestTime < 2000.0))
				{
					LastBatchRequestTime = now;
					_003CtmpIdMap_003E5__2 = new Dictionary<long, int>();
					CaptureBatchEntityRequest val2 = CaptureBatchEntityRequest.Create();
					val2.InstId = CreatureModel.Instance.GetInstanceId();
					List<int>.Enumerator enumerator = entityIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							long creatureDataId = CreatureModel.Instance.GetCreatureDataId(current);
							if (CreatureModel.Instance.GetEntity(creatureDataId) == null)
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("CreatureDataId", creatureDataId);
								buffer[1] = ("entityIds", entityIds);
								instance.Error((ELogModule)83, (ELogAuthor)97, "[CreatureController.RequestBatchCaptureEntity] 客户端 请求幻象收复失败, Entity为空。", (ReadOnlySpan<(string, object)>)buffer);
							}
							else
							{
								_003CtmpIdMap_003E5__2[creatureDataId] = current;
								val2.Ids.Add(creatureDataId);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = Net.Instance.CallAsync((ERequestMessageId)24816, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestBatchCaptureEntity_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0195;
				}
				result = new List<int>();
				goto end_IL_0007;
				IL_0195:
				CaptureBatchEntityResponse val3 = (CaptureBatchEntityResponse)val.GetResult();
				List<int> list = new List<int>();
				if (val3 == null || (int)val3.ErrCode != 0)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("ErrCode", (val3 != null) ? new Nullable(val3.ErrCode) : ((Nullable)null));
					buffer2[1] = ("upIds", entityIds);
					buffer2[2] = ("downIds", (val3 != null) ? val3.Ids : null);
					instance2.Warn((ELogModule)83, (ELogAuthor)97, "[CreatureController.RequestBatchCaptureEntity] 服务端 判定批量幻象收复失败", (ReadOnlySpan<(string, object)>)buffer2);
				}
				else
				{
					IEnumerator<long> enumerator2 = val3.Ids.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							long current2 = enumerator2.Current;
							if (_003CtmpIdMap_003E5__2.TryGetValue(current2, out var value))
							{
								Entity val4 = EntitySystem.Instance.Get(value);
								if (val4 == null)
								{
									Log instance3 = Log.Instance;
									_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
									buffer3[0] = ("ErrCode", (val3 != null) ? new Nullable(val3.ErrCode) : ((Nullable)null));
									buffer3[1] = ("upIds", entityIds);
									buffer3[2] = ("downIds", (val3 != null) ? val3.Ids : null);
									buffer3[3] = ("creatureDataId", current2);
									instance3.Warn((ELogModule)83, (ELogAuthor)97, "[CreatureController.RequestBatchCaptureEntity] 没找到幻象实体Id", (ReadOnlySpan<(string, object)>)buffer3);
								}
								else
								{
									list.Add(((ObjectBase)val4).Id);
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator2?.Dispose();
						}
					}
				}
				result = list;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtmpIdMap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtmpIdMap_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestBatchCollect_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<long>> _003C_003Et__builder;

		public List<long> entityCreatureIds;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Expected Obj, but got Unknown
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<long> result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0100;
				}
				if (!(Time.Instance.Now - LastCollectRequestTime < 1000.0))
				{
					LastCollectRequestTime = Time.Instance.Now;
					RemoteBatchCollectRequest val2 = RemoteBatchCollectRequest.Create();
					val2.HostPlayerId = CreatureModel.Instance.GetWorldOwner();
					List<long>.Enumerator enumerator = entityCreatureIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							long current = enumerator.Current;
							val2.EntityIds.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = Net.Instance.CallAsync((ERequestMessageId)25923, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestBatchCollect_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0100;
				}
				result = new List<long>();
				goto end_IL_0007;
				IL_0100:
				RemoteBatchCollectResponse val3 = (RemoteBatchCollectResponse)val.GetResult();
				List<long> list = new List<long>();
				if (val3 == null || (int)val3.ErrCode != 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("ErrCode", (val3 != null) ? new Nullable(val3.ErrCode) : ((Nullable)null));
					buffer[1] = ("upIds", entityCreatureIds);
					buffer[2] = ("downIds", (val3 != null) ? val3.EntityIds : null);
					instance.Warn((ELogModule)83, (ELogAuthor)97, "[RequestBatchCollect] 服务端 判定批量收集失败", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					IEnumerator<long> enumerator2 = val3.EntityIds.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							long current2 = enumerator2.Current;
							list.Add(current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator2?.Dispose();
						}
					}
				}
				result = list;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestCaptureEntity_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int entityId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Expected Obj, but got Unknown
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0134;
				}
				double now = Time.Instance.Now;
				if (now - LastRequestTime < 2000.0)
				{
					result = false;
				}
				else
				{
					LastRequestTime = now;
					long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
					if (CreatureModel.Instance.GetEntity(creatureDataId) != null)
					{
						CaptureEntityRequest val2 = CaptureEntityRequest.Create();
						val2.Id = creatureDataId;
						val = Net.Instance.CallAsync((ERequestMessageId)23856, (IMessage)(object)val2, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestCaptureEntity_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0134;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("CreatureDataId", creatureDataId);
					buffer[1] = ("EntityId", entityId);
					instance.Error((ELogModule)83, (ELogAuthor)30, "[CreatureController.RequestCaptureEntity] 请求幻象收复失败, Entity为空。", (ReadOnlySpan<(string, object)>)buffer);
					result = false;
				}
				goto end_IL_0007;
				IL_0134:
				CaptureEntityResponse val3 = (CaptureEntityResponse)val.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrCode != 0)
				{
					Log.Instance.Warn((ELogModule)33, (ELogAuthor)30, "幻象收复失败", new ReadOnlySpan<(string, object)>(("ErrCode", (object)val3.ErrCode)));
					result = false;
				}
				else
				{
					result = true;
				}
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

	private const int REQUEST_TIME_GAP = 2000;

	private static double LastRequestTime;

	private static double LastBatchRequestTime;

	private static double LastCollectRequestTime;

	static BattleNetController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LastRequestTime = 0.0;
		LastBatchRequestTime = 0.0;
		LastCollectRequestTime = 0.0;
	}

	public static void ResetStaticDefaultValue()
	{
		LastRequestTime = 0.0;
		LastBatchRequestTime = 0.0;
		LastCollectRequestTime = 0.0;
	}

	[AsyncStateMachine(typeof(_003CRequestCaptureEntity_003Ed__6))]
	public static UniTask<bool> RequestCaptureEntity(int entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestCaptureEntity_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.entityId = entityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestCaptureEntity_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestBatchCaptureEntity_003Ed__7))]
	public static UniTask<List<int>> RequestBatchCaptureEntity(List<int> entityIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBatchCaptureEntity_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<int>>.Create();
		obj.entityIds = entityIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBatchCaptureEntity_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestBatchCollect_003Ed__9))]
	public static UniTask<List<long>> RequestBatchCollect(List<long> entityCreatureIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBatchCollect_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<long>>.Create();
		obj.entityCreatureIds = entityCreatureIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBatchCollect_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
