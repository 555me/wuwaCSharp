using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.UI.View.Morale;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Morale.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleAreaSumView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int ItemArea1Panel = 1;

		public const int ItemArea2Panel = 2;

		public const int ItemArea3Panel = 3;

		public const int ItemArea4Panel = 4;

		public const int ItemArea5Panel = 5;

		public const int ItemLevelInfoPanel = 6;

		public const int ItemScoreProgressPanel = 7;

		public const int ItemOccupyComplete = 8;

		public const int TextureMapBg = 9;

		public const int TextureMapLightBg = 10;

		public const int ItemHighMonsterProgress = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitTime_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		public float waitTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (!moraleAreaSumView.IsDestroyOrDestroying && !(waitTime < 20f))
					{
						if (waitTime > 180000f)
						{
							val2 = TimerSystem.Instance.Wait(180000f, (Stat)null);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAwaitTime_003Ed__44>(ref val, ref this);
								return;
							}
							goto IL_00b0;
						}
						val2 = TimerSystem.Instance.Wait(waitTime, (Stat)null);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAwaitTime_003Ed__44>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00b0:
					val.GetResult();
					val2 = moraleAreaSumView.AwaitTime(waitTime - 180000f);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAwaitTime_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_011a;
					IL_011a:
					val.GetResult();
					goto end_IL_000e;
				}
				val.GetResult();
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
	private struct _003CCheckExistAreaActiveLight_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				}
				bool flag = false;
				for (int i = 0; i < moraleAreaSumView.Model.AreaDataList.Count; i++)
				{
					MoraleAreaData moraleAreaData = moraleAreaSumView.Model.AreaDataList[i];
					if (moraleAreaData.IsAllUiFlagActive() && moraleAreaData.HighDifficultyFlagSomeNewActive())
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					bool flag2 = false;
					for (int j = 0; j < moraleAreaSumView.Model.AreaDataList.Count; j++)
					{
						if (moraleAreaSumView.Model.AreaDataList[j].IsAllUiFlagActive())
						{
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						CustomPromise<bool> stopPromise = new CustomPromise<bool>();
						UniTask val2 = moraleAreaSumView.UiViewSequence.PlaySequenceAsyncNoStopRunning("Light", stopPromise);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckExistAreaActiveLight_003Ed__47>(ref val, ref this);
							return;
						}
						goto IL_011f;
					}
				}
				goto end_IL_000e;
				IL_011f:
				val.GetResult();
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
	private struct _003CCheckNextHighMonsterArea_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0148;
				}
				MoraleModel instance = MoraleModel.Instance;
				if (instance == null || !instance.IsMoraleGameOver())
				{
					bool flag = false;
					for (int i = 0; i < moraleAreaSumView.Model.AreaDataList.Count; i++)
					{
						if (moraleAreaSumView.Model.AreaDataList[i].HighDifficultyFlagSomeNewActive())
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						MoraleAreaData recommendHighFlagUnActiveArea = moraleAreaSumView.Model.GetRecommendHighFlagUnActiveArea();
						if (recommendHighFlagUnActiveArea != null)
						{
							for (int j = 0; j < moraleAreaSumView.AreaMapPanelList.Count; j++)
							{
								moraleAreaSumView.AreaMapPanelList[j].SetRecommendLightActive(moraleAreaSumView.AreaMapPanelList[j].AreaData.Id == recommendHighFlagUnActiveArea.Id);
							}
							CustomPromise<bool> stopPromise = new CustomPromise<bool>();
							UniTask val2 = moraleAreaSumView.UiViewSequence.PlaySequenceAsyncNoStopRunning("PreRight", stopPromise);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckNextHighMonsterArea_003Ed__48>(ref val, ref this);
								return;
							}
							goto IL_0148;
						}
					}
				}
				goto end_IL_000e;
				IL_0148:
				val.GetResult();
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
	private struct _003CCheckOccupyAllAreaState_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		public bool? active;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e5;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				}
				bool flag = moraleAreaSumView.IsMoraleGameOver(active);
				moraleAreaSumView.GetItem(8).SetUIActive(flag);
				moraleAreaSumView.HighMonsterProgressPanel.SetActive(!flag);
				UniTask val2;
				if (flag)
				{
					MoraleModel.Instance?.CheckAreaBuffRedDotState();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_MoraleMapBgFinished");
					val2 = moraleAreaSumView.SetTextureAsync(resourcePath, moraleAreaSumView.GetTexture(9));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckOccupyAllAreaState_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00e5;
				}
				moraleAreaSumView.HighMonsterProgressPanel.UpdateProgress();
				goto end_IL_000e;
				IL_00e5:
				val.GetResult();
				string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_MoraleLightOccAll");
				val2 = moraleAreaSumView.SetTextureAsync(resourcePath2, moraleAreaSumView.GetTexture(10));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckOccupyAllAreaState_003Ed__28>(ref val, ref this);
					return;
				}
				goto IL_015f;
				IL_015f:
				val.GetResult();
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
	private struct _003CCheckPlayEnterEffect_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (!moraleAreaSumView.IsPlayedEnterEffect)
					{
						moraleAreaSumView.IsPlayedEnterEffect = true;
						val2 = moraleAreaSumView.PlayEnterEffect();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckPlayEnterEffect_003Ed__34>(ref val, ref this);
							return;
						}
						goto IL_008d;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_008d:
					val.GetResult();
					val2 = moraleAreaSumView.CheckExistAreaActiveLight();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckPlayEnterEffect_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00eb;
					IL_00eb:
					val.GetResult();
					val2 = moraleAreaSumView.CheckNextHighMonsterArea();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckPlayEnterEffect_003Ed__34>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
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
	private struct _003CCreateEffectConfig_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BP_MoraleEffectConfig_C> _003C_003Et__builder;

		public string resId;

		private Awaiter<BP_MoraleEffectConfig_C> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BP_MoraleEffectConfig_C result;
			try
			{
				Awaiter<BP_MoraleEffectConfig_C> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<BP_MoraleEffectConfig_C>(UiResourceConfig.Instance.GetResourcePath(resId), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MoraleEffectConfig_C>, _003CCreateEffectConfig_003Ed__19>(ref val, ref this);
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
	private struct _003CInitAreaSumMap_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<MoraleAreaData> areaDataList = moraleAreaSumView.Model.AreaDataList;
					for (int i = 0; i < areaDataList.Count; i++)
					{
						int name = 1 + i;
						if (moraleAreaSumView.GetItem(name) != null)
						{
							MoraleSumAreaMapPanel moraleSumAreaMapPanel = new MoraleSumAreaMapPanel();
							UUIItem item = moraleAreaSumView.GetItem(name);
							list.Add(moraleSumAreaMapPanel.Init(item, areaDataList[i]));
							moraleAreaSumView.AreaMapPanelList.Add(moraleSumAreaMapPanel);
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAreaSumMap_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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
	private struct _003CInitEnterConfig_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<BP_MoraleEffectConfig_C> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<BP_MoraleEffectConfig_C> val;
				BP_MoraleEffectConfig_C result;
				switch (num)
				{
				default:
				{
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadTypeAsync("BP_MoraleEffectConfig_C", (Action)(() =>
					{
						promise.SetResult();
					}), moraleAreaSumView.MemoryTag);
					UniTask promise2 = promise.Promise;
					val2 = promise2.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEnterConfig_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_00af;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00af;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0116:
					result = val.GetResult();
					moraleAreaSumView.EnterConfig = result;
					val = moraleAreaSumView.CreateEffectConfig("MoraleLoopEffectConfig").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MoraleEffectConfig_C>, _003CInitEnterConfig_003Ed__18>(ref val, ref this);
						return;
					}
					break;
					IL_00af:
					val2.GetResult();
					val = moraleAreaSumView.CreateEffectConfig("MoraleEffectConfig").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MoraleEffectConfig_C>, _003CInitEnterConfig_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0116;
				}
				result = val.GetResult();
				moraleAreaSumView.LoopConfig = result;
				moraleAreaSumView.Model.UiEnterConfig = moraleAreaSumView.EnterConfig;
				moraleAreaSumView.Model.UiLoopConfig = moraleAreaSumView.LoopConfig;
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)moraleAreaSumView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_008c;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0150;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c6;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023d;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029c;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02fb;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0364;
				case 7:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_023d:
					val.GetResult();
					val2 = moraleAreaSumView.InitAreaSumMap();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_029c;
					IL_008c:
					val.GetResult();
					moraleAreaSumView.PopupCaption = new PopupCaptionItem(moraleAreaSumView.GetItem(0));
					moraleAreaSumView.PopupCaption.SetCloseCallBack(moraleAreaSumView.OnBtnClose);
					moraleAreaSumView.PopupCaption.SetHelpBtnActive(state: true);
					moraleAreaSumView.PopupCaption.SetHelpCallBack(moraleAreaSumView.OnBtnHelp);
					item = moraleAreaSumView.GetItem(6);
					moraleAreaSumView.SumLvInfoPanel = new MoraleSumLvInfoPanel();
					val2 = moraleAreaSumView.SumLvInfoPanel.Init(item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0150;
					IL_02fb:
					val.GetResult();
					val2 = moraleAreaSumView.CheckOccupyAllAreaState();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0364;
					IL_0150:
					val.GetResult();
					moraleAreaSumView.ScoreProgressPanel = new MoraleScoreProgressPanel();
					val2 = moraleAreaSumView.ScoreProgressPanel.Init(moraleAreaSumView.GetItem(7));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_01c6;
					IL_029c:
					val.GetResult();
					val2 = moraleAreaSumView.InitEnterConfig();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_02fb;
					IL_01c6:
					val.GetResult();
					moraleAreaSumView.HighMonsterProgressPanel = new MoraleHighMonsterProgressPanel();
					val2 = moraleAreaSumView.HighMonsterProgressPanel.Init(moraleAreaSumView.GetItem(11));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_023d;
					IL_0364:
					val.GetResult();
					val2 = MoraleController.Instance.RequestGetPlayerMoraleAreaId();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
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
	private struct _003CPlayAreaPanelEnterEffect_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<MoraleAreaPlotData> plotList;

		public MoraleAreaSumView _003C_003E4__this;

		public int? dealTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				}
				UniTask val2;
				if (plotList.Count > 0)
				{
					val2 = moraleAreaSumView.AwaitTime(dealTime.GetValueOrDefault());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelEnterEffect_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_008f;
				}
				goto end_IL_000e;
				IL_0129:
				val.GetResult();
				goto end_IL_000e;
				IL_008f:
				val.GetResult();
				List<UniTask> list = new List<UniTask>();
				for (int i = 0; i < moraleAreaSumView.AreaMapPanelList.Count; i++)
				{
					list.Add(moraleAreaSumView.AreaMapPanelList[i].PlayEnterEffect(plotList));
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelEnterEffect_003Ed__40>(ref val, ref this);
					return;
				}
				goto IL_0129;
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
	private struct _003CPlayAreaPanelEnterEffectTimes_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int sumTimes;

		public MoraleAreaSumView _003C_003E4__this;

		public IReadOnlyList<MoraleAreaPlotData> plotList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				}
				if (sumTimes > 0)
				{
					List<UniTask> list = new List<UniTask>();
					int 格子入场批次间隔时间 = moraleAreaSumView.EnterConfig.格子入场批次间隔时间;
					for (int i = 0; i < sumTimes; i++)
					{
						int num2 = plotList.Count / sumTimes;
						int num3 = ((i + 1 >= sumTimes) ? plotList.Count : ((i + 1) * num2));
						int num4 = i * num2;
						List<MoraleAreaPlotData> list2 = new List<MoraleAreaPlotData>(num3 - num4);
						for (int j = num4; j < num3; j++)
						{
							list2.Add(plotList[j]);
						}
						list.Add(moraleAreaSumView.PlayAreaPanelEnterEffect(list2, 格子入场批次间隔时间 * i));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelEnterEffectTimes_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_012d;
				}
				goto end_IL_000e;
				IL_012d:
				val.GetResult();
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
	private struct _003CPlayAreaPanelLoopEffect_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<MoraleAreaPlotData> plotList;

		public MoraleAreaSumView _003C_003E4__this;

		public int? dealTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				}
				UniTask val2;
				if (plotList.Count > 0)
				{
					val2 = moraleAreaSumView.AwaitTime(dealTime.GetValueOrDefault());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelLoopEffect_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_008f;
				}
				goto end_IL_000e;
				IL_0129:
				val.GetResult();
				goto end_IL_000e;
				IL_008f:
				val.GetResult();
				List<UniTask> list = new List<UniTask>();
				for (int i = 0; i < moraleAreaSumView.AreaMapPanelList.Count; i++)
				{
					list.Add(moraleAreaSumView.AreaMapPanelList[i].PlayLoopEffect(plotList));
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelLoopEffect_003Ed__41>(ref val, ref this);
					return;
				}
				goto IL_0129;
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
	private struct _003CPlayAreaPanelLoopEffectTimes_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		public int sumTimes;

		public int flagNum;

		public IReadOnlyList<MoraleAreaPlotData> plotList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0157;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c8;
				}
				UniTask val2;
				if (!moraleAreaSumView.IsDestroyOrDestroying && sumTimes > 0 && moraleAreaSumView.LoopFlagNum == flagNum)
				{
					List<UniTask> list = new List<UniTask>();
					int 格子入场批次间隔时间 = moraleAreaSumView.LoopConfig.格子入场批次间隔时间;
					for (int i = 0; i < sumTimes; i++)
					{
						int num2 = plotList.Count / sumTimes;
						int num3 = ((i + 1 >= sumTimes) ? plotList.Count : ((i + 1) * num2));
						int num4 = i * num2;
						List<MoraleAreaPlotData> list2 = new List<MoraleAreaPlotData>(num3 - num4);
						for (int j = num4; j < num3; j++)
						{
							list2.Add(plotList[j]);
						}
						list.Add(moraleAreaSumView.PlayAreaPanelLoopEffect(list2, 格子入场批次间隔时间 * i));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelLoopEffectTimes_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_0157;
				}
				goto end_IL_000e;
				IL_01c8:
				val.GetResult();
				goto end_IL_000e;
				IL_0157:
				val.GetResult();
				val2 = moraleAreaSumView.PlayAreaPanelLoopEffectTimes(sumTimes, plotList, flagNum);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelLoopEffectTimes_003Ed__51>(ref val, ref this);
					return;
				}
				goto IL_01c8;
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
	private struct _003CPlayAreaPanelNewUnlockEffect_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<MoraleAreaPlotData> plotList;

		public MoraleAreaSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<UniTask> list;
				switch (num)
				{
				default:
					if (plotList.Count > 0)
					{
						val2 = moraleAreaSumView.PlayHighMonsterKillEffect();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelNewUnlockEffect_003Ed__42>(ref val, ref this);
							return;
						}
						goto IL_008b;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_008b:
					val.GetResult();
					val2 = moraleAreaSumView.AwaitTime(moraleAreaSumView.EnterConfig.解锁新格子播放前间隔时间);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelNewUnlockEffect_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_00f6;
					IL_00f6:
					val.GetResult();
					list = new List<UniTask>();
					for (int i = 0; i < moraleAreaSumView.AreaMapPanelList.Count; i++)
					{
						list.Add(moraleAreaSumView.AreaMapPanelList[i].PlayNewUnlockEffect(plotList));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAreaPanelNewUnlockEffect_003Ed__42>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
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
	private struct _003CPlayEnterEffect_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		public IReadOnlyList<MoraleAreaPlotData> setEnterList;

		public IReadOnlyList<MoraleAreaPlotData> setNewUnlockList;

		private IReadOnlyList<MoraleAreaPlotData> _003CenterList_003E5__2;

		private IReadOnlyList<MoraleAreaPlotData> _003CnewUnlockList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				}
				UniTask val2;
				if (!moraleAreaSumView.IsPlayingEnterEffect)
				{
					moraleAreaSumView.IsPlayingEnterEffect = true;
					int 格子入场批次 = moraleAreaSumView.EnterConfig.格子入场批次;
					_003CenterList_003E5__2 = setEnterList ?? moraleAreaSumView.Model.GetAllUnlockPlotList();
					_003CnewUnlockList_003E5__3 = setNewUnlockList ?? moraleAreaSumView.Model.GetAllNewUnlockPlotList();
					val2 = moraleAreaSumView.PlayAreaPanelEnterEffectTimes(Math.Min(_003CenterList_003E5__2.Count, 格子入场批次), _003CenterList_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEnterEffect_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_00e0;
				}
				goto end_IL_000e;
				IL_0145:
				val.GetResult();
				moraleAreaSumView.PlayLoopEffect(CombineLists(_003CenterList_003E5__2, _003CnewUnlockList_003E5__3));
				moraleAreaSumView.IsPlayingEnterEffect = false;
				goto end_IL_000e;
				IL_00e0:
				val.GetResult();
				val2 = moraleAreaSumView.PlayAreaPanelNewUnlockEffect(_003CnewUnlockList_003E5__3);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEnterEffect_003Ed__35>(ref val, ref this);
					return;
				}
				goto IL_0145;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CenterList_003E5__2 = null;
				_003CnewUnlockList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CenterList_003E5__2 = null;
			_003CnewUnlockList_003E5__3 = null;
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
	private struct _003CPlayHighMonsterKillEffect_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaSumView moraleAreaSumView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				}
				MoraleModel instance = MoraleModel.Instance;
				if (instance == null || !instance.IsMoraleGameOver())
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < moraleAreaSumView.AreaMapPanelList.Count; i++)
					{
						list.Add(moraleAreaSumView.AreaMapPanelList[i].AreaTitle.CheckPlayHighMonsterKillEffect());
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHighMonsterKillEffect_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_00bc;
				}
				goto end_IL_000e;
				IL_00bc:
				val.GetResult();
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

	public PopupCaptionItem PopupCaption;

	public MoraleSumLvInfoPanel SumLvInfoPanel;

	public MoraleScoreProgressPanel ScoreProgressPanel;

	public MoraleModel Model;

	public readonly List<MoraleSumAreaMapPanel> AreaMapPanelList = new List<MoraleSumAreaMapPanel>();

	public BP_MoraleEffectConfig_C EnterConfig;

	public BP_MoraleEffectConfig_C LoopConfig;

	public bool IsPlayingEnterEffect;

	public bool IsPlayedEnterEffect;

	public int LoopFlagNum;

	public MoraleHighMonsterProgressPanel HighMonsterProgressPanel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIItem))
		};
	}

	protected override void OnBeforeCreate()
	{
		Model = MoraleModel.Instance;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitAreaSumMapData();
	}

	[AsyncStateMachine(typeof(_003CInitAreaSumMap_003Ed__17))]
	public UniTask InitAreaSumMap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAreaSumMap_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAreaSumMap_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitEnterConfig_003Ed__18))]
	public UniTask InitEnterConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitEnterConfig_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitEnterConfig_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEffectConfig_003Ed__19))]
	private UniTask<BP_MoraleEffectConfig_C> CreateEffectConfig(string resId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEffectConfig_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BP_MoraleEffectConfig_C>.Create();
		obj.resId = resId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEffectConfig_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MoraleProgressRewardUpdate, (Action)EventMoraleProgressRewardUpdate);
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(EventOnActivitySequenceEmitEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MoraleProgressRewardUpdate, (Action)EventMoraleProgressRewardUpdate);
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(EventOnActivitySequenceEmitEvent));
	}

	protected override void OnBeforeShow()
	{
		ResetLoopEffect();
		UpdateData();
	}

	private void ResetLoopEffect()
	{
		for (int i = 0; i < AreaMapPanelList.Count; i++)
		{
			MoraleSumAreaMapPanel moraleSumAreaMapPanel = AreaMapPanelList[i];
			for (int j = 0; j < moraleSumAreaMapPanel.AreaPlotPanel.PlotList.Count; j++)
			{
				moraleSumAreaMapPanel.AreaPlotPanel.PlotList[j].LoopTickPromise?.Stop();
			}
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CheckPlayEnterEffect());
	}

	protected override void OnAfterHide()
	{
		Model.ClearAllFlagNewUnlockState();
		Model.SaveLocalData();
	}

	public void UpdateData()
	{
		SumLvInfoPanel.UpdateData();
		ScoreProgressPanel.UpdateData();
	}

	public bool IsMoraleGameOver(bool? active = null)
	{
		if (active == true)
		{
			return true;
		}
		if (UiViewSequence?.StartSequenceName == "Occupy")
		{
			return true;
		}
		return Model.IsMoraleGameOver();
	}

	[AsyncStateMachine(typeof(_003CCheckOccupyAllAreaState_003Ed__28))]
	public UniTask CheckOccupyAllAreaState(bool? active = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckOccupyAllAreaState_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.active = active;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckOccupyAllAreaState_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitAreaSumMapData()
	{
		for (int i = 0; i < AreaMapPanelList.Count; i++)
		{
			AreaMapPanelList[i].InitData();
		}
	}

	private void EventMoraleProgressRewardUpdate()
	{
		ScoreProgressPanel.UpdateData();
	}

	private void OnBtnClose()
	{
		CloseMe();
	}

	private void EventOnActivitySequenceEmitEvent(string name)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (name == "Enter")
		{
			UniTaskExtensions.Forget(CheckPlayEnterEffect());
		}
	}

	private void OnBtnHelp()
	{
		HelpController.Instance.OpenHelpById(315);
	}

	[AsyncStateMachine(typeof(_003CCheckPlayEnterEffect_003Ed__34))]
	public UniTask CheckPlayEnterEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckPlayEnterEffect_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckPlayEnterEffect_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayEnterEffect_003Ed__35))]
	public UniTask PlayEnterEffect(IReadOnlyList<MoraleAreaPlotData>? setEnterList = null, IReadOnlyList<MoraleAreaPlotData>? setNewUnlockList = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEnterEffect_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.setEnterList = setEnterList;
		obj.setNewUnlockList = setNewUnlockList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEnterEffect_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static List<MoraleAreaPlotData> CombineLists(IReadOnlyList<MoraleAreaPlotData> a, IReadOnlyList<MoraleAreaPlotData> b)
	{
		List<MoraleAreaPlotData> list = new List<MoraleAreaPlotData>(a.Count + b.Count);
		list.AddRange(a);
		list.AddRange(b);
		return list;
	}

	public void TestPlayEnterEffectByFlag(int[]? flagEnterList = null, int[]? flagNewUnlockList = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPlayingEnterEffect)
		{
			IReadOnlyList<MoraleAreaPlotData> idList = GetIdList(flagEnterList);
			IReadOnlyList<MoraleAreaPlotData> idList2 = GetIdList(flagNewUnlockList);
			InitAreaSumMapData();
			UniTaskExtensions.Forget(PlayEnterEffect(idList, idList2));
		}
	}

	private IReadOnlyList<MoraleAreaPlotData>? GetIdList(int[]? flagList)
	{
		if (flagList == null)
		{
			return null;
		}
		List<MoraleAreaPlotData> list = new List<MoraleAreaPlotData>();
		foreach (int key in flagList)
		{
			if (Model.FlagMap.TryGetValue(key, out MoraleAreaFlagData value))
			{
				List<MoraleAreaPlotData> areaPlotDataList = value.AreaPlotDataList;
				for (int j = 0; j < areaPlotDataList.Count; j++)
				{
					list.Add(areaPlotDataList[j]);
				}
			}
		}
		if (list.Count > 0)
		{
			MoraleAreaPlotData[] array = new MoraleAreaPlotData[list.Count];
			for (int k = 0; k < list.Count; k++)
			{
				array[k] = list[k];
			}
			MoraleAreaPlotData[] array2 = MathUtils.Instance.Shuffle<MoraleAreaPlotData>(array);
			for (int l = 0; l < array2.Length; l++)
			{
				list[l] = array2[l];
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CPlayAreaPanelEnterEffectTimes_003Ed__39))]
	public UniTask PlayAreaPanelEnterEffectTimes(int sumTimes, IReadOnlyList<MoraleAreaPlotData> plotList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAreaPanelEnterEffectTimes_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sumTimes = sumTimes;
		obj.plotList = plotList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAreaPanelEnterEffectTimes_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAreaPanelEnterEffect_003Ed__40))]
	public UniTask PlayAreaPanelEnterEffect(IReadOnlyList<MoraleAreaPlotData> plotList, int? dealTime = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAreaPanelEnterEffect_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.plotList = plotList;
		obj.dealTime = dealTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAreaPanelEnterEffect_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAreaPanelLoopEffect_003Ed__41))]
	public UniTask PlayAreaPanelLoopEffect(IReadOnlyList<MoraleAreaPlotData> plotList, int? dealTime = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAreaPanelLoopEffect_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.plotList = plotList;
		obj.dealTime = dealTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAreaPanelLoopEffect_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAreaPanelNewUnlockEffect_003Ed__42))]
	public UniTask PlayAreaPanelNewUnlockEffect(IReadOnlyList<MoraleAreaPlotData> plotList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAreaPanelNewUnlockEffect_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.plotList = plotList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAreaPanelNewUnlockEffect_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHighMonsterKillEffect_003Ed__43))]
	public UniTask PlayHighMonsterKillEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHighMonsterKillEffect_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHighMonsterKillEffect_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAwaitTime_003Ed__44))]
	private UniTask AwaitTime(float waitTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitTime_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.waitTime = waitTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwaitTime_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		TickAreaMapPanel(delta);
	}

	public void TickAreaMapPanel(float delta)
	{
		for (int i = 0; i < AreaMapPanelList.Count; i++)
		{
			AreaMapPanelList[i].OnTick(delta);
		}
	}

	[AsyncStateMachine(typeof(_003CCheckExistAreaActiveLight_003Ed__47))]
	public UniTask CheckExistAreaActiveLight()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckExistAreaActiveLight_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckExistAreaActiveLight_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckNextHighMonsterArea_003Ed__48))]
	public UniTask CheckNextHighMonsterArea()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckNextHighMonsterArea_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckNextHighMonsterArea_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopLoopEffect()
	{
		for (int i = 0; i < AreaMapPanelList.Count; i++)
		{
			MoraleSumAreaMapPanel moraleSumAreaMapPanel = AreaMapPanelList[i];
			for (int j = 0; j < moraleSumAreaMapPanel.AreaPlotPanel.PlotList.Count; j++)
			{
				moraleSumAreaMapPanel.AreaPlotPanel.PlotList[j].LoopTickPromise?.Stop();
			}
		}
	}

	private void PlayLoopEffect(IReadOnlyList<MoraleAreaPlotData> setLoopList)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (setLoopList.Count > 0)
		{
			StopLoopEffect();
			int sumTimes = Math.Min(setLoopList.Count, LoopConfig.格子入场批次);
			LoopFlagNum++;
			UniTaskExtensions.Forget(PlayAreaPanelLoopEffectTimes(sumTimes, setLoopList, LoopFlagNum));
		}
	}

	[AsyncStateMachine(typeof(_003CPlayAreaPanelLoopEffectTimes_003Ed__51))]
	private UniTask PlayAreaPanelLoopEffectTimes(int sumTimes, IReadOnlyList<MoraleAreaPlotData> plotList, int flagNum)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAreaPanelLoopEffectTimes_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sumTimes = sumTimes;
		obj.plotList = plotList;
		obj.flagNum = flagNum;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAreaPanelLoopEffectTimes_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterDestroy()
	{
		Model.UiEnterConfig = null;
		Model.UiLoopConfig = null;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[]? configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "FirstFinishedArea")
		{
			for (int i = 0; i < AreaMapPanelList.Count; i++)
			{
				MoraleSumAreaMapPanel moraleSumAreaMapPanel = AreaMapPanelList[i];
				if (moraleSumAreaMapPanel.AreaTitle.IsShowBoxProgress())
				{
					UUIItem guideUiItem = moraleSumAreaMapPanel.AreaTitle.GetGuideUiItem("0");
					if (guideUiItem != null)
					{
						return new UUIItem[2] { guideUiItem, guideUiItem };
					}
				}
			}
		}
		if (text == "FirstFinishedAreaBox")
		{
			for (int j = 0; j < AreaMapPanelList.Count; j++)
			{
				MoraleSumAreaMapPanel moraleSumAreaMapPanel2 = AreaMapPanelList[j];
				MoraleSumAreaTitleItem areaTitle = moraleSumAreaMapPanel2.AreaTitle;
				if (areaTitle != null && areaTitle.IsShowBoxProgress())
				{
					return moraleSumAreaMapPanel2.AreaTitle?.GetGuideUiItemAndUiItemForShowEx(configParams);
				}
			}
		}
		if (text == "FirstMoraleArea")
		{
			UUIItem guideUiItem2 = GetGuideUiItem("1");
			UUIItem rootItem = AreaMapPanelList[0].GetRootItem();
			if (guideUiItem2 != null && rootItem != null)
			{
				return new UUIItem[2] { rootItem, guideUiItem2 };
			}
		}
		return null;
	}
}
