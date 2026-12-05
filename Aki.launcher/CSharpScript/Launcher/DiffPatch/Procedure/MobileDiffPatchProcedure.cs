using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.DiffPatch.Procedure;

public class MobileDiffPatchProcedure : BaseDiffPatchProcedure
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPromptDownload_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiffUpdate update;

		public long updateSize;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = update.PromptNetwork(updateSize).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPromptDownload_003Ed__1>(ref val, ref this);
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
	private struct _003CUpdateResource_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool bUseBgDownload;

		public MobileDiffPatchProcedure _003C_003E4__this;

		public DiffUpdate update;

		public bool bIsLauncher;

		private bool _003Csuccess_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private List<RequireFileInfo> _003CresFiles_003E5__3;

		private long _003CneedSize_003E5__4;

		private long _003CdownSize_003E5__5;

		private bool _003Cret_003E5__6;

		private List<RequireFileInfo> _003CmissFiles_003E5__7;

		private long _003CneedSpace_003E5__8;

		private Awaiter<List<RequestFileInfo>> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> _003C_003Eu__4;

		private Awaiter<(bool, List<RequireFileInfo>, long)> _003C_003Eu__5;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0439: Unknown result type (might be due to invalid IL or missing references)
			//IL_043e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Unknown result type (might be due to invalid IL or missing references)
			//IL_0528: Unknown result type (might be due to invalid IL or missing references)
			//IL_052d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0535: Unknown result type (might be due to invalid IL or missing references)
			//IL_0597: Unknown result type (might be due to invalid IL or missing references)
			//IL_059c: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_062a: Unknown result type (might be due to invalid IL or missing references)
			//IL_062f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0637: Unknown result type (might be due to invalid IL or missing references)
			//IL_068d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0692: Unknown result type (might be due to invalid IL or missing references)
			//IL_069a: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0702: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_07de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0840: Unknown result type (might be due to invalid IL or missing references)
			//IL_0845: Unknown result type (might be due to invalid IL or missing references)
			//IL_084d: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_08de: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_093c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0941: Unknown result type (might be due to invalid IL or missing references)
			//IL_0949: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_0409: Unknown result type (might be due to invalid IL or missing references)
			//IL_0558: Unknown result type (might be due to invalid IL or missing references)
			//IL_055d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0561: Unknown result type (might be due to invalid IL or missing references)
			//IL_0566: Unknown result type (might be due to invalid IL or missing references)
			//IL_064e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0653: Unknown result type (might be due to invalid IL or missing references)
			//IL_0657: Unknown result type (might be due to invalid IL or missing references)
			//IL_065c: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0801: Unknown result type (might be due to invalid IL or missing references)
			//IL_0806: Unknown result type (might be due to invalid IL or missing references)
			//IL_080a: Unknown result type (might be due to invalid IL or missing references)
			//IL_080f: Unknown result type (might be due to invalid IL or missing references)
			//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0902: Unknown result type (might be due to invalid IL or missing references)
			//IL_0906: Unknown result type (might be due to invalid IL or missing references)
			//IL_090b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0965: Unknown result type (might be due to invalid IL or missing references)
			//IL_096a: Unknown result type (might be due to invalid IL or missing references)
			//IL_096e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0973: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_041e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0420: Unknown result type (might be due to invalid IL or missing references)
			//IL_057c: Unknown result type (might be due to invalid IL or missing references)
			//IL_057e: Unknown result type (might be due to invalid IL or missing references)
			//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0672: Unknown result type (might be due to invalid IL or missing references)
			//IL_0674: Unknown result type (might be due to invalid IL or missing references)
			//IL_06da: Unknown result type (might be due to invalid IL or missing references)
			//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0825: Unknown result type (might be due to invalid IL or missing references)
			//IL_0827: Unknown result type (might be due to invalid IL or missing references)
			//IL_089a: Unknown result type (might be due to invalid IL or missing references)
			//IL_089f: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0921: Unknown result type (might be due to invalid IL or missing references)
			//IL_0923: Unknown result type (might be due to invalid IL or missing references)
			//IL_0989: Unknown result type (might be due to invalid IL or missing references)
			//IL_098b: Unknown result type (might be due to invalid IL or missing references)
			//IL_060f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0611: Unknown result type (might be due to invalid IL or missing references)
			//IL_08be: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0792: Unknown result type (might be due to invalid IL or missing references)
			//IL_0797: Unknown result type (might be due to invalid IL or missing references)
			//IL_079b: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_050d: Unknown result type (might be due to invalid IL or missing references)
			//IL_050f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MobileDiffPatchProcedure mobileDiffPatchProcedure = _003C_003E4__this;
			bool result3;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				}
				if ((uint)(num - 1) > 17u)
				{
					if (!bUseBgDownload)
					{
						val = ((BaseDiffPatchProcedure)mobileDiffPatchProcedure).UpdateResource(bUseBgDownload, update, bIsLauncher).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0090;
					}
					_003Csuccess_003E5__2 = true;
				}
				try
				{
					Awaiter<List<RequestFileInfo>> val5;
					Awaiter val2;
					Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> val4;
					Awaiter<(bool, List<RequireFileInfo>, long)> val3;
					List<RequestFileInfo> result;
					UniTask val6;
					(bool, List<RequireFileInfo>, long) result4;
					EUpdateMode patchUpdateMode;
					bool result2;
					(bool, List<RequireFileInfo>, long, EUpdateMode, long, long) result5;
					EUpdateMode item;
					List<RequireFileInfo>.Enumerator enumerator;
					switch (num)
					{
					default:
						val5 = update.HasContentOnRemote().GetAwaiter();
						if (!val5.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val5;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RequestFileInfo>>, _003CUpdateResource_003Ed__2>(ref val5, ref this);
							return;
						}
						goto IL_0155;
					case 1:
						val5 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0155;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c0;
					case 3:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0231;
					case 4:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_029c;
					case 5:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0304;
					case 6:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0377;
					case 7:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03d8;
					case 8:
						val4 = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0455;
					case 9:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0544;
					case 10:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05b3;
					case 11:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0646;
					case 12:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_06a9;
					case 13:
						val3 = _003C_003Eu__5;
						_003C_003Eu__5 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0711;
					case 14:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_07ed;
					case 15:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_085c;
					case 16:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_08f5;
					case 17:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0958;
					case 18:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0958:
						val2.GetResult();
						val = update.MoveSameFiles().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 18);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						break;
						IL_0155:
						result = val5.GetResult();
						val = update.DownloadManifests(result).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_01c0;
						IL_07ed:
						val2.GetResult();
						val = mobileDiffPatchProcedure.PromptDownload(_003CdownSize_003E5__5, update).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 15);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_085c;
						IL_01c0:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						val = update.ResolveManifests().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0231;
						IL_06a9:
						val2.GetResult();
						val3 = update.ExecutePatch().GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__5 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long)>, _003CUpdateResource_003Ed__2>(ref val3, ref this);
							return;
						}
						goto IL_0711;
						IL_0231:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_029c;
						IL_0544:
						val2.GetResult();
						val = mobileDiffPatchProcedure.PromptDownload(_003CdownSize_003E5__5, update).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_05b3;
						IL_029c:
						val2.GetResult();
						val6 = mobileDiffPatchProcedure.OnAfterResolveManifests(update);
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_0304;
						IL_08f5:
						val.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 17);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_0958;
						IL_0304:
						val2.GetResult();
						val6 = mobileDiffPatchProcedure.RegistryExtraPack(update, mobileDiffPatchProcedure.ViewMgr);
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_0377;
						IL_05b3:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						if (_003Csuccess_003E5__2)
						{
							val = update.DownloadFiles(_003CresFiles_003E5__3, _003CneedSize_003E5__4, bUseBgDownload).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 11);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
								return;
							}
							goto IL_0646;
						}
						result3 = false;
						goto end_IL_000e;
						IL_0377:
						val2.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_03d8;
						IL_0711:
						result4 = val3.GetResult();
						_003Cret_003E5__6 = result4.Item1;
						_003CmissFiles_003E5__7 = result4.Item2;
						_003CneedSpace_003E5__8 = result4.Item3;
						_003CdownSize_003E5__5 = 0L;
						enumerator = _003CmissFiles_003E5__7.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								RequireFileInfo current = enumerator.Current;
								_003CdownSize_003E5__5 += current.Size;
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 14);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_07ed;
						IL_03d8:
						val2.GetResult();
						patchUpdateMode = mobileDiffPatchProcedure.GetPatchUpdateMode();
						val4 = update.AnalyzeRequireFiles(patchUpdateMode, mobileDiffPatchProcedure.IsFirstTimeUpdateForPackage(), bIsLauncher).GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__4 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)>, _003CUpdateResource_003Ed__2>(ref val4, ref this);
							return;
						}
						goto IL_0455;
						IL_085c:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						if (_003Csuccess_003E5__2)
						{
							val = update.DownloadMissFiles(_003CmissFiles_003E5__7, _003CneedSpace_003E5__8, _003Cret_003E5__6, bUseBgDownload).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 16);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
								return;
							}
							goto IL_08f5;
						}
						result3 = false;
						goto end_IL_000e;
						IL_0455:
						result5 = val4.GetResult();
						_003CresFiles_003E5__3 = result5.Item2;
						_003CneedSize_003E5__4 = result5.Item3;
						item = result5.Item4;
						if (mobileDiffPatchProcedure.IsFirstTimeUpdateForPackage())
						{
							LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.MajorVerPatchMode, item);
						}
						_003CdownSize_003E5__5 = 0L;
						enumerator = _003CresFiles_003E5__3.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								RequireFileInfo current2 = enumerator.Current;
								_003CdownSize_003E5__5 += current2.Size;
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_0544;
						IL_0646:
						val.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 12);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_06a9;
					}
					val.GetResult();
					update.ProcessRecord();
					_003CresFiles_003E5__3 = null;
					_003CmissFiles_003E5__7 = null;
				}
				catch (Exception item2)
				{
					_003Csuccess_003E5__2 = false;
					LauncherLog.Instance.Error("下载资源出异常", ("exception", (object)item2));
				}
				result3 = _003Csuccess_003E5__2;
				goto end_IL_000e;
				IL_0090:
				result3 = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result3);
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

	public MobileDiffPatchProcedure(AppPathMisc pathMisc, HotFixManager viewMgr)
		: base(pathMisc, viewMgr)
	{
	}

	[AsyncStateMachine(typeof(_003CPromptDownload_003Ed__1))]
	protected virtual UniTask<bool> PromptDownload(long updateSize, DiffUpdate update)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPromptDownload_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.updateSize = updateSize;
		obj.update = update;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPromptDownload_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateResource_003Ed__2))]
	public override UniTask<bool> UpdateResource(bool bUseBgDownload, DiffUpdate update, bool bIsLauncher)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateResource_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bUseBgDownload = bUseBgDownload;
		obj.update = update;
		obj.bIsLauncher = bIsLauncher;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateResource_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
