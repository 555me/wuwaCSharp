using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Sequence.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotChildView : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotChildView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotChildView plotChildView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (plotChildView.LevelSequencePlayer != null)
					{
						UniTask val3 = plotChildView.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseAsync_003Ed__12>(ref val2, ref this);
							return;
						}
						goto IL_009b;
					}
					goto IL_00a2;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fd;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00a2:
					val = plotChildView.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00fd;
					IL_00fd:
					val.GetResult();
					val = plotChildView.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_009b:
					val2.GetResult();
					goto IL_00a2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string uiName;

		public UUIItem parentItem;

		public bool onlyOpen;

		public PlotChildView _003C_003E4__this;

		public string spineName;

		public bool isLoop;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotChildView plotChildView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(uiName))
					{
						Log.Instance.Error((ELogModule)115, (ELogAuthor)46, "Ui预览图:打开Ui预览图，但Ui预制体名称为空", new ReadOnlySpan<(string, object)>(("uiName", (object)uiName)));
					}
					else
					{
						UUIItem val3 = parentItem;
						if (val3 != null && ((UnrealObject)val3).IsValid())
						{
							if (!onlyOpen)
							{
								UniTask val4 = plotChildView.CreateThenShowByResourceIdAsync(uiName, parentItem);
								val2 = val4.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAsync_003Ed__9>(ref val2, ref this);
									return;
								}
								goto IL_00ec;
							}
							val = plotChildView.WaitPreOpenIfNeededAsync().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenAsync_003Ed__9>(ref val, ref this);
								return;
							}
							goto IL_017d;
						}
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017d;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f2;
					}
					IL_00ec:
					val2.GetResult();
					if (!plotChildView.IsDestroy && !plotChildView.IsDestroying)
					{
						UUIItem? rootItem = plotChildView.RootItem;
						if (rootItem != null && ((UnrealObject)rootItem).IsValid())
						{
							break;
						}
					}
					goto end_IL_000e;
					IL_017d:
					if (val.GetResult())
					{
						plotChildView.SetUiParent(parentItem);
						val = plotChildView.ShowAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenAsync_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_01f2;
					}
					goto end_IL_000e;
					IL_01f2:
					val.GetResult();
					if (!plotChildView.IsDestroy && !plotChildView.IsDestroying)
					{
						UUIItem? rootItem2 = plotChildView.RootItem;
						if (rootItem2 != null && ((UnrealObject)rootItem2).IsValid())
						{
							break;
						}
					}
					goto end_IL_000e;
				}
				TArray<UUIItem> val5 = new TArray<UUIItem>();
				UUIItem? rootItem3 = plotChildView.RootItem;
				if (rootItem3 != null)
				{
					rootItem3.GetAllAttachUIChildren(ref val5);
				}
				for (int i = 0; i < val5.Num(); i++)
				{
					UUIItem val6 = val5.Get(i);
					UUINiagara val7 = (UUINiagara)(object)((val6 is UUINiagara) ? val6 : null);
					if (val7 != null)
					{
						plotChildView.Niagara.Add(val7);
					}
				}
				plotChildView.LevelSequencePlayer = new LevelSequencePlayer(plotChildView.RootItem);
				plotChildView.LevelSequencePlayer?.PlayLevelSequenceByName("Start");
				plotChildView.LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
				plotChildView.PlaySpineAnimation(spineName, isLoop, false, 0f);
				end_IL_000e:;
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
	private struct _003COpenAsyncInArray_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string uiName;

		public bool onlyOpen;

		public PlotChildView _003C_003E4__this;

		public UUIItem parentItem;

		public TArray<SpineThingsInfo> spineArray;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotChildView plotChildView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(uiName))
					{
						if (!onlyOpen)
						{
							UniTask val3 = plotChildView.CreateThenShowByResourceIdAsync(uiName, parentItem);
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAsyncInArray_003Ed__10>(ref val2, ref this);
								return;
							}
							goto IL_00cd;
						}
						val = plotChildView.WaitPreOpenIfNeededAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenAsyncInArray_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_015e;
					}
					Log.Instance.Error((ELogModule)115, (ELogAuthor)46, "Ui预览图:打开Ui预览图，但Ui预制体名称为空", new ReadOnlySpan<(string, object)>(("uiName", (object)uiName)));
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015e;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d3;
					}
					IL_01d3:
					val.GetResult();
					if (!plotChildView.IsDestroy && !plotChildView.IsDestroying)
					{
						UUIItem? rootItem = plotChildView.RootItem;
						if (rootItem != null && ((UnrealObject)rootItem).IsValid())
						{
							break;
						}
					}
					goto end_IL_000e;
					IL_00cd:
					val2.GetResult();
					if (!plotChildView.IsDestroy && !plotChildView.IsDestroying)
					{
						UUIItem? rootItem2 = plotChildView.RootItem;
						if (rootItem2 != null && ((UnrealObject)rootItem2).IsValid())
						{
							break;
						}
					}
					goto end_IL_000e;
					IL_015e:
					if (val.GetResult())
					{
						plotChildView.SetUiParent(parentItem);
						val = plotChildView.ShowAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenAsyncInArray_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_01d3;
					}
					goto end_IL_000e;
				}
				plotChildView.LevelSequencePlayer = new LevelSequencePlayer(plotChildView.RootItem);
				plotChildView.LevelSequencePlayer?.PlayLevelSequenceByName("Start");
				plotChildView.LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
				for (int i = 0; i < spineArray.Num(); i++)
				{
					plotChildView.PlaySpineAnimation(spineArray.Get(i).Name, spineArray.Get(i).NeedLoop);
				}
				end_IL_000e:;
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
	private struct _003CPlayUiLevelSequence_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotChildView _003C_003E4__this;

		public string sequenceName;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotChildView plotChildView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					CustomPromise<bool> val = new CustomPromise<bool>();
					plotChildView.LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
					plotChildView.LevelSequencePlayer?.PlaySequencePurely(sequenceName, blockClick: false, playReverse: false, val);
					val2 = val.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayUiLevelSequence_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val2.GetResult();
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
	private struct _003CPreOpenAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string uiName;

		public PlotChildView _003C_003E4__this;

		public UUIItem parentItem;

		private CustomPromise _003CpreOpenPromise_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotChildView plotChildView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				if (num == 1)
				{
					goto IL_00e1;
				}
				UniTask val2;
				if (!string.IsNullOrEmpty(uiName))
				{
					if (plotChildView.PreOpenPromise != null)
					{
						val2 = plotChildView.PreOpenPromise.Promise;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreOpenAsync_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_00bd;
					}
					_003CpreOpenPromise_003E5__2 = new CustomPromise();
					plotChildView.PreOpenPromise = _003CpreOpenPromise_003E5__2;
					goto IL_00e1;
				}
				Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:预加载Ui预览图，但Ui预制体名称为空", new ReadOnlySpan<(string, object)>(("uiName", (object)uiName)));
				goto end_IL_000e;
				IL_00bd:
				val.GetResult();
				goto end_IL_000e;
				IL_00e1:
				try
				{
					if (num != 1)
					{
						val2 = plotChildView.CreateByResourceIdAsync(uiName, parentItem);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreOpenAsync_003Ed__7>(ref val, ref this);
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
				finally
				{
					if (num < 0)
					{
						_003CpreOpenPromise_003E5__2.SetResult();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpreOpenPromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpreOpenPromise_003E5__2 = null;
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
	private struct _003CWaitPreOpenIfNeededAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotChildView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotChildView plotChildView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (plotChildView.PreOpenPromise == null)
					{
						goto IL_007a;
					}
					UniTask promise = plotChildView.PreOpenPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitPreOpenIfNeededAsync_003Ed__8>(ref val, ref this);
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
				goto IL_007a;
				IL_007a:
				int num2;
				if (!plotChildView.IsDestroy && !plotChildView.IsDestroying)
				{
					UUIItem? rootItem = plotChildView.RootItem;
					num2 = ((rootItem != null && ((UnrealObject)rootItem).IsValid()) ? 1 : 0);
				}
				else
				{
					num2 = 0;
				}
				result = (byte)num2 != 0;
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

	protected LevelSequencePlayer? LevelSequencePlayer;

	private readonly List<UUINiagara> Niagara = new List<UUINiagara>();

	private CustomPromise? PreOpenPromise;

	public Action<string>? FiniteSpineEndCallback;

	private readonly Dictionary<UTrackEntry, float> FrozenSpineMap = new Dictionary<UTrackEntry, float>();

	private readonly Dictionary<string, HashSet<UTrackEntry>> SpineMap = new Dictionary<string, HashSet<UTrackEntry>>();

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<string, bool>(EEventName.PlayPlotSpine, PlaySpineAnimation);
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove<string, bool>(EEventName.PlayPlotSpine, PlaySpineAnimation);
	}

	protected override void OnBeforeDestroy()
	{
		CustomPromise? preOpenPromise = PreOpenPromise;
		if (preOpenPromise != null)
		{
			preOpenPromise.SetResult();
		}
		PreOpenPromise = null;
		Niagara.Clear();
		SpineMap.Clear();
		FrozenSpineMap.Clear();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	[AsyncStateMachine(typeof(_003CPreOpenAsync_003Ed__7))]
	public UniTask PreOpenAsync(UUIItem parentItem, string uiName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreOpenAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.uiName = uiName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreOpenAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitPreOpenIfNeededAsync_003Ed__8))]
	private UniTask<bool> WaitPreOpenIfNeededAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitPreOpenIfNeededAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitPreOpenIfNeededAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__9))]
	public UniTask OpenAsync(UUIItem parentItem, string uiName, string spineName, bool isLoop = true, bool onlyOpen = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.uiName = uiName;
		obj.spineName = spineName;
		obj.isLoop = isLoop;
		obj.onlyOpen = onlyOpen;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenAsyncInArray_003Ed__10))]
	public UniTask OpenAsyncInArray(UUIItem parentItem, string uiName, TArray<SpineThingsInfo> spineArray, bool onlyOpen = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAsyncInArray_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.uiName = uiName;
		obj.spineArray = spineArray;
		obj.onlyOpen = onlyOpen;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAsyncInArray_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayUiLevelSequence_003Ed__11))]
	public UniTask<bool> PlayUiLevelSequence(string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUiLevelSequence_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUiLevelSequence_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseAsync_003Ed__12))]
	public UniTask CloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlaySpineAnimation(string spineName, bool isLoop = true)
	{
		PlaySpineAnimation(spineName, isLoop, false, 0f);
	}

	public bool PlaySpineAnimation(string spineName, bool isLoop = true, bool freeze = false, float duration = 0f)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (StringUtils.IsEmpty(spineName))
		{
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("spineName", spineName);
		buffer[1] = ("isLoop", isLoop);
		buffer[2] = ("freeze", freeze);
		instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:播放Spine动画", (ReadOnlySpan<(string, object)>)buffer);
		bool result = false;
		TArray<UUIItem> val = new TArray<UUIItem>();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.GetAllAttachUIChildren(ref val);
		}
		for (int i = 0; i < val.Num(); i++)
		{
			UUIItem val2 = val.Get(i);
			if (!(val2 is UUISpineRenderable))
			{
				continue;
			}
			AActor owner = ((UActorComponent)val2).GetOwner();
			UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonAnimationComponent.StaticClass())) : null);
			UActorComponent obj2 = ((obj is USpineSkeletonAnimationComponent) ? obj : null);
			UTrackEntry val3 = ((obj2 != null) ? ((USpineSkeletonAnimationComponent)obj2).SetAnimation(0, spineName, isLoop) : null);
			if (val3 != null)
			{
				val3.SetMixDuration(duration);
			}
			if (val3 == null || !val3.isValidAnimation())
			{
				continue;
			}
			result = true;
			if (!isLoop)
			{
				if (freeze)
				{
					val3.SetTimeScale(0f);
					FrozenSpineMap[val3] = val3.getAnimationDuration();
				}
				if (!SpineMap.ContainsKey(spineName))
				{
					SpineMap[spineName] = new HashSet<UTrackEntry>();
				}
				SpineMap[spineName].Add(val3);
				if (!freeze)
				{
					val3.AnimationComplete.Add((Action<UTrackEntry>)OnAnimCompleted);
				}
			}
		}
		return result;
	}

	private void OnAnimCompleted(UTrackEntry? entry)
	{
		if (entry == null)
		{
			return;
		}
		((FMulticastScriptDelegate)entry.AnimationComplete).Clear();
		if (FrozenSpineMap.ContainsKey(entry))
		{
			return;
		}
		string text = null;
		foreach (KeyValuePair<string, HashSet<UTrackEntry>> item in SpineMap)
		{
			string key = item.Key;
			HashSet<UTrackEntry> value = item.Value;
			if (value.Remove(entry) && value.Count == 0)
			{
				text = key;
			}
		}
		if (text != null)
		{
			SpineMap.Remove(text);
			FiniteSpineEndCallback?.Invoke(text);
			EventSystem.Instance.Emit(EEventName.FiniteSpineEnd, text);
		}
	}

	public void CloseSpineAnimation(string spineName, float blendOutTime = 0f)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (StringUtils.IsEmpty(spineName))
		{
			return;
		}
		Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:关闭Spine动画", new ReadOnlySpan<(string, object)>(("spineName", (object)spineName)));
		ClearSpineTrackCache(spineName);
		TArray<UUIItem> val = new TArray<UUIItem>();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.GetAllAttachUIChildren(ref val);
		}
		for (int i = 0; i < val.Num(); i++)
		{
			UUIItem val2 = val.Get(i);
			if (val2 is UUISpineRenderable)
			{
				AActor owner = ((UActorComponent)val2).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonAnimationComponent.StaticClass())) : null);
				USpineSkeletonAnimationComponent val3 = (USpineSkeletonAnimationComponent)(object)((obj is USpineSkeletonAnimationComponent) ? obj : null);
				if (val3 != null && ((USpineSkeletonComponent)val3).HasAnimation(spineName))
				{
					val3.SetEmptyAnimation(0, blendOutTime);
				}
			}
		}
	}

	private void ClearSpineTrackCache(string spineName)
	{
		if (!SpineMap.TryGetValue(spineName, out HashSet<UTrackEntry> value) || value.Count == 0)
		{
			return;
		}
		foreach (UTrackEntry item in value)
		{
			((FMulticastScriptDelegate)item.AnimationComplete).Clear();
			item.SetTimeScale(1f);
			FrozenSpineMap.Remove(item);
		}
		SpineMap.Remove(spineName);
	}

	public void UpdateFrozenSpine(float percentage)
	{
		foreach (KeyValuePair<UTrackEntry, float> item in FrozenSpineMap)
		{
			UTrackEntry key = item.Key;
			float value = item.Value;
			if (key.isValidAnimation())
			{
				float num = value * percentage;
				if (key != null)
				{
					key.SetTrackTime(num);
				}
				if (key != null)
				{
					key.SetMixTime(num);
				}
			}
		}
	}

	public void UpdateFrozenSpineByName(string spineName, float percentage)
	{
		if (!SpineMap.TryGetValue(spineName, out HashSet<UTrackEntry> value))
		{
			return;
		}
		foreach (UTrackEntry item in value)
		{
			if (FrozenSpineMap.TryGetValue(item, out var value2) && item.isValidAnimation())
			{
				float num = value2 * percentage;
				item.SetTrackTime(num);
				item.SetMixTime(num);
			}
		}
	}

	public void ManualUpdateNiagara(List<string> varNames, float value)
	{
		foreach (string varName in varNames)
		{
			foreach (UUINiagara item in Niagara)
			{
				item.SetNiagaraVarFloat(varName, value);
			}
		}
	}

	public void RestoreFreezeSpine(string spineName, bool isLoop = false)
	{
		if (!SpineMap.TryGetValue(spineName, out HashSet<UTrackEntry> value))
		{
			FiniteSpineEndCallback?.Invoke(spineName);
			EventSystem.Instance.Emit(EEventName.FiniteSpineEnd, spineName);
			return;
		}
		HashSet<UTrackEntry> hashSet = new HashSet<UTrackEntry>();
		foreach (UTrackEntry item in value)
		{
			FrozenSpineMap.Remove(item);
			if (!item.isValidAnimation())
			{
				hashSet.Add(item);
				continue;
			}
			item.SetLoop(isLoop);
			item.SetTimeScale(1f);
		}
		foreach (UTrackEntry item2 in hashSet)
		{
			value.Remove(item2);
		}
		if (value.Count == 0)
		{
			SpineMap.Remove(spineName);
			FiniteSpineEndCallback?.Invoke(spineName);
			EventSystem.Instance.Emit(EEventName.FiniteSpineEnd, spineName);
		}
	}

	public void SetUiParent(UUIItem parentItem)
	{
		if (ParentUiItem != parentItem)
		{
			ParentUiItem = parentItem;
			UUIItem? originalItem = GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIParent(parentItem, false);
			}
		}
	}
}
