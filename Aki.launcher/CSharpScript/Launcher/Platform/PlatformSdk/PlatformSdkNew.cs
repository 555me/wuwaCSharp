using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformSdkNew
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetCommunicationRestrictedAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ESdkCommunicationRestricted> _003C_003Et__builder;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ESdkCommunicationRestricted result;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num != 0)
				{
					val = UniTask.FromResult<ESdkCommunicationRestricted>(ESdkCommunicationRestricted.No).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CGetCommunicationRestrictedAsync_003Ed__61>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CGetSdkAccountId_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, string>> _003C_003Et__builder;

		private Awaiter<Dictionary<string, string>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Dictionary<string, string> result;
			try
			{
				Awaiter<Dictionary<string, string>> val;
				if (num != 0)
				{
					val = UniTask.FromResult<Dictionary<string, string>>(new Dictionary<string, string>()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, string>>, _003CGetSdkAccountId_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CGetSdkBlockingUser_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, bool>> _003C_003Et__builder;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Dictionary<string, bool> result;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					val = UniTask.FromResult<Dictionary<string, bool>>(new Dictionary<string, bool>()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CGetSdkBlockingUser_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CGetSdkOnlineId_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, string>> _003C_003Et__builder;

		private Awaiter<Dictionary<string, string>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Dictionary<string, string> result;
			try
			{
				Awaiter<Dictionary<string, string>> val;
				if (num != 0)
				{
					val = UniTask.FromResult<Dictionary<string, string>>(new Dictionary<string, string>()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, string>>, _003CGetSdkOnlineId_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CGetSdkTrophyInfo_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<ISdkTrophyInfo>> _003C_003Et__builder;

		private Awaiter<List<ISdkTrophyInfo>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<ISdkTrophyInfo> result;
			try
			{
				Awaiter<List<ISdkTrophyInfo>> val;
				if (num != 0)
				{
					val = UniTask.FromResult<List<ISdkTrophyInfo>>(new List<ISdkTrophyInfo>()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<ISdkTrophyInfo>>, _003CGetSdkTrophyInfo_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CGetSdkUserIdByAccountId_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		private Awaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result;
			try
			{
				Awaiter<string> val;
				if (num != 0)
				{
					val = UniTask.FromResult<string>("").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CGetSdkUserIdByAccountId_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CGetTargetRelation_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, ESdkRelation>> _003C_003Et__builder;

		private Awaiter<Dictionary<string, ESdkRelation>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Dictionary<string, ESdkRelation> result;
			try
			{
				Awaiter<Dictionary<string, ESdkRelation>> val;
				if (num != 0)
				{
					val = UniTask.FromResult<Dictionary<string, ESdkRelation>>(new Dictionary<string, ESdkRelation>()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, ESdkRelation>>, _003CGetTargetRelation_003Ed__27>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003COpenMessageBox_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = UniTask.FromResult<bool>(false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenMessageBox_003Ed__57>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CQueryProductInfo_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQueryProductResult> _003C_003Et__builder;

		private Awaiter<IQueryProductResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IQueryProductResult result;
			try
			{
				Awaiter<IQueryProductResult> val;
				if (num != 0)
				{
					val = UniTask.FromResult<IQueryProductResult>(new IQueryProductResult
					{
						FailReason = "NotImplement",
						NeedReLogin = false,
						DataList = null
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQueryProductResult>, _003CQueryProductInfo_003Ed__45>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CRequestEmailCode_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RequestEmailCodeResponse> _003C_003Et__builder;

		private Awaiter<RequestEmailCodeResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RequestEmailCodeResponse result;
			try
			{
				Awaiter<RequestEmailCodeResponse> val;
				if (num != 0)
				{
					val = UniTask.FromResult<RequestEmailCodeResponse>(new RequestEmailCodeResponse()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RequestEmailCodeResponse>, _003CRequestEmailCode_003Ed__73>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CUnlockSdkTrophy_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = UniTask.FromResult<bool>(false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUnlockSdkTrophy_003Ed__37>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CUpdateSdkTrophyProgress_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = UniTask.FromResult<bool>(false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateSdkTrophyProgress_003Ed__38>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	private const string LOGINCODE = "Sdk_LoginCode";

	private bool IsInitialized;

	private bool PlayOnlyState;

	protected UObject? WorldContext;

	private string RunningInitCode = "";

	protected long InitTime;

	protected string CurrentAccessToken = "";

	protected bool TickInnerState = true;

	protected Action? OnWebViewCloseCallBack;

	protected string ThirdUnionId = "";

	protected bool DataReportInitState;

	public virtual bool Initialize(UObject worldContext)
	{
		WorldContext = worldContext;
		InitTime = GetInitTime();
		if (IsInitialized)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew]平台SDK重复初始化", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		InitPlatformSdkReportData();
		SetServerCommonParam();
		InitWebComponent();
		if (!OnInit())
		{
			LauncherLog.Instance.Error("[PlatformSdkNew]平台SDK初始化失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IsInitialized = true;
		return true;
	}

	public virtual bool UnInitialize()
	{
		if (!IsInitialized)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew]平台SDK注销失败, 未初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!OnUnInit())
		{
			LauncherLog.Instance.Error("[PlatformSdkNew]平台SDK注销失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IsInitialized = false;
		return true;
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	protected virtual bool OnUnInit()
	{
		return true;
	}

	public virtual void ConnectToServer(TSDKConnectCallback callback)
	{
	}

	public virtual bool NeedPrivacyProtocol()
	{
		return false;
	}

	public virtual bool GetPrivacyAgreeState()
	{
		return false;
	}

	public virtual void SavePrivacyAgreeState(bool state)
	{
	}

	public virtual string GetDeviceId()
	{
		return "DefaultDeviceId";
	}

	public virtual string GetProductId()
	{
		return "DefaultProductId";
	}

	public virtual void SetServerCommonParam()
	{
	}

	public virtual void Login(TSDKLoginCallback callback)
	{
	}

	public virtual void BindAccountThenLogin(TSDKLoginCallback callback, string mailAddress = "", string mailCode = "")
	{
	}

	public virtual string GetUserId()
	{
		return "NotImplement";
	}

	[AsyncStateMachine(typeof(_003CGetSdkOnlineId_003Ed__25))]
	public virtual UniTask<Dictionary<string, string>> GetSdkOnlineId(List<string> userIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkOnlineId_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, string>>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkOnlineId_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkBlockingUser_003Ed__26))]
	public virtual UniTask<Dictionary<string, bool>> GetSdkBlockingUser()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkBlockingUser_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, bool>>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkBlockingUser_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetTargetRelation_003Ed__27))]
	public virtual UniTask<Dictionary<string, ESdkRelation>> GetTargetRelation(List<string> accountIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetTargetRelation_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, ESdkRelation>>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetTargetRelation_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkAccountId_003Ed__28))]
	public virtual UniTask<Dictionary<string, string>> GetSdkAccountId(List<string> userIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkAccountId_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, string>>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkAccountId_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkUserIdByAccountId_003Ed__29))]
	public virtual UniTask<string> GetSdkUserIdByAccountId(string accountId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkUserIdByAccountId_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkUserIdByAccountId_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual bool NeedShowShopIcon()
	{
		return false;
	}

	public virtual void ShowPlayStationStoreIcon(int positionType)
	{
	}

	public virtual void HidePlayStationStoreIcon()
	{
	}

	public virtual bool NeedShowThirdPartyId()
	{
		return false;
	}

	public virtual bool SupportSwitchFriendSearchByThirdPartyId()
	{
		return false;
	}

	public virtual bool SupportSwitchFriendShowType()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CGetSdkTrophyInfo_003Ed__36))]
	public virtual UniTask<List<ISdkTrophyInfo>> GetSdkTrophyInfo(int offset = 0, int length = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkTrophyInfo_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<ISdkTrophyInfo>>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkTrophyInfo_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUnlockSdkTrophy_003Ed__37))]
	public virtual UniTask<bool> UnlockSdkTrophy(int trophyId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CUnlockSdkTrophy_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUnlockSdkTrophy_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateSdkTrophyProgress_003Ed__38))]
	public virtual UniTask<bool> UpdateSdkTrophyProgress(int trophyId, int progress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateSdkTrophyProgress_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateSdkTrophyProgress_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual bool GetSdkFriendOnlyState()
	{
		return false;
	}

	public virtual void SaveSdkFriendOnlyState(bool state)
	{
	}

	public virtual void OpenWebView(string url, Action? endCallBack = null)
	{
	}

	public virtual void CloseWebView()
	{
	}

	public virtual bool PollWebViewClose()
	{
		return true;
	}

	protected virtual void InitWebComponent()
	{
	}

	[AsyncStateMachine(typeof(_003CQueryProductInfo_003Ed__45))]
	public virtual UniTask<IQueryProductResult> QueryProductInfo(List<string> productIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryProductInfo_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQueryProductResult>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryProductInfo_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual bool OpenCheckoutDialog(string productLabel, string productId, string channelGoodsId)
	{
		return false;
	}

	public virtual bool NeedCheckPlayOnly()
	{
		return false;
	}

	public virtual bool PlayOnly()
	{
		if (NeedCheckPlayOnly())
		{
			return PlayOnlyState;
		}
		return false;
	}

	public virtual void SetPlayOnly(bool state)
	{
		PlayOnlyState = state;
	}

	public virtual ESdkDialogResult PollCheckoutDialogResult()
	{
		return ESdkDialogResult.No;
	}

	public virtual void RequestCheckoutProduct(ISdkRequestCheckoutProductParam param, TSdkCheckoutProductCallback callback, ECheckoutReason reason)
	{
	}

	public virtual void StartActivity(string activityId)
	{
	}

	public virtual void EndActivity(string activityId)
	{
	}

	public virtual void ChangeActivityAvailability(TArray<string>? availableActivities, TArray<string>? unavailableActivities)
	{
	}

	public virtual bool NeedConfirmSdkProductInfo()
	{
		return false;
	}

	public virtual bool NeedShowSdkProductInfoBeforePay()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003COpenMessageBox_003Ed__57))]
	public virtual UniTask<bool> OpenMessageBox(string accountId, ESdkMessageBoxMode dialogMode, ESdkMessageBoxType msgType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMessageBox_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMessageBox_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void GetMessageBoxCurrentState(Action<ESdkMessageBoxState> callBack)
	{
		callBack(ESdkMessageBoxState.None);
	}

	public virtual void TerminateMessageBox()
	{
	}

	public virtual void GetCommunicationRestricted(string? accountId, Action<ESdkCommunicationRestricted> callBack)
	{
		callBack(ESdkCommunicationRestricted.No);
	}

	[AsyncStateMachine(typeof(_003CGetCommunicationRestrictedAsync_003Ed__61))]
	public virtual UniTask<ESdkCommunicationRestricted> GetCommunicationRestrictedAsync(string? accountId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetCommunicationRestrictedAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ESdkCommunicationRestricted>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetCommunicationRestrictedAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual bool GetIfShowDefaultPrice()
	{
		return true;
	}

	public virtual int CheckUserPremium()
	{
		return 0;
	}

	public virtual bool GetIfNeedQueryProductInfoForce()
	{
		return false;
	}

	public virtual void NotifyPlayStationPremium(bool isPlayStationOnly)
	{
	}

	public virtual string CreatePlayerSession(int joinAbleUserType, int playerId)
	{
		return "-1";
	}

	public virtual void SetPlayerSessionJoinAbleUserType(int joinAbleUserType)
	{
	}

	public virtual void LeavePlayerSession()
	{
	}

	public virtual void JoinPlayerSession(string playerSession)
	{
	}

	public virtual string CheckJoinSession()
	{
		return "-1";
	}

	public virtual string GetPlayerIdByPlayerSessionId(string playerSession)
	{
		return "-1";
	}

	public virtual bool IsPlatformNetworkReachable()
	{
		return true;
	}

	[AsyncStateMachine(typeof(_003CRequestEmailCode_003Ed__73))]
	public virtual UniTask<RequestEmailCodeResponse> RequestEmailCode(string emailAddress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEmailCode_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RequestEmailCodeResponse>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEmailCode_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual bool SupportExternalWebBrowser()
	{
		return true;
	}

	public virtual void OpenExternalUrl(string url)
	{
		if (SupportExternalWebBrowser())
		{
			UKismetSystemLibrary.LaunchURL(url);
		}
		else
		{
			OpenWebView(url);
		}
	}

	public virtual void OpenUserCenter(string sdkUid, Action? endCallBack = null)
	{
	}

	public virtual void RefreshAccessToken(string token)
	{
		CurrentAccessToken = token;
	}

	private int GetInitTime()
	{
		int result = 0;
		if (UKuroVariableFunctionLibrary.GetIntValue("Sdk_InitTime", ref result))
		{
			return result;
		}
		int num = (int)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		UKuroVariableFunctionLibrary.SetIntValue("Sdk_InitTime", num);
		return num;
	}

	public virtual string GetRunningOnlyCode()
	{
		if (RunningInitCode != "")
		{
			return RunningInitCode;
		}
		string empty = string.Empty;
		if (UKuroVariableFunctionLibrary.GetStringValue("Sdk_LoginCode", ref empty))
		{
			RunningInitCode = empty ?? "";
		}
		else
		{
			long value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			long value2 = new Random().NextInt64(0L, 10000000000L);
			string runningInitCode = $"{value}-{value2}";
			RunningInitCode = runningInitCode;
			UKuroVariableFunctionLibrary.SetStringValue("Sdk_LoginCode", RunningInitCode);
		}
		return RunningInitCode;
	}

	public virtual void OpenCustomerService()
	{
	}

	public virtual void ReportToServer(EReportRoleDataType type, ReportRoleData data)
	{
	}

	public virtual void ReportToThirdParty(PlatformSdkReportBaseData eventData)
	{
	}

	public virtual void NotifyCurrentLanguage(string language)
	{
	}

	public virtual bool BlockServerArea()
	{
		return false;
	}

	public virtual string GetSdkCountry()
	{
		return "";
	}

	protected virtual string GetGameName()
	{
		return "wutheringwaves";
	}

	public virtual string GetGameId()
	{
		if (PlatformSdkConfig.Instance.IsGlobal)
		{
			return "G153";
		}
		return "G152";
	}

	public virtual string GetChannelId()
	{
		return "";
	}

	public virtual string GetPackageId()
	{
		return "";
	}

	public virtual void OpenNotice()
	{
	}

	public virtual void Tick(double delta)
	{
	}

	public virtual void SetTickInnerState(bool state)
	{
		TickInnerState = state;
	}

	public virtual void BindOnWebViewCloseCallBack(Action callback)
	{
		OnWebViewCloseCallBack = callback;
	}

	public virtual bool NeedLimitUserInfoWhenSocialLimit()
	{
		return false;
	}

	public virtual void SetThirdUnionId(string unionId)
	{
		ThirdUnionId = unionId;
		InitPlatformSdkReportData();
	}

	protected virtual void InitPlatformSdkReportData()
	{
	}

	public virtual void InitDataReport()
	{
		DataReportInitState = true;
		OnInitDataReport();
	}

	protected virtual void OnInitDataReport()
	{
	}
}
