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

		private EUpdateMode _003CoutUpdateMode_003E5__5;

		private long _003CdownSize_003E5__6;

		private bool _003Cret_003E5__7;

		private List<RequireFileInfo> _003CmissFiles_003E5__8;

		private long _003CneedSpace_003E5__9;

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
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04da: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0617: Unknown result type (might be due to invalid IL or missing references)
			//IL_061c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0624: Unknown result type (might be due to invalid IL or missing references)
			//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_06af: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_070d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0712: Unknown result type (might be due to invalid IL or missing references)
			//IL_071a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0775: Unknown result type (might be due to invalid IL or missing references)
			//IL_077a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0782: Unknown result type (might be due to invalid IL or missing references)
			//IL_0851: Unknown result type (might be due to invalid IL or missing references)
			//IL_0856: Unknown result type (might be due to invalid IL or missing references)
			//IL_085e: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0959: Unknown result type (might be due to invalid IL or missing references)
			//IL_095e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0966: Unknown result type (might be due to invalid IL or missing references)
			//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a24: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a29: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_049b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0736: Unknown result type (might be due to invalid IL or missing references)
			//IL_073b: Unknown result type (might be due to invalid IL or missing references)
			//IL_073f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0744: Unknown result type (might be due to invalid IL or missing references)
			//IL_0881: Unknown result type (might be due to invalid IL or missing references)
			//IL_0886: Unknown result type (might be due to invalid IL or missing references)
			//IL_088a: Unknown result type (might be due to invalid IL or missing references)
			//IL_088f: Unknown result type (might be due to invalid IL or missing references)
			//IL_097d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0982: Unknown result type (might be due to invalid IL or missing references)
			//IL_0986: Unknown result type (might be due to invalid IL or missing references)
			//IL_098b: Unknown result type (might be due to invalid IL or missing references)
			//IL_09e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0422: Unknown result type (might be due to invalid IL or missing references)
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_066b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0670: Unknown result type (might be due to invalid IL or missing references)
			//IL_0674: Unknown result type (might be due to invalid IL or missing references)
			//IL_0679: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_075a: Unknown result type (might be due to invalid IL or missing references)
			//IL_075c: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_091a: Unknown result type (might be due to invalid IL or missing references)
			//IL_091f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0923: Unknown result type (might be due to invalid IL or missing references)
			//IL_0928: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
			//IL_068f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0691: Unknown result type (might be due to invalid IL or missing references)
			//IL_093e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0940: Unknown result type (might be due to invalid IL or missing references)
			//IL_0812: Unknown result type (might be due to invalid IL or missing references)
			//IL_0817: Unknown result type (might be due to invalid IL or missing references)
			//IL_081b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0820: Unknown result type (might be due to invalid IL or missing references)
			//IL_0569: Unknown result type (might be due to invalid IL or missing references)
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0572: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			//IL_0836: Unknown result type (might be due to invalid IL or missing references)
			//IL_0838: Unknown result type (might be due to invalid IL or missing references)
			//IL_058d: Unknown result type (might be due to invalid IL or missing references)
			//IL_058f: Unknown result type (might be due to invalid IL or missing references)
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
				if ((uint)(num - 1) > 18u)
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
					UniTask val6;
					List<RequestFileInfo> result;
					EUpdateMode patchUpdateMode;
					(bool, List<RequireFileInfo>, long) result4;
					(bool, List<RequireFileInfo>, long, EUpdateMode, long, long) result5;
					bool result2;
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
						goto IL_0159;
					case 1:
						val5 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0159;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c4;
					case 3:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0235;
					case 4:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02a0;
					case 5:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0308;
					case 6:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_037b;
					case 7:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03dc;
					case 8:
						val4 = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0459;
					case 9:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04f6;
					case 10:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05c4;
					case 11:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0633;
					case 12:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_06c6;
					case 13:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0729;
					case 14:
						val3 = _003C_003Eu__5;
						_003C_003Eu__5 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0791;
					case 15:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_086d;
					case 16:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_08dc;
					case 17:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0975;
					case 18:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_09d8;
					case 19:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_06c6:
						val.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_0729;
						IL_0159:
						result = val5.GetResult();
						val = update.DownloadManifests(result).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_01c4;
						IL_09d8:
						val2.GetResult();
						val = update.MoveSameFiles().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 19);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						break;
						IL_01c4:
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
						goto IL_0235;
						IL_086d:
						val2.GetResult();
						val = mobileDiffPatchProcedure.PromptDownload(_003CdownSize_003E5__6, update).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 16);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_08dc;
						IL_0235:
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
						goto IL_02a0;
						IL_0729:
						val2.GetResult();
						val3 = update.ExecutePatch().GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 14);
							_003C_003Eu__5 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long)>, _003CUpdateResource_003Ed__2>(ref val3, ref this);
							return;
						}
						goto IL_0791;
						IL_02a0:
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
						goto IL_0308;
						IL_05c4:
						val2.GetResult();
						val = mobileDiffPatchProcedure.PromptDownload(_003CdownSize_003E5__6, update).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 11);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0633;
						IL_0308:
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
						goto IL_037b;
						IL_0975:
						val.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 18);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_09d8;
						IL_037b:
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
						goto IL_03dc;
						IL_0633:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						if (_003Csuccess_003E5__2)
						{
							val = update.DownloadFiles(_003CresFiles_003E5__3, _003CneedSize_003E5__4, bUseBgDownload).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 12);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
								return;
							}
							goto IL_06c6;
						}
						result3 = false;
						goto end_IL_000e;
						IL_03dc:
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
						goto IL_0459;
						IL_0791:
						result4 = val3.GetResult();
						_003Cret_003E5__7 = result4.Item1;
						_003CmissFiles_003E5__8 = result4.Item2;
						_003CneedSpace_003E5__9 = result4.Item3;
						_003CdownSize_003E5__6 = 0L;
						enumerator = _003CmissFiles_003E5__8.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								RequireFileInfo current = enumerator.Current;
								_003CdownSize_003E5__6 += current.Size;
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
							num = (_003C_003E1__state = 15);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_086d;
						IL_0459:
						result5 = val4.GetResult();
						_003CresFiles_003E5__3 = result5.Item2;
						_003CneedSize_003E5__4 = result5.Item3;
						_003CoutUpdateMode_003E5__5 = result5.Item4;
						val6 = mobileDiffPatchProcedure.OnAfterAnalyzeRequireFiles(update, bIsLauncher);
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_04f6;
						IL_08dc:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						if (_003Csuccess_003E5__2)
						{
							val = update.DownloadMissFiles(_003CmissFiles_003E5__8, _003CneedSpace_003E5__9, _003Cret_003E5__7, bUseBgDownload).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 17);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__2>(ref val, ref this);
								return;
							}
							goto IL_0975;
						}
						result3 = false;
						goto end_IL_000e;
						IL_04f6:
						val2.GetResult();
						if (mobileDiffPatchProcedure.IsFirstTimeUpdateForPackage())
						{
							LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.MajorVerPatchMode, _003CoutUpdateMode_003E5__5);
						}
						_003CdownSize_003E5__6 = 0L;
						enumerator = _003CresFiles_003E5__3.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								RequireFileInfo current2 = enumerator.Current;
								_003CdownSize_003E5__6 += current2.Size;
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
							num = (_003C_003E1__state = 10);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_05c4;
					}
					val.GetResult();
					update.ProcessRecord();
					_003CresFiles_003E5__3 = null;
					_003CmissFiles_003E5__8 = null;
				}
				catch (Exception item)
				{
					_003Csuccess_003E5__2 = false;
					LauncherLog.Instance.Error("下载资源出异常", ("exception", (object)item));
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
